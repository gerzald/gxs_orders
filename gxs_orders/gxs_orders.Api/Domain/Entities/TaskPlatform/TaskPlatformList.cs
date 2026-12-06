using gxs_orders.Api.Domain.Common;
using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Domain.Entities.TaskPlatform;

public class TaskPlatformList : BaseEntity
{
    public string Platform { get; set; } = string.Empty;
    public OrderStatus Status { get; set; }
    public string ExternalListId { get; set; } = string.Empty;
}
