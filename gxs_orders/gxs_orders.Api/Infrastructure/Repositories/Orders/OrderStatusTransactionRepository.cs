using gxs_orders.Api.Application.Orders;
using gxs_orders.Api.Domain.Entities.Orders;
using gxs_orders.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace gxs_orders.Api.Infrastructure.Repositories.Orders;

public class OrderStatusTransactionRepository(OrdersDbContext db) : IOrderStatusTransactionRepository
{
    public Task<OrderStatusTransaction?> GetByIdempotencyKeyAsync(Guid idempotencyKey, CancellationToken cancellationToken = default)
    {
        return db.OrderStatusTransactions
            .Include(t => t.Order)
                .ThenInclude(o => o.Customer)
            .FirstOrDefaultAsync(t => t.IdempotencyKey == idempotencyKey, cancellationToken);
    }

    public Task<List<OrderStatusTransaction>> GetPendingByOrderAsync(int orderId, CancellationToken cancellationToken = default)
    {
        return db.OrderStatusTransactions
            .Where(t => t.OrderId == orderId && t.SyncedAt == null)
            .OrderBy(t => t.CreatedAt)
            .ThenBy(t => t.Id)
            .ToListAsync(cancellationToken);
    }
}
