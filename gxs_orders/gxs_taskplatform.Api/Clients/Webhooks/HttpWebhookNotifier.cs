using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using gxs.core.Webhooks;
using gxs_taskplatform.Api.Application.Common.Integrations.Webhooks;
using Microsoft.Extensions.Options;

namespace gxs_taskplatform.Api.Clients.Webhooks;

public class HttpWebhookNotifier : IWebhookNotifier
{
    private const int MaxAttempts = 3;

    private static readonly JsonSerializerOptions JsonOptions = CreateJsonOptions();

    private readonly HttpClient _httpClient;
    private readonly WebhookOptions _options;
    private readonly ILogger<HttpWebhookNotifier> _logger;

    public HttpWebhookNotifier(HttpClient httpClient, IOptions<WebhookOptions> options, ILogger<HttpWebhookNotifier> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<bool> NotifyAsync(string callbackUrl, TaskPlatformNotification notification, CancellationToken cancellationToken = default)
    {
        string body = JsonSerializer.Serialize(notification, JsonOptions);

        for (int attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            if (await TrySendAsync(callbackUrl, body, cancellationToken))
                return true;

            if (attempt < MaxAttempts)
                await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt - 1)), cancellationToken);
        }

        return false;
    }

    private async Task<bool> TrySendAsync(string callbackUrl, string body, CancellationToken cancellationToken)
    {
        try
        {
            string timestamp = WebhookSignature.CreateTimestamp();
            using HttpRequestMessage request = new(HttpMethod.Post, callbackUrl)
            {
                Content = new StringContent(body, Encoding.UTF8, new MediaTypeHeaderValue("application/json"))
            };
            request.Headers.Add(WebhookSignature.TimestampHeader, timestamp);
            request.Headers.Add(WebhookSignature.SignatureHeader, WebhookSignature.Compute(_options.Secret, timestamp, body));

            using HttpResponseMessage response = await _httpClient.SendAsync(request, cancellationToken);
            if (response.IsSuccessStatusCode)
                return true;

            _logger.LogWarning("El webhook {CallbackUrl} respondió {StatusCode}.", callbackUrl, (int)response.StatusCode);
            return false;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "No fue posible notificar el webhook {CallbackUrl}.", callbackUrl);
            return false;
        }
    }

    private static JsonSerializerOptions CreateJsonOptions()
    {
        JsonSerializerOptions options = new(JsonSerializerDefaults.Web);
        options.Converters.Add(new JsonStringEnumConverter());
        return options;
    }
}
