using gxs_orders.Api.Application.Orders.Events;
using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Application.Orders.States;

public class RechazadaState(IOrderStatusPublisher publisher) : OrderState(publisher)
{
    public override OrderStatus Status => OrderStatus.Rechazada;
    public override IReadOnlyCollection<OrderStatus> AllowedTransitions { get; } = [];
}
