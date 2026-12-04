using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Application.Orders;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Order>> ListAsync(int? customerId, OrderStatus? status, CancellationToken cancellationToken = default);
    void Add(Order order);
}
