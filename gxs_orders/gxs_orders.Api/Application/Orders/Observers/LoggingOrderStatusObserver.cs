using gxs_orders.Api.Application.Orders.Events;

namespace gxs_orders.Api.Application.Orders.Observers;

public class LoggingOrderStatusObserver : IOrderStatusObserver
{
    private readonly ILogger<LoggingOrderStatusObserver> _logger;

    public LoggingOrderStatusObserver(ILogger<LoggingOrderStatusObserver> logger)
    {
        _logger = logger;
    }

    public Task OnStatusChangedAsync(OrderStatusChanged statusChanged, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Orden {OrderId} - Nuevo estado: {CurrentStatus} - Fecha: {ChangedAt:yyyy-MM-dd HH:mm:ss}",
            statusChanged.Order.Id,
            statusChanged.Status,
            DateTime.UtcNow);

        return Task.CompletedTask;
    }
}
