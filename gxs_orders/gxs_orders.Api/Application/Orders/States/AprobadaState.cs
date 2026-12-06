using gxs_orders.Api.Application.Orders.Events;
using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Application.Orders.States;

public class AprobadaState(IOrderStatusPublisher publisher) : OrderState(publisher)
{
    public override OrderStatus Status => OrderStatus.Aprobada;
    public override IReadOnlyCollection<OrderStatus> AllowedTransitions { get; } = [OrderStatus.EnProduccion];
}
