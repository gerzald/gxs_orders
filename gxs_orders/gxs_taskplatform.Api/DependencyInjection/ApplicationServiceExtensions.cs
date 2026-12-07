using gxs_taskplatform.Api.Application.Tasks;
using gxs_taskplatform.Api.Application.Tasks.Processing;

namespace gxs_taskplatform.Api.DependencyInjection;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ITaskService, TaskService>();
        services.AddScoped<ITaskProcessor, TaskProcessor>();

        return services;
    }
}
