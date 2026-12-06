using gxs_taskplatform.Api.Application.Tasks;

namespace gxs_taskplatform.Api.DependencyInjection;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ITaskService, TaskService>();

        return services;
    }
}
