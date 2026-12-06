using gxs_orders.Api.Application.Orders.Events;
using gxs_orders.Api.Application.Orders.States;
using Moq;

namespace gxs_orders.Tests.Application.Orders.States;

internal static class OrderStateTestFactory
{
    public static OrderStateResolver CreateResolver(IOrderStatusPublisher? publisher = null)
    {
        publisher ??= Mock.Of<IOrderStatusPublisher>();

        OrderStateResolver resolver = new(new List<IOrderState>
        {
            new RecibidaState(publisher),
            new EnRevisionState(publisher),
            new AprobadaState(publisher),
            new EnProduccionState(publisher),
            new EnviadaState(publisher),
            new EntregadaState(publisher),
            new RechazadaState(publisher)
        });

        return resolver;
    }
}
