using gxs_orders.Api.Domain.Common;
using gxs_orders.Api.Domain.Entities.Customers;

namespace gxs_orders.Api.Domain.Entities.Orders;

public class Order : BaseEntity
{
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public DateTime OrderDate { get; set; }
    public string? Description { get; set; }
    public OrderStatus Status { get; set; }
    public string? TaskId { get; set; }
    public List<OrderStatusTransaction> StatusTransactions { get; set; } = new();
    public List<OrderDetail> OrderDetails { get; set; } = new();
    public List<OrderAttachment> OrderAttachments { get; set; } = new();
}
