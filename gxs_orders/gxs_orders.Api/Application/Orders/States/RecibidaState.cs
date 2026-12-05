using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Application.Orders.States;

public class RecibidaState : OrderState
{
    public override OrderStatus Status => OrderStatus.Recibida;
    public override IReadOnlyCollection<OrderStatus> AllowedTransitions { get; } = [OrderStatus.EnRevision];
}
