using gxs_orders.Api.Application.Common.Integrations.TaskPlatform;

namespace gxs_orders.Api.Clients.TaskPlatform.Fake;

public class FakeTaskPlatformClient : ITaskPlatformClient
{
    public Task CreateTaskAsync(TaskPlatformRequest request, string idempotencyKey, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    public Task UpdateTaskAsync(string taskId, TaskPlatformRequest request, string idempotencyKey, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}
