using Microsoft.Extensions.Http.Resilience;
using Polly;
using Polly.Retry;

namespace gxs_orders.Api.Clients.TaskPlatform.Http;

public static class TaskPlatformHttpClientBuilderExtensions
{
    public static IHttpResiliencePipelineBuilder AddTaskPlatformResilience(this IHttpClientBuilder builder, TaskPlatformOptions options)
    {
        return builder.AddResilienceHandler("task-platform", pipeline =>
        {
            pipeline.AddTimeout(TimeSpan.FromSeconds(options.TotalTimeoutSeconds));
            pipeline.AddRetry(new HttpRetryStrategyOptions
            {
                MaxRetryAttempts = options.MaxRetryAttempts,
                BackoffType = DelayBackoffType.Exponential,
                Delay = TimeSpan.FromSeconds(options.RetryDelaySeconds),
                UseJitter = true
            });
            pipeline.AddTimeout(TimeSpan.FromSeconds(options.AttemptTimeoutSeconds));
        });
    }
}
