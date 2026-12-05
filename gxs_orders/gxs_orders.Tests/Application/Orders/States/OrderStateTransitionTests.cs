using gxs_orders.Api.Application.Common;
using gxs_orders.Api.Application.Common.Results;
using gxs_orders.Api.Application.Orders.States;
using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Tests.Application.Orders.States;

public class OrderStateTransitionTests
{
    private static readonly OrderStateResolver Resolver = new(new List<IOrderState>
    {
        new RecibidaState(),
        new EnRevisionState(),
        new AprobadaState(),
        new EnProduccionState(),
        new EnviadaState(),
        new EntregadaState(),
        new RechazadaState()
    });

    public static IEnumerable<object[]> ValidTransitions => new List<object[]>
    {
        new object[] { OrderStatus.Recibida, OrderStatus.EnRevision },
        new object[] { OrderStatus.EnRevision, OrderStatus.Aprobada },
        new object[] { OrderStatus.EnRevision, OrderStatus.Recibida },
        new object[] { OrderStatus.EnRevision, OrderStatus.Rechazada },
        new object[] { OrderStatus.Aprobada, OrderStatus.EnProduccion },
        new object[] { OrderStatus.EnProduccion, OrderStatus.Enviada },
        new object[] { OrderStatus.Enviada, OrderStatus.Entregada }
    };

    public static IEnumerable<object[]> InvalidTransitions => new List<object[]>
    {
        new object[] { OrderStatus.Recibida, OrderStatus.Aprobada },
        new object[] { OrderStatus.Recibida, OrderStatus.Recibida },
        new object[] { OrderStatus.Aprobada, OrderStatus.Enviada },
        new object[] { OrderStatus.Enviada, OrderStatus.Recibida },
        new object[] { OrderStatus.Entregada, OrderStatus.Recibida },
        new object[] { OrderStatus.Rechazada, OrderStatus.Recibida },
        new object[] { OrderStatus.EnProduccion, OrderStatus.Rechazada }
    };

    [Theory]
    [MemberData(nameof(ValidTransitions))]
    public async Task TransitionToAsync_ValidTransition_ChangesStatusAndAudit(OrderStatus current, OrderStatus target)
    {
        // Arrange
        IOrderState state = Resolver.Resolve(current);
        Order order = new() { Status = current };
        DateTime before = DateTime.UtcNow;

        // Act
        Result result = await state.TransitionToAsync(order, target);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(target, order.Status);
        Assert.NotNull(order.UpdatedAt);
        Assert.True(order.UpdatedAt >= before);
        Assert.Equal(AuditUser.System, order.UpdatedBy);
    }

    [Theory]
    [MemberData(nameof(InvalidTransitions))]
    public async Task TransitionToAsync_InvalidTransition_ReturnsBusinessRuleViolationAndKeepsOrder(OrderStatus current, OrderStatus target)
    {
        // Arrange
        IOrderState state = Resolver.Resolve(current);
        Order order = new() { Status = current };

        // Act
        Result result = await state.TransitionToAsync(order, target);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ResultStatus.BusinessRuleViolation, result.Status);
        Assert.Contains(current.ToString(), result.Errors[0].Message);
        Assert.Contains(target.ToString(), result.Errors[0].Message);
        Assert.Equal(current, order.Status);
        Assert.Null(order.UpdatedAt);
    }

    [Theory]
    [InlineData(OrderStatus.Entregada)]
    [InlineData(OrderStatus.Rechazada)]
    public void AllowedTransitions_FinalState_IsEmpty(OrderStatus finalStatus)
    {
        // Arrange
        IOrderState state = Resolver.Resolve(finalStatus);

        // Act
        IReadOnlyCollection<OrderStatus> allowed = state.AllowedTransitions;

        // Assert
        Assert.Empty(allowed);
    }

    [Theory]
    [InlineData(OrderStatus.Recibida)]
    [InlineData(OrderStatus.EnRevision)]
    [InlineData(OrderStatus.Aprobada)]
    [InlineData(OrderStatus.EnProduccion)]
    [InlineData(OrderStatus.Enviada)]
    [InlineData(OrderStatus.Entregada)]
    [InlineData(OrderStatus.Rechazada)]
    public void Status_EachState_MatchesItsOwnStatus(OrderStatus status)
    {
        // Arrange
        IOrderState state = Resolver.Resolve(status);

        // Act
        OrderStatus actual = state.Status;

        // Assert
        Assert.Equal(status, actual);
    }
}
