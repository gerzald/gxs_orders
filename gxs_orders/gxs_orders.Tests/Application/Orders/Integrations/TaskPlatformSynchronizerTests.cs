using gxs_orders.Api.Application.Common.Integrations.TaskPlatform;
using gxs_orders.Api.Application.Orders;
using gxs_orders.Api.Application.Orders.Integrations;
using gxs_orders.Api.Domain.Entities.Customers;
using gxs_orders.Api.Domain.Entities.Orders;
using gxs_orders.Api.Domain.Entities.Products;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace gxs_orders.Tests.Application.Orders.Integrations;

public class TaskPlatformSynchronizerTests
{
    private const string ListId = "list-1";

    private static Order BuildOrder(string? taskId)
    {
        return new Order
        {
            Id = 7,
            TaskId = taskId,
            Description = "Pedido urgente",
            Customer = new Customer { Name = "Ana" },
            OrderDetails = new List<OrderDetail>
            {
                new()
                {
                    Quantity = 2,
                    Product = new TShirt { Name = "Camiseta Logo", Color = "Rojo", Size = "M" }
                }
            }
        };
    }

    private static (TaskPlatformSynchronizer Sut, Mock<ITaskPlatformClient> Client) CreateSut(Order order)
    {
        Mock<ITaskPlatformListRepository> lists = new();
        lists.Setup(r => r.GetExternalListIdAsync(It.IsAny<string>(), It.IsAny<OrderStatus>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ListId);

        Mock<IOrderRepository> orders = new();
        orders.Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>())).ReturnsAsync(order);

        Mock<ITaskPlatformClient> client = new();

        return (new TaskPlatformSynchronizer(lists.Object, client.Object, orders.Object, NullLogger<TaskPlatformSynchronizer>.Instance), client);
    }

    [Fact]
    public async Task SendAsync_WhenCreatingTask_SendsProductsAsChecklistItemsAndNotInDescription()
    {
        // Arrange
        Order order = BuildOrder(null);
        (TaskPlatformSynchronizer sut, Mock<ITaskPlatformClient> client) = CreateSut(order);
        OrderStatusTransaction transaction = new() { Status = OrderStatus.Recibida, IdempotencyKey = Guid.NewGuid() };
        TaskPlatformRequest? captured = null;
        client.Setup(c => c.CreateTaskAsync(It.IsAny<TaskPlatformRequest>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Callback<TaskPlatformRequest, string, CancellationToken>((r, _, _) => captured = r)
            .Returns(Task.CompletedTask);

        // Act
        await sut.SendAsync(order, transaction);

        // Assert
        Assert.NotNull(captured);
        Assert.Equal(new[] { "2 x Camiseta Logo (Color: Rojo, Size: M)" }, captured!.ChecklistItems);
        Assert.DoesNotContain("Detalle", captured.Description);
        Assert.DoesNotContain("Camiseta Logo", captured.Description);
        Assert.Contains("Pedido urgente", captured.Description);
    }

    [Fact]
    public async Task SendAsync_WhenUpdatingTask_DoesNotSendChecklistItems()
    {
        // Arrange
        Order order = BuildOrder("card-1");
        (TaskPlatformSynchronizer sut, Mock<ITaskPlatformClient> client) = CreateSut(order);
        OrderStatusTransaction transaction = new() { Status = OrderStatus.EnRevision, IdempotencyKey = Guid.NewGuid() };
        TaskPlatformRequest? captured = null;
        client.Setup(c => c.UpdateTaskAsync("card-1", It.IsAny<TaskPlatformRequest>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Callback<string, TaskPlatformRequest, string, CancellationToken>((_, r, _, _) => captured = r)
            .Returns(Task.CompletedTask);

        // Act
        await sut.SendAsync(order, transaction);

        // Assert
        Assert.NotNull(captured);
        Assert.Null(captured!.ChecklistItems);
    }
}
