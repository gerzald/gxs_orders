using gxs.core.Persistence;
using gxs_orders.Api.Application.Common;
using gxs_orders.Api.Application.Orders.Events;
using gxs_orders.Api.Application.Orders.Integrations;
using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Application.Orders.Observers;

public class TaskPlatformOrderStatusObserver : IOrderStatusObserver
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITaskPlatformSynchronizer _synchronizer;

    public TaskPlatformOrderStatusObserver(IUnitOfWork unitOfWork, ITaskPlatformSynchronizer synchronizer)
    {
        _unitOfWork = unitOfWork;
        _synchronizer = synchronizer;
    }

    public async Task OnStatusChangedAsync(OrderStatusChanged statusChanged, CancellationToken cancellationToken = default)
    {
        Order order = statusChanged.Order;

        OrderStatusTransaction transaction = new()
        {
            OrderId = order.Id,
            Status = statusChanged.Status,
            IdempotencyKey = Guid.NewGuid(),
            CreatedAt = DateTime.UtcNow,
            CreatedBy = AuditUser.System
        };
        order.StatusTransactions.Add(transaction);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _synchronizer.SendAsync(order, transaction, cancellationToken);
    }
}
