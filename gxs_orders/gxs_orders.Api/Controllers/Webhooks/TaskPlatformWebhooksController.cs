using gxs.core.Web;
using gxs.core.Webhooks;
using gxs_orders.Api.Application.Orders.Webhooks;
using Microsoft.AspNetCore.Mvc;

namespace gxs_orders.Api.Controllers.Webhooks;

[ApiController]
[Route("api/webhooks/taskplatform")]
[ServiceFilter(typeof(TaskPlatformSignatureFilter))]
public class TaskPlatformWebhooksController : ControllerBase
{
    private readonly ITaskPlatformWebhookService _webhooks;

    public TaskPlatformWebhooksController(ITaskPlatformWebhookService webhooks)
    {
        _webhooks = webhooks;
    }

    [HttpPost]
    public async Task<IActionResult> Receive(TaskPlatformNotification notification, CancellationToken cancellationToken)
    {
        return this.ToActionResult(await _webhooks.HandleAsync(notification, cancellationToken));
    }
}
