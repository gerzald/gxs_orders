# Actualizar la base de datos

Ejecutar desde `gxs_orders/` (carpeta de `gxs_orders.sln`). Requiere `dotnet-ef` (`dotnet tool install --global dotnet-ef`).

1. Crear migración (la primera vez: `InitialCreate`):

   ```
   dotnet ef migrations add InitialCreate --project gxs_orders.Api --output-dir Infrastructure/Persistence/Migrations
   ```

   `InitialCreate` se usa una sola vez. Para cada cambio posterior del modelo, crear una migración nueva con otro nombre:

   ```
   dotnet ef migrations add NombreDelCambio --project gxs_orders.Api --output-dir Infrastructure/Persistence/Migrations
   ```

2. Aplicarla:

   ```
   $env:ASPNETCORE_ENVIRONMENT = "Development"   # PowerShell
   dotnet ef database update --project gxs_orders.Api
   ```

   En Bash: `ASPNETCORE_ENVIRONMENT=Development dotnet ef database update --project gxs_orders.Api`

Deshacer una migración aún no aplicada: `dotnet ef migrations remove --project gxs_orders.Api`
