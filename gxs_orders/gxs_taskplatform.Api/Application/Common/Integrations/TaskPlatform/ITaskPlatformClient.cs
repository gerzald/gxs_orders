namespace gxs_taskplatform.Api.Application.Common.Integrations.TaskPlatform;

public interface ITaskPlatformClient
{
    Task<string> CreateTaskAsync(TaskPlatformRequest request, CancellationToken cancellationToken = default);

    Task<string> UpdateTaskAsync(string taskId, TaskPlatformRequest request, CancellationToken cancellationToken = default);

    Task AddChecklistAsync(string taskId, string name, IReadOnlyList<string> items, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TaskPlatformList>> GetListsAsync(string boardId, CancellationToken cancellationToken = default);
}
