using gxs.core.Results;
using gxs.core.Webhooks;

namespace gxs_orders.Api.Application.Orders.Webhooks;

public interface ITaskPlatformWebhookService
{
    Task<Result> HandleAsync(TaskPlatformNotification notification, CancellationToken cancellationToken = default);
}
