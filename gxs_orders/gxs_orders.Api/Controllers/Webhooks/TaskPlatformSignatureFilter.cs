using System.Text;
using gxs.core.Webhooks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace gxs_orders.Api.Controllers.Webhooks;

public class TaskPlatformSignatureFilter : IAsyncResourceFilter
{
    public const string SecretConfigKey = "Webhooks:TaskPlatform:Secret";

    private readonly string _secret;

    public TaskPlatformSignatureFilter(IConfiguration configuration)
    {
        _secret = configuration[SecretConfigKey] ?? string.Empty;
    }

    public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
    {
        HttpRequest request = context.HttpContext.Request;
        request.EnableBuffering();

        string body;
        using (StreamReader reader = new(request.Body, Encoding.UTF8, false, 1024, true))
        {
            body = await reader.ReadToEndAsync(context.HttpContext.RequestAborted);
        }
        request.Body.Position = 0;

        string? timestamp = request.Headers[WebhookSignature.TimestampHeader];
        string? signature = request.Headers[WebhookSignature.SignatureHeader];

        if (!WebhookSignature.IsValid(_secret, timestamp, body, signature))
        {
            context.Result = new UnauthorizedObjectResult(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Firma del webhook inválida."
            });
            return;
        }

        await next();
    }
}
