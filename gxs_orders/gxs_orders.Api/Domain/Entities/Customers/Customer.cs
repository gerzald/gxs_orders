using gxs_orders.Api.Domain.Common;
using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Domain.Entities.Customers;

public class Customer : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public List<Order> Orders { get; set; } = new();
}
