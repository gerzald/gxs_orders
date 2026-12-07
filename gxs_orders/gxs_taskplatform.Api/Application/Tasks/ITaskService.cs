using gxs.core.Results;
using gxs_taskplatform.Api.Application.Tasks.Dtos;

namespace gxs_taskplatform.Api.Application.Tasks;

public interface ITaskService
{
    Task<Result<TaskRequestResponse>> CreateAsync(string? idempotencyKey, CreateTaskRequest request, CancellationToken cancellationToken = default);

    Task<Result<TaskRequestResponse>> UpdateAsync(string? idempotencyKey, string taskId, UpdateTaskRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TaskListResponse>>> GetListsAsync(string boardId, CancellationToken cancellationToken = default);

    Task<Result<TaskRequestResponse>> GetRequestAsync(string idempotencyKey, CancellationToken cancellationToken = default);
}
