using gxs_taskplatform.Api.Application.Tasks;
using gxs_taskplatform.Api.Domain.Entities.Tasks;
using gxs_taskplatform.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace gxs_taskplatform.Api.Infrastructure.Repositories.Tasks;

public class TaskRequestRepository(TaskPlatformDbContext db) : ITaskRequestRepository
{
    public Task<TaskRequest?> GetByKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default)
    {
        return db.TaskRequests.FirstOrDefaultAsync(r => r.IdempotencyKey == idempotencyKey, cancellationToken);
    }

    public Task<List<string>> GetUnfinishedKeysAsync(CancellationToken cancellationToken = default)
    {
        return db.TaskRequests
            .Where(r => r.Status == TaskRequestStatus.Pending || (r.Status == TaskRequestStatus.Completed && r.NotifiedAt == null))
            .OrderBy(r => r.CreatedAt)
            .Select(r => r.IdempotencyKey)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> TryAddAsync(TaskRequest taskRequest, CancellationToken cancellationToken = default)
    {
        db.TaskRequests.Add(taskRequest);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException)
        {
            db.Entry(taskRequest).State = EntityState.Detached;
            return false;
        }
    }
}
