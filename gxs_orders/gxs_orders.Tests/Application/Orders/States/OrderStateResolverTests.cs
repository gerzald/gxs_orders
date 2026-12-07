using gxs_orders.Api.Application.Orders.Events;
using gxs_orders.Api.Application.Orders.States;
using gxs_orders.Api.Domain.Common;
using gxs_orders.Api.Domain.Entities.Orders;
using Moq;

namespace gxs_orders.Tests.Application.Orders.States;

public class OrderStateResolverTests
{
    [Theory]
    [InlineData(OrderStatus.Recibida)]
    [InlineData(OrderStatus.EnRevision)]
    [InlineData(OrderStatus.Aprobada)]
    [InlineData(OrderStatus.EnProduccion)]
    [InlineData(OrderStatus.Enviada)]
    [InlineData(OrderStatus.Entregada)]
    [InlineData(OrderStatus.Rechazada)]
    public void Resolve_RegisteredStatus_ReturnsMatchingState(OrderStatus status)
    {
        // Arrange
        OrderStateResolver resolver = OrderStateTestFactory.CreateResolver();

        // Act
        IOrderState state = resolver.Resolve(status);

        // Assert
        Assert.Equal(status, state.Status);
    }

    [Fact]
    public void Resolve_UnregisteredStatus_ThrowsDomainException()
    {
        // Arrange
        IOrderStatusPublisher publisher = Mock.Of<IOrderStatusPublisher>();
        OrderStateResolver resolver = new(new List<IOrderState> { new RecibidaState(publisher) });

        // Act
        Action act = () => resolver.Resolve(OrderStatus.Aprobada);

        // Assert
        Assert.Throws<DomainException>(act);
    }
}
