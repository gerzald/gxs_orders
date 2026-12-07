using gxs.core.Webhooks;

namespace gxs_taskplatform.Api.Application.Common.Integrations.Webhooks;

public interface IWebhookNotifier
{
    Task<bool> NotifyAsync(string callbackUrl, TaskPlatformNotification notification, CancellationToken cancellationToken = default);
}
