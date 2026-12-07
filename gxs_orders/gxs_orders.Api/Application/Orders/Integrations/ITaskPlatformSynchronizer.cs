using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Application.Orders.Integrations;

public interface ITaskPlatformSynchronizer
{
    Task SendAsync(Order order, OrderStatusTransaction transaction, CancellationToken cancellationToken = default);
}
