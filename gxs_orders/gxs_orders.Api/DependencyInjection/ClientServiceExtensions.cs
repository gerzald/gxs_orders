using gxs_orders.Api.Application.Common.Integrations.TaskPlatform;
using gxs_orders.Api.Clients.TaskPlatform.Fake;
using gxs_orders.Api.Clients.TaskPlatform.Http;

namespace gxs_orders.Api.DependencyInjection;

public static class ClientServiceExtensions
{
    public static IServiceCollection AddClients(this IServiceCollection services, IConfiguration configuration)
    {
        IConfigurationSection section = configuration.GetSection(TaskPlatformOptions.SectionName);
        services.Configure<TaskPlatformOptions>(section);

        string client = section[nameof(TaskPlatformOptions.Client)] ?? "Http";

        if (string.Equals(client, "Fake", StringComparison.OrdinalIgnoreCase))
        {
            services.AddSingleton<ITaskPlatformClient, FakeTaskPlatformClient>();
            return services;
        }

        TaskPlatformOptions options = section.Get<TaskPlatformOptions>() ?? new();

        services.AddHttpClient<ITaskPlatformClient, HttpTaskPlatformClient>(httpClient =>
            {
                httpClient.BaseAddress = new Uri(options.BaseUrl);
            })
            .AddTaskPlatformResilience(options);

        return services;
    }
}
