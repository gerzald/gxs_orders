namespace gxs_orders.Api.Application.Common.Integrations.TaskPlatform;

public interface ITaskPlatformClient
{
    Task CreateTaskAsync(TaskPlatformRequest request, string idempotencyKey, CancellationToken cancellationToken = default);

    Task UpdateTaskAsync(string taskId, TaskPlatformRequest request, string idempotencyKey, CancellationToken cancellationToken = default);
}
