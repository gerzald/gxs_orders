using gxs_orders.Api.Application.Orders;
using gxs_orders.Api.Domain.Entities.Orders;
using gxs_orders.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace gxs_orders.Api.Infrastructure.Repositories.Orders;

public class OrderRepository(OrdersDbContext db) : IOrderRepository
{
    public Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => db.Orders.FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Order>> ListAsync(
        int? customerId, OrderStatus? status, CancellationToken cancellationToken = default)
    {
        IQueryable<Order> query = db.Orders.AsNoTracking();

        if (customerId.HasValue)
            query = query.Where(o => o.CustomerId == customerId.Value);
        if (status.HasValue)
            query = query.Where(o => o.Status == status.Value);

        return await query.OrderByDescending(o => o.CreatedAt).ToListAsync(cancellationToken);
    }

    public void Add(Order order) => db.Orders.Add(order);
}
