namespace gxs_taskplatform.Api.Application.Tasks.Processing;

public interface ITaskProcessor
{
    Task ProcessAsync(string idempotencyKey, CancellationToken cancellationToken = default);
}
