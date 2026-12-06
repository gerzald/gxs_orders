using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Application.Common.Integrations.TaskPlatform;

public interface ITaskPlatformListRepository
{
    Task<string?> GetExternalListIdAsync(string platform, OrderStatus status, CancellationToken cancellationToken = default);
}
