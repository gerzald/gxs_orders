using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Application.Orders.States;

public class EntregadaState : OrderState
{
    public override OrderStatus Status => OrderStatus.Entregada;
    public override IReadOnlyCollection<OrderStatus> AllowedTransitions { get; } = [];
}
