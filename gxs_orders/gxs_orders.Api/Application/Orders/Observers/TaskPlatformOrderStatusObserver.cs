using gxs.core.Persistence;
using gxs_orders.Api.Application.Common;
using gxs_orders.Api.Application.Common.Integrations.TaskPlatform;
using gxs_orders.Api.Application.Orders.Events;
using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Application.Orders.Observers;

public class TaskPlatformOrderStatusObserver : IOrderStatusObserver
{
    private const string Platform = "Trello";

    private readonly IUnitOfWork _unitOfWork;
    private readonly ITaskPlatformListRepository _lists;
    private readonly ITaskPlatformClient _client;

    public TaskPlatformOrderStatusObserver(
        IUnitOfWork unitOfWork,
        ITaskPlatformListRepository lists,
        ITaskPlatformClient client)
    {
        _unitOfWork = unitOfWork;
        _lists = lists;
        _client = client;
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

        // Persiste estado + transacción (y el Id de la orden al crearla) antes de llamar a la plataforma.
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        try
        {
            string? listId = await _lists.GetExternalListIdAsync(Platform, statusChanged.Status, cancellationToken);
            if (listId is null)
                return;

            TaskPlatformRequest request = new($"Orden #{order.Id}", listId, order.Description);
            string key = transaction.IdempotencyKey.ToString();

            if (order.TaskId is null)
                order.TaskId = await _client.CreateTaskAsync(request, key, cancellationToken);
            else
                await _client.UpdateTaskAsync(order.TaskId, request, key, cancellationToken);

            transaction.SyncedAt = DateTime.UtcNow;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (TaskPlatformException)
        {
            // La transacción queda pendiente (SyncedAt null) para reintentar con la misma key.
        }
    }
}
