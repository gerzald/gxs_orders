using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Application.Orders.States;

public class EnviadaState : OrderState
{
    public override OrderStatus Status => OrderStatus.Enviada;
    public override IReadOnlyCollection<OrderStatus> AllowedTransitions { get; } = [OrderStatus.Entregada];
}
