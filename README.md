# Gestión de Ordenes de Arte

## Stack
- Net Core 9 - Web Api
- Base de datos: SQL Server
- ORM: Entity Framework
- Test: XUnit, Moq
- Colas: RabbitMq

## Git
- Branches: dev, main
- dev: rama de desarrollo
- main: rama de 'produccion'
- Flujo: push: dev -> PR: main

## Arquitectura
- N Capas: para facilitar la separacion de responsabilidades (acceso a datos, logica de negocio, y presentacion) de toda la aplicación, permitir un facil escalamiento, y facil mantenibilidad, y testeo de los servicios de aplicacion y negocio.
1. Capas: presentación, negocio, acceso a datos

## Documentación de la API (OpenAPI)

La API expone su especificación OpenAPI en:


#### API de Ordenes
```
https://localhost:7235/openapi/v1.json
```

#### API de Ordenes
```
https://localhost:8080/openapi/v1.json
```

### Importar en Postman
1. En Postman, clic en **Import** (arriba a la izquierda).
2. Pegar la URL del documento y clic en **Import**:
   ```
   https://localhost:8081/openapi/v1.json
   ```
3. Para actualizar tras cambios en la API, volver a importar la misma URL y elegir **Replace** o **Merge**.

> En los endpoints de productos, el body debe incluir el discriminador `productType` (`TShirt`, `Mug` o `Poster`).

## Instrucciones
### Como correr test
1. Posicionarse sobre la raiz del proyecto
2. Ejecutar el comando:
   ```
   dotnet test gxs_orders/gxs_orders.sln
   ```

### Como ejecute el docker compose
1. Posicionarse sobre la raiz del proyecto
2. Definir las variables de entorno (en el CLI o en un archivo `.env` junto al `docker-compose.yml`):
   - `MSSQL_SA_PASSWORD`
   - `TASKPLATFORM_WEBHOOK_SECRET`
   - `RABBITMQ_USER`
   - `RABBITMQ_PASSWORD`
   - `TRELLO_API_KEY`
   - `TRELLO_TOKEN`
3. Ejecute el comando
   ```
   docker compose -f gxs_orders/docker-compose.yml up --build
   ```
### Creacion de base de datos y tablas
La base de datos y su estructura se crea de manera automática con las Migrations de EntityFramework.

Se hace Data Seed también con EF, que lo que hace es generar datos minimos necesarios para poder ejecutarse.


## Health checks
Ambas APIs exponen (sin autenticación):

| Endpoint | Descripción |
|---|---|
| `/health/live` | Liveness: el proceso responde (no revisa dependencias). |
| `/health/ready` | Readiness: revisa la conexión a SQL Server. Devuelve `503` si falla. |

En `docker-compose.yml`, `api` y `taskplatform` usan `/health/ready` como `healthcheck`, y `api` espera a que `taskplatform` esté `healthy`.

## Gestion de secretos
Se utiliza la extensión de VS Code llamada .NET Core User Secrets para la gestión de secretos y evitar cualquier incidente de seguridad filtrando datos sensibles.

## Reto 1

### Patrones de diseño
1. Inyeccion de dependencias (DI): se implementa para eliminar la dependencia directa de la creación de servicios necesarios para cada uno. Se complementa con el uso de Interface que crea una capa mayor de abstracción en los servicios y entidades.

   **Ejemplo:** `OrderService` (`gxs_orders.Api/Application/Orders/OrderService.cs`, líneas 20-30) recibe sus dependencias por constructor y no crea ninguna con `new`:

   ```csharp
   public OrderService(
       IOrderRepository orders,
       IUnitOfWork unitOfWork,
       IValidator<OrderRequest> validator,
       IOrderStateResolver stateResolver)
   {
       _orders = orders;
       _unitOfWork = unitOfWork;
       _validator = validator;
       _stateResolver = stateResolver;
   }
   ```

   El registro está en `DependencyInjection/ApplicationServiceExtensions.cs`, línea 29:

   ```csharp
   services.AddSingleton<IOrderService, OrderService>();
   ```

2. Factory: para abstraer la creación de instancias de cada uno de los tipos. Esto concentra la logica de creacion de cada entidad en un solo punto. Un nuevo tipo de producto, solo se genera un nuevo factory y evitar modificar los otros tipos de producto.

   **Ejemplo:** `ProductService.UpdateAsync` (`gxs_orders.Api/Application/Products/ProductService.cs`, líneas 67-74) obtiene la fábrica adecuada y delega la actualización, sin conocer `TShirt`, `Mug` ni `Poster`:

   ```csharp
   IProductFactory factory = _factories.Resolve(request);
   if (!factory.Supports(product))
       return Result.BusinessRuleViolation("El tipo de producto no se puede cambiar.");

   if (await _products.SkuExistsAsync(request.Sku, id, cancellationToken))
       return Result.ValidationError("Ya existe un producto con este SKU.", nameof(request.Sku));

   factory.Update(product, request);
   ```

   La selección la hace `ProductFactoryResolver` (`Application/Products/Factories/ProductFactoryResolver.cs`, líneas 15-17):

   ```csharp
   public IProductFactory Resolve(ProductRequest request)
       => _factories.FirstOrDefault(f => f.ProductType == request.ProductType)
          ?? throw new DomainException("Tipo de producto no soportado.");
   ```

   Cada fábrica concreta solo define lo específico, por ejemplo `MugFactory` (`Application/Products/Factories/MugFactory.cs`, líneas 9-13):

   ```csharp
   protected override Mug CreateProduct(MugRequest request) => new()
   {
       CapacityMl = request.CapacityMl,
       Color = request.Color.Trim()
   };
   ```

3. State: para manejar el cambio de estados de las ordenes, y cada estado maneja sus propios logicas de negocio y comportamiento. Un cambio en algun estado, solo se modifica ese estado especifico sin afectar la logica de otros estados.

   **Ejemplo:** `OrderService.ChangeStatusAsync` (`gxs_orders.Api/Application/Orders/OrderService.cs`, líneas 126-129) resuelve el estado actual de la orden y le delega la transición:

   ```csharp
   IOrderState state = _stateResolver.Resolve(order.Status);
   Result transition = await state.TransitionToAsync(order, request.Status!.Value, cancellationToken);
   if (!transition.IsSuccess)
       return transition;
   ```

   La validación está en la clase base `OrderState` (`Application/Orders/States/OrderState.cs`, líneas 32-33):

   ```csharp
   if (!AllowedTransitions.Contains(target))
       return Result.BusinessRuleViolation($"No se puede cambiar la orden de '{Status}' a '{target}'.");
   ```

   Y cada estado concreto declara sus propias transiciones, por ejemplo `EnRevisionState` (`Application/Orders/States/EnRevisionState.cs`, línea 8):

   ```csharp
   public override IReadOnlyCollection<OrderStatus> AllowedTransitions { get; } = [OrderStatus.Aprobada, OrderStatus.Recibida, OrderStatus.Rechazada];
   ```
4. Repository: se usa para estandarizar el acceso a datos, abstraer la tecnologia de acceso a datos (ORM) del negocio. Un cambio de ORM a futuro, solo implica actualiar los repositorios sin afectar demas piezas del API.

   **Ejemplo:** el servicio solo conoce la interfaz `IOrderRepository` (`gxs_orders.Api/Application/Orders/IOrderRepository.cs`, líneas 5-12), definida en la capa de negocio:

   ```csharp
   public interface IOrderRepository
   {
       Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
       Task<(List<Order> Items, int TotalCount)> SearchAsync(
           int? customerId, OrderStatus? status, int page, int size, CancellationToken cancellationToken = default);
       void Add(Order order);
       void Remove(Order order);
   }
   ```

   `OrderService.ChangeStatusAsync` (`Application/Orders/OrderService.cs`, línea 122) consulta la orden sin saber que se usa Entity Framework:

   ```csharp
   Order? order = await _orders.GetByIdAsync(id, cancellationToken);
   ```

   Los detalles de EF (`Include`, `AsNoTracking`, paginación, `AsSplitQuery`) quedan encapsulados en `OrderRepository` (`Infrastructure/Repositories/Orders/OrderRepository.cs`, líneas 22-27):

   ```csharp
   public async Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
   {
       return await db.Orders
           .Include(o => o.OrderDetails)
           .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
   }
   ```

   Se vincula con la interfaz en `DependencyInjection/InfrastructureServiceExtensions.cs`, línea 56:

   ```csharp
   services.AddScoped<IOrderRepository, OrderRepository>();
   ```

## Reto 2

### TaskPlatform API
Se implementa este servicio para realizar la integración Trello. Diseñada y abstraída para que pueda funcionar con cualquier otra plataforma de gestión de tareas.

- Interface: `ITaskPlatformClient`
- Implementación: `TrelloTaskPlatformClient`

### Patrones de diseño
1. Observer: se usa para estar pendiente de los cambios de estado de las ordenes, y al existir un evento de estos, se publica el evento y el observer interesado se activa y ejecuta alguna accion, en este caso, la integración con el api de integracion con Trello.

   **Ejemplo:** el estado de la orden actúa como *sujeto*: al cambiar de estado, `OrderState.MoveToAsync` (`Application/Orders/States/OrderState.cs`, líneas 34-39) publica el evento sin conocer quién lo escucha:

   ```csharp
   order.Status = target;
   await _publisher.PublishAsync(new OrderStatusChanged(order, target), cancellationToken);
   ```

   El **publisher** (`Application/Orders/Events/OrderStatusPublisher.cs`) recibe por DI todos los observers registrados y los notifica en orden:

   ```csharp
   public OrderStatusPublisher(IEnumerable<IOrderStatusObserver> observers)
   {
       _observers = observers;
   }

   public async Task PublishAsync(OrderStatusChanged statusChanged, CancellationToken cancellationToken = default)
   {
       foreach (IOrderStatusObserver observer in _observers)
           await observer.OnStatusChangedAsync(statusChanged, cancellationToken);
   }
   ```

   El **observer** concreto (`Application/Orders/Observers/TaskPlatformOrderStatusObserver.cs`) reacciona al evento y sincroniza la tarea con la plataforma (Trello):

   ```csharp
   public async Task OnStatusChangedAsync(OrderStatusChanged statusChanged, CancellationToken cancellationToken = default)
   {
       Order order = statusChanged.Order;
       // ... registra la OrderStatusTransaction y persiste ...
       if (order.TaskId is null)
           order.TaskId = await _client.CreateTaskAsync(request, key, cancellationToken);
       else
           await _client.UpdateTaskAsync(order.TaskId, request, key, cancellationToken);
   }
   ```

### Decisiones tomadas
1. Webhook: se impelmenta para la comunicación asincrona entre el API de ordenes y la creada para el servicio de integración con Trello. Se adaptó un controller en Ordenes para aplicar este protocolo y que el servicio de integración pueda comunicar la respuesta a ese endpoint, especificado en cada petición.
2. Idempotencia: se aplica la idempotencia para evitar la duplicación de transacciones. Si el servicio de integración no ha procesado esa referencia, lo procesa. De lo contrario, solo devuelve la respuesta que comunicó anteriormente.
3. Para procesar las peticiones, se aplicó RabbitMq para el procesamiento en cola, el servicio de integración recibe la petición, la registra e indica al solicitante que recibió la solicitud. Después, al procesar mediante la cola, notifica el remitente sobre el estado de manera asincronica.


### Principios SOLID aplicados:
1. Single Responsibility Principle
    - Repositories
    - Observers
    - Factory

2. Open/Closed Principle
    - Observers: para agregar o quitar no se requiere modificar muchas piezas de codigo.
    - Factory: un factory para la creacion de una entidad de producto especifica
    - State: manejar un nuevo estado no requiere modificar muchas piezas de codigo

5. Dependency Inversion Principle
    - `ITaskPlatformClient`: si se quiere cambiar a futuro la plataforma, solo se crea esa implementacion y se inyecta.
    - `ITaskQueue`: se puede sustituir por otro sistema de gestion de colas.

### Diagrama de funcionamiento Webhook e Idempotencia

```mermaid
sequenceDiagram
    participant O as API gxs.Ordenes
    participant I as API gxs.TaskPlatform
    participant Q as RabbitMQ
    participant T as Trello

    O->>I: POST /tasks (Idempotency-Key + callback URL)
    alt Referencia ya procesada
        I-->>O: Respuesta guardada (sin reprocesar)
    else Referencia nueva
        I->>I: Registra la solicitud
        I->>Q: Encola tarea
        I-->>O: 202 Accepted
        Q->>I: Consumer toma el mensaje
        I->>T: Crea/actualiza tarjeta
        T-->>I: Resultado
        I->>O: Webhook (estado final)
    end
```
