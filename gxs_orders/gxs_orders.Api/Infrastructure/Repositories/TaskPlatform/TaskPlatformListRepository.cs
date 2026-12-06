using gxs_orders.Api.Application.Common.Integrations.TaskPlatform;
using gxs_orders.Api.Domain.Entities.Orders;
using gxs_orders.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace gxs_orders.Api.Infrastructure.Repositories.TaskPlatform;

public class TaskPlatformListRepository(OrdersDbContext db) : ITaskPlatformListRepository
{
    public Task<string?> GetExternalListIdAsync(string platform, OrderStatus status, CancellationToken cancellationToken = default)
    {
        return db.TaskPlatformLists
                .AsNoTracking()
                .Where(l => l.Platform == platform && l.Status == status)
                .Select(l => (string?)l.ExternalListId)
                .FirstOrDefaultAsync(cancellationToken);
    }
}
