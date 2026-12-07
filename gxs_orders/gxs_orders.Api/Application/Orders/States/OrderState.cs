using gxs_orders.Api.Application.Common;
using gxs_orders.Api.Application.Orders.Events;
using gxs.core.Results;
using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Application.Orders.States;

public abstract class OrderState : IOrderState
{
    private readonly IOrderStatusPublisher _publisher;

    protected OrderState(IOrderStatusPublisher publisher)
    {
        _publisher = publisher;
    }

    public abstract OrderStatus Status { get; }
    public abstract IReadOnlyCollection<OrderStatus> AllowedTransitions { get; }

    public Task<Result> EnterAsync(Order order, CancellationToken cancellationToken = default)
        => MoveToAsync(order, Status, cancellationToken);

    public async Task<Result> TransitionToAsync(Order order, OrderStatus target, CancellationToken cancellationToken = default)
    {
        if (!AllowedTransitions.Contains(target))
            return Result.BusinessRuleViolation($"No se puede cambiar la orden de '{Status}' a '{target}'.");

        order.UpdatedAt = DateTime.UtcNow;
        order.UpdatedBy = AuditUser.System;

        return await MoveToAsync(order, target, cancellationToken);
    }

    private async Task<Result> MoveToAsync(Order order, OrderStatus target, CancellationToken cancellationToken)
    {
        order.Status = target;
        await _publisher.PublishAsync(new OrderStatusChanged(order, target), cancellationToken);
        return Result.Ok();
    }
}
