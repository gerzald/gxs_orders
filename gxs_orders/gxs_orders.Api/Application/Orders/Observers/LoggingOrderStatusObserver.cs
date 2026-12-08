using gxs.core.Logging;
using gxs_orders.Api.Application.Orders.Events;

namespace gxs_orders.Api.Application.Orders.Observers;

public class LoggingOrderStatusObserver : IOrderStatusObserver
{
    private readonly IStatusChangeLogger _statusChangeLogger;

    public LoggingOrderStatusObserver(IStatusChangeLogger statusChangeLogger)
    {
        _statusChangeLogger = statusChangeLogger;
    }

    public Task OnStatusChangedAsync(OrderStatusChanged statusChanged, CancellationToken cancellationToken = default)
    {
        StatusChangeEntry entry = new(
            "Orden",
            statusChanged.Order.Id.ToString(),
            statusChanged.Status.ToString(),
            DateTime.UtcNow);

        return _statusChangeLogger.LogAsync(entry, cancellationToken);
    }
}
