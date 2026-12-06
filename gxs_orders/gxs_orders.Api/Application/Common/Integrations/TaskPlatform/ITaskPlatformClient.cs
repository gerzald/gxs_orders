namespace gxs_orders.Api.Application.Common.Integrations.TaskPlatform;

public interface ITaskPlatformClient
{
    Task<string> CreateTaskAsync(TaskPlatformRequest request, string idempotencyKey, CancellationToken cancellationToken = default);

    Task<string> UpdateTaskAsync(string taskId, TaskPlatformRequest request, string idempotencyKey, CancellationToken cancellationToken = default);
}
