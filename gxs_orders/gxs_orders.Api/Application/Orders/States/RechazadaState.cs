using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Application.Orders.States;

public class RechazadaState : OrderState
{
    public override OrderStatus Status => OrderStatus.Rechazada;
    public override IReadOnlyCollection<OrderStatus> AllowedTransitions { get; } = [];
}
