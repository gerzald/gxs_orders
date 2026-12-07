using gxs_taskplatform.Api.Application.Tasks.Processing;
using gxs_taskplatform.Api.Messaging;
using gxs_taskplatform.Api.Workers;

namespace gxs_taskplatform.Api.DependencyInjection;

public static class MessagingServiceExtensions
{
    public static IServiceCollection AddMessaging(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<RabbitMqOptions>(configuration.GetSection(RabbitMqOptions.SectionName));

        services.AddSingleton<ITaskQueue, RabbitMqTaskQueue>();
        services.AddHostedService<TaskProcessingWorker>();

        return services;
    }
}
