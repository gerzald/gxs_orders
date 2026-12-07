using gxs_taskplatform.Api.Application.Tasks;
using gxs_taskplatform.Api.Application.Tasks.Processing;

namespace gxs_taskplatform.Api.Workers;

public class TaskProcessingWorker : BackgroundService
{
    private readonly ITaskQueue _queue;
    private readonly IServiceScopeFactory _scopeFactory;

    public TaskProcessingWorker(ITaskQueue queue, IServiceScopeFactory scopeFactory)
    {
        _queue = queue;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await RequeueUnfinishedAsync(stoppingToken);

        await _queue.ConsumeAsync(key => ProcessAsync(key, stoppingToken), stoppingToken);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async Task ProcessAsync(string key, CancellationToken cancellationToken)
    {
        try
        {
            using IServiceScope scope = _scopeFactory.CreateScope();
            ITaskProcessor processor = scope.ServiceProvider.GetRequiredService<ITaskProcessor>();
            await processor.ProcessAsync(key, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
        }
    }

    private async Task RequeueUnfinishedAsync(CancellationToken cancellationToken)
    {
        try
        {
            using IServiceScope scope = _scopeFactory.CreateScope();
            ITaskRequestRepository requestRepository = scope.ServiceProvider.GetRequiredService<ITaskRequestRepository>();
            List<string> keys = await requestRepository.GetUnfinishedKeysAsync(cancellationToken);

            foreach (string key in keys)
                await _queue.EnqueueAsync(key, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
        }
    }
}
