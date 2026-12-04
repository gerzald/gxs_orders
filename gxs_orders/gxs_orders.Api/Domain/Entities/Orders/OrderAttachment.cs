namespace gxs_orders.Api.Domain.Entities.Orders;

public class OrderAttachment
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public string Url { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
}
