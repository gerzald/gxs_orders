using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Application.Orders.States;

public class EnProduccionState : OrderState
{
    public override OrderStatus Status => OrderStatus.EnProduccion;
    public override IReadOnlyCollection<OrderStatus> AllowedTransitions { get; } = [OrderStatus.Enviada];
}
