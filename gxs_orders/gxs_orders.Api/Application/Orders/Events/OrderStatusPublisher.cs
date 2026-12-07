namespace gxs_orders.Api.Application.Orders.Events;

public class OrderStatusPublisher : IOrderStatusPublisher
{
    private readonly IEnumerable<IOrderStatusObserver> _observers;

    public OrderStatusPublisher(IEnumerable<IOrderStatusObserver> observers)
    {
        _observers = observers;
    }

    public async Task PublishAsync(OrderStatusChanged statusChanged, CancellationToken cancellationToken = default)
    {
        foreach (IOrderStatusObserver observer in _observers)
            await observer.OnStatusChangedAsync(statusChanged, cancellationToken);
    }
}
