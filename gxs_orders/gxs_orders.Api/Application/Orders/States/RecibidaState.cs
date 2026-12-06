using gxs_orders.Api.Application.Orders.Events;
using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Application.Orders.States;

public class RecibidaState(IOrderStatusPublisher publisher) : OrderState(publisher)
{
    public override OrderStatus Status => OrderStatus.Recibida;
    public override IReadOnlyCollection<OrderStatus> AllowedTransitions { get; } = [OrderStatus.EnRevision];
}
