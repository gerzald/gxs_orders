using gxs_orders.Api.Application.Common;
using gxs_orders.Api.Application.Common.Results;
using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Application.Orders.States;

public abstract class OrderState : IOrderState
{
    public abstract OrderStatus Status { get; }
    public abstract IReadOnlyCollection<OrderStatus> AllowedTransitions { get; }

    public async Task<Result> TransitionToAsync(Order order, OrderStatus target, CancellationToken cancellationToken = default)
    {
        if (!AllowedTransitions.Contains(target))
            return Result.BusinessRuleViolation($"No se puede cambiar la orden de '{Status}' a '{target}'.");

        await OnExitAsync(order, cancellationToken);

        order.Status = target;
        order.UpdatedAt = DateTime.UtcNow;
        order.UpdatedBy = AuditUser.System;
        return Result.Ok();
    }

    protected virtual Task OnExitAsync(Order order, CancellationToken cancellationToken) => Task.CompletedTask;
}
