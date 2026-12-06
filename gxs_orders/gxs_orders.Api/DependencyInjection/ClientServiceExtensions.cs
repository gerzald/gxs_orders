using gxs_orders.Api.Application.Common.Integrations.TaskPlatform;
using gxs_orders.Api.Clients.TaskPlatform.Fake;

namespace gxs_orders.Api.DependencyInjection;

public static class ClientServiceExtensions
{
    public static IServiceCollection AddClients(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<ITaskPlatformClient, FakeTaskPlatformClient>();

        return services;
    }
}
