using gxs.core.Results;
using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Application.Orders.States;

public interface IOrderState
{
    OrderStatus Status { get; }
    IReadOnlyCollection<OrderStatus> AllowedTransitions { get; }
    Task<Result> TransitionToAsync(Order order, OrderStatus target, CancellationToken cancellationToken = default);
}
