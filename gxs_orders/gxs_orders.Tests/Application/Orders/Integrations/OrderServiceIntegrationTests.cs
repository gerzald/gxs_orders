using gxs.core.Persistence;
using gxs.core.Results;
using gxs_orders.Api.Application.Common.Integrations.TaskPlatform;
using gxs_orders.Api.Application.Customers;
using gxs_orders.Api.Application.Orders;
using gxs_orders.Api.Application.Orders.Dtos;
using gxs_orders.Api.Application.Products;
using gxs_orders.Api.DependencyInjection;
using gxs_orders.Api.Domain.Entities.Customers;
using gxs_orders.Api.Domain.Entities.Orders;
using gxs_orders.Api.Domain.Entities.Products;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace gxs_orders.Tests.Application.Orders.Integrations;

public class OrderServiceIntegrationTests
{
    private const string ListId = "list-1";
    private const int CustomerId = 1;
    private const int ProductId = 10;
    private const int OrderId = 7;

    private readonly Mock<ITaskPlatformClient> _client = new();
    private readonly ServiceProvider _provider;

    public OrderServiceIntegrationTests()
    {
        _provider = BuildProvider();
    }

    private ServiceProvider BuildProvider()
    {
        TShirt product = new() { Id = ProductId, Name = "Camiseta Logo", Color = "Rojo", Size = "M" };

        ServiceCollection services = new();
        services.AddLogging();
        services.AddApplication();
        services.AddSingleton(CreateCustomerRepository().Object);
        services.AddSingleton(CreateProductRepository(product).Object);
        services.AddSingleton(CreateOrderRepository(product).Object);
        services.AddSingleton(CreateTaskPlatformListRepository().Object);
        services.AddSingleton(new Mock<IUnitOfWork>().Object);
        services.AddSingleton(_client.Object);

        return services.BuildServiceProvider();
    }

    private static Mock<ICustomerRepository> CreateCustomerRepository()
    {
        Mock<ICustomerRepository> customerRepository = new();
        customerRepository.Setup(r => r.ExistsAsync(CustomerId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        return customerRepository;
    }

    private static Mock<IProductRepository> CreateProductRepository(Product product)
    {
        IReadOnlyList<Product> products = new List<Product> { product };
        Mock<IProductRepository> productRepository = new();
        productRepository.Setup(r => r.ListByIdsAsync(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);
        return productRepository;
    }

    private static Mock<IOrderRepository> CreateOrderRepository(Product product)
    {
        Order? storedOrder = null;
        Mock<IOrderRepository> orderRepository = new();
        orderRepository.Setup(r => r.Add(It.IsAny<Order>())).Callback<Order>(order =>
        {
            order.Id = OrderId;
            order.Customer = new Customer { Id = CustomerId, Name = "Ana" };
            foreach (OrderDetail detail in order.OrderDetails)
                detail.Product = product;
            storedOrder = order;
        });
        orderRepository.Setup(r => r.GetByIdAsync(OrderId, It.IsAny<CancellationToken>())).ReturnsAsync(() => storedOrder);
        return orderRepository;
    }

    private static Mock<ITaskPlatformListRepository> CreateTaskPlatformListRepository()
    {
        Mock<ITaskPlatformListRepository> taskPlatformListRepository = new();
        taskPlatformListRepository.Setup(r => r.GetExternalListIdAsync(It.IsAny<string>(), It.IsAny<OrderStatus>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ListId);
        return taskPlatformListRepository;
    }

    private static OrderRequest BuildRequest()
    {
        return new OrderRequest
        {
            CustomerId = CustomerId,
            Description = "Pedido urgente",
            Details = [new OrderDetailRequest { ProductId = ProductId, Quantity = 2, Price = 15m }]
        };
    }

    private Func<TaskPlatformRequest?> CaptureCreatedTask()
    {
        TaskPlatformRequest? captured = null;
        _client.Setup(c => c.CreateTaskAsync(It.IsAny<TaskPlatformRequest>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Callback<TaskPlatformRequest, string, CancellationToken>((request, _, _) => captured = request)
            .Returns(Task.CompletedTask);
        return () => captured;
    }

    [Fact]
    public async Task CreateAsync_WhenOrderIsValid_CreatesTaskWithProductsAsChecklist()
    {
        // Arrange
        IOrderService sut = _provider.GetRequiredService<IOrderService>();
        Func<TaskPlatformRequest?> getCreatedTask = CaptureCreatedTask();

        // Act
        Result<OrderResponse> result = await sut.CreateAsync(BuildRequest());

        // Assert
        TaskPlatformRequest? createdTask = getCreatedTask();
        Assert.True(result.IsSuccess);
        Assert.NotNull(createdTask);
        Assert.Equal(ListId, createdTask!.ListId);
        Assert.Equal(new[] { "2 x Camiseta Logo (Color: Rojo, Size: M)" }, createdTask.ChecklistItems);
        Assert.Contains("Pedido urgente", createdTask.Description);
    }
}
