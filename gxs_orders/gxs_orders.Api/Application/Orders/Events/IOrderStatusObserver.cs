namespace gxs_orders.Api.Application.Orders.Events;

public interface IOrderStatusObserver
{
    Task OnStatusChangedAsync(OrderStatusChanged statusChanged, CancellationToken cancellationToken = default);
}
