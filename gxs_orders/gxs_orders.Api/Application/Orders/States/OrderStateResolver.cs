using gxs_orders.Api.Domain.Common;
using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Application.Orders.States;

public class OrderStateResolver : IOrderStateResolver
{
    private readonly IEnumerable<IOrderState> _states;

    public OrderStateResolver(IEnumerable<IOrderState> states)
    {
        _states = states;
    }

    public IOrderState Resolve(OrderStatus status)
        => _states.FirstOrDefault(s => s.Status == status)
           ?? throw new DomainException($"Estado de orden no soportado: '{status}'.");
}
