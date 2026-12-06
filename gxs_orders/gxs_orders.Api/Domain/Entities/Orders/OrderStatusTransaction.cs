using gxs_orders.Api.Domain.Common;

namespace gxs_orders.Api.Domain.Entities.Orders;

public class OrderStatusTransaction : BaseEntity
{
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public OrderStatus Status { get; set; }
    public Guid IdempotencyKey { get; set; }
    public DateTime? SyncedAt { get; set; }
}
