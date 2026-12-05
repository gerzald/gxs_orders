using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Application.Orders.States;

public class EnRevisionState : OrderState
{
    public override OrderStatus Status => OrderStatus.EnRevision;
    public override IReadOnlyCollection<OrderStatus> AllowedTransitions { get; } = [OrderStatus.Aprobada, OrderStatus.Recibida, OrderStatus.Rechazada];
}
