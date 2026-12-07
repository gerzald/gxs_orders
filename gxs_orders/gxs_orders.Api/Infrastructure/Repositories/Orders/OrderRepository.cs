using gxs_orders.Api.Application.Orders;
using gxs_orders.Api.Domain.Entities.Orders;
using gxs_orders.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace gxs_orders.Api.Infrastructure.Repositories.Orders;

public class OrderRepository(OrdersDbContext db) : IOrderRepository
{
    public async Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await db.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderDetails)
                .ThenInclude(d => d.Product)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
    }

    public async Task<(List<Order> Items, int TotalCount)> SearchAsync(
        int? customerId, OrderStatus? status, int page, int size, CancellationToken cancellationToken = default)
    {
        IQueryable<Order> query = db.Orders.AsNoTracking();

        if (customerId.HasValue)
            query = query.Where(o => o.CustomerId == customerId.Value);
        if (status.HasValue)
            query = query.Where(o => o.Status == status.Value);

        int totalCount = await query.CountAsync(cancellationToken);

        List<Order> items = await query
            .OrderByDescending(o => o.CreatedAt)
            .ThenByDescending(o => o.Id)
            .Skip((page - 1) * size)
            .Take(size)
            .Include(o => o.OrderDetails)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public void Add(Order order)
    {
        db.Orders.Add(order);
    }

    public void Remove(Order order)
    {
        db.Orders.Remove(order);
    }
}
