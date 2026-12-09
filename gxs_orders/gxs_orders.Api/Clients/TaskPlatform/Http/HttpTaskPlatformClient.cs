using System.Net;
using System.Net.Http.Json;
using gxs_orders.Api.Application.Common.Integrations.TaskPlatform;
using Microsoft.Extensions.Options;
using Polly.Timeout;

namespace gxs_orders.Api.Clients.TaskPlatform.Http;

public class HttpTaskPlatformClient : ITaskPlatformClient
{
    private const string IdempotencyKeyHeader = "Idempotency-Key";

    private sealed record TaskPlatformPayload(string Title, string? ListId, string CallbackUrl, string? Description, DateTime? DueDate, IReadOnlyList<string>? ChecklistItems);

    private readonly HttpClient _httpClient;
    private readonly TaskPlatformOptions _options;

    public HttpTaskPlatformClient(HttpClient httpClient, IOptions<TaskPlatformOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public Task CreateTaskAsync(TaskPlatformRequest request, string idempotencyKey, CancellationToken cancellationToken = default)
    {
        return SendAsync(HttpMethod.Post, "api/tasks", request, idempotencyKey, cancellationToken);
    }

    public Task UpdateTaskAsync(string taskId, TaskPlatformRequest request, string idempotencyKey, CancellationToken cancellationToken = default)
    {
        return SendAsync(HttpMethod.Put, $"api/tasks/{Uri.EscapeDataString(taskId)}", request, idempotencyKey, cancellationToken);
    }

    private async Task SendAsync(HttpMethod method, string path, TaskPlatformRequest request, string idempotencyKey, CancellationToken cancellationToken)
    {
        TaskPlatformPayload body = new(request.Title, request.ListId, _options.CallbackUrl, request.Description, request.DueDate, request.ChecklistItems);

        try
        {
            using HttpRequestMessage message = new(method, path)
            {
                Content = JsonContent.Create(body)
            };
            message.Headers.Add(IdempotencyKeyHeader, idempotencyKey);

            using HttpResponseMessage response = await _httpClient.SendAsync(message, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync(cancellationToken);
                throw new TaskPlatformException(
                    $"La plataforma de tareas respondió {(int)response.StatusCode}: {content}", response.StatusCode);
            }
        }
        catch (HttpRequestException ex)
        {
            throw new TaskPlatformException("No fue posible comunicarse con la plataforma de tareas.", ex.StatusCode, ex);
        }
        catch (Exception ex) when (IsTimeout(ex, cancellationToken))
        {
            throw new TaskPlatformException("La plataforma de tareas no respondió a tiempo.", HttpStatusCode.RequestTimeout, ex);
        }
    }

    private static bool IsTimeout(Exception exception, CancellationToken cancellationToken)
    {
        bool isTimeoutException = exception is TimeoutRejectedException or TaskCanceledException;
        return isTimeoutException && !cancellationToken.IsCancellationRequested;
    }
}
