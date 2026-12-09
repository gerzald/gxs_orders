using gxs.core.Persistence;
using gxs.core.Web;
using gxs_taskplatform.Api.Application.Tasks;
using gxs_taskplatform.Api.Infrastructure.Persistence;
using gxs_taskplatform.Api.Infrastructure.Repositories.Tasks;
using Microsoft.EntityFrameworkCore;

namespace gxs_taskplatform.Api.DependencyInjection;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<TaskPlatformDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("TaskPlatformDb"),
                sqlOptions => sqlOptions.EnableRetryOnFailure()));

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<TaskPlatformDbContext>());

        services.AddHealthChecks()
            .AddDbContextCheck<TaskPlatformDbContext>("taskplatform-db", tags: [HealthCheckExtensions.ReadyTag]);

        services.AddScoped<ITaskRequestRepository, TaskRequestRepository>();

        return services;
    }
}
