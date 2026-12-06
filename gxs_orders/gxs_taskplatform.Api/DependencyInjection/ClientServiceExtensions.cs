using gxs_taskplatform.Api.Application.Common.Integrations.TaskPlatform;
using gxs_taskplatform.Api.Clients.TaskPlatform.Trello;
using Microsoft.Extensions.Options;

namespace gxs_taskplatform.Api.DependencyInjection;

public static class ClientServiceExtensions
{
    public static IServiceCollection AddClients(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<TrelloOptions>(configuration.GetSection(TrelloOptions.SectionName));

        services.AddHttpClient<ITaskPlatformClient, TrelloTaskPlatformClient>((sp, client) =>
            client.BaseAddress = new Uri(sp.GetRequiredService<IOptions<TrelloOptions>>().Value.BaseUrl));

        return services;
    }
}
