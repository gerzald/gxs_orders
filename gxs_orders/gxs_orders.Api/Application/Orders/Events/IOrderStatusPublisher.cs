namespace gxs_orders.Api.Application.Orders.Events;

public interface IOrderStatusPublisher
{
    Task PublishAsync(OrderStatusChanged statusChanged, CancellationToken cancellationToken = default);
}
