using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Application.Orders;

public interface IOrderStatusTransactionRepository
{
    Task<OrderStatusTransaction?> GetByIdempotencyKeyAsync(Guid idempotencyKey, CancellationToken cancellationToken = default);

    Task<List<OrderStatusTransaction>> GetPendingByOrderAsync(int orderId, CancellationToken cancellationToken = default);
}
