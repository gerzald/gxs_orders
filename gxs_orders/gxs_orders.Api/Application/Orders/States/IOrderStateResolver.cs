using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Application.Orders.States;

public interface IOrderStateResolver
{
    IOrderState Resolve(OrderStatus status);
}
