using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Application.Orders;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<(List<Order> Items, int TotalCount)> SearchAsync(
        int? customerId, OrderStatus? status, int page, int size, CancellationToken cancellationToken = default);
    void Add(Order order);
    void Remove(Order order);
}
