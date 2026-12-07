namespace gxs_taskplatform.Api.Application.Tasks.Processing;

public interface ITaskQueue
{
    ValueTask EnqueueAsync(string idempotencyKey, CancellationToken cancellationToken = default);

    Task ConsumeAsync(Func<string, Task> handler, CancellationToken cancellationToken);
}
