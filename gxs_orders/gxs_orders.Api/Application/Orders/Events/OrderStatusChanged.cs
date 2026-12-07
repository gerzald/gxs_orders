using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Application.Orders.Events;

public sealed record OrderStatusChanged(Order Order, OrderStatus Status);
