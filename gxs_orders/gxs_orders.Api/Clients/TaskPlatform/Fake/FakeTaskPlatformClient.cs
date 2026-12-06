using gxs_orders.Api.Application.Common.Integrations.TaskPlatform;

namespace gxs_orders.Api.Clients.TaskPlatform.Fake;

public class FakeTaskPlatformClient : ITaskPlatformClient
{
    public Task<string> CreateTaskAsync(TaskPlatformRequest request, string idempotencyKey, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Guid.NewGuid().ToString("N"));
    }

    public Task<string> UpdateTaskAsync(string taskId, TaskPlatformRequest request, string idempotencyKey, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(taskId);
    }
}
