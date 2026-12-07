using gxs_taskplatform.Api.Domain.Entities.Tasks;

namespace gxs_taskplatform.Api.Application.Tasks;

public interface ITaskRequestRepository
{
    Task<TaskRequest?> GetByKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default);

    Task<List<string>> GetUnfinishedKeysAsync(CancellationToken cancellationToken = default);

    Task<bool> TryAddAsync(TaskRequest taskRequest, CancellationToken cancellationToken = default);
}
