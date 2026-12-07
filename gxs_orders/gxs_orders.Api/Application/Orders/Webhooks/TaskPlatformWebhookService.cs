using gxs.core.Persistence;
using gxs.core.Results;
using gxs.core.Webhooks;
using gxs_orders.Api.Application.Common;
using gxs_orders.Api.Application.Orders.Integrations;
using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Application.Orders.Webhooks;

public class TaskPlatformWebhookService : ITaskPlatformWebhookService
{
    private readonly IOrderStatusTransactionRepository _transactionRepository;
    private readonly ITaskPlatformSynchronizer _synchronizer;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<TaskPlatformWebhookService> _logger;

    public TaskPlatformWebhookService(
        IOrderStatusTransactionRepository transactionRepository,
        ITaskPlatformSynchronizer synchronizer,
        IUnitOfWork unitOfWork,
        ILogger<TaskPlatformWebhookService> logger)
    {
        _transactionRepository = transactionRepository;
        _synchronizer = synchronizer;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Result> HandleAsync(TaskPlatformNotification notification, CancellationToken cancellationToken = default)
    {
        if (!Guid.TryParse(notification.IdempotencyKey, out Guid idempotencyKey))
            return Result.ValidationError("La clave de idempotencia no es válida.", nameof(notification.IdempotencyKey));

        OrderStatusTransaction? transaction = await _transactionRepository.GetByIdempotencyKeyAsync(idempotencyKey, cancellationToken);
        if (transaction is null || transaction.Order is null)
            return Result.NotFound($"No existe una transacción con la clave '{notification.IdempotencyKey}'.");

        if (transaction.SyncedAt is not null)
            return Result.Ok();

        if (notification.Status == TaskNotificationStatus.Failed)
        {
            _logger.LogWarning(
                "La plataforma de tareas falló para la orden {OrderId} en estado {Status}: {Error}",
                transaction.OrderId, transaction.Status, notification.Error);
            return Result.Ok();
        }

        bool assignsTask = transaction.Status == OrderStatus.Recibida
            && notification.Operation == TaskNotificationOperation.Create;

        if (assignsTask && string.IsNullOrWhiteSpace(notification.TaskId))
            return Result.BusinessRuleViolation("La notificación de una tarea en estado 'Recibida' debe incluir el TaskId.");

        Order order = transaction.Order;

        if (assignsTask)
        {
            if (string.IsNullOrEmpty(order.TaskId))
                order.TaskId = notification.TaskId;

            order.UpdatedAt = DateTime.UtcNow;
            order.UpdatedBy = AuditUser.System;
        }

        transaction.SyncedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (assignsTask)
            await SendPendingAsync(order, cancellationToken);

        return Result.Ok();
    }

    private async Task SendPendingAsync(Order order, CancellationToken cancellationToken)
    {
        List<OrderStatusTransaction> pending = await _transactionRepository.GetPendingByOrderAsync(order.Id, cancellationToken);

        foreach (OrderStatusTransaction transaction in pending)
            await _synchronizer.SendAsync(order, transaction, cancellationToken);
    }
}
