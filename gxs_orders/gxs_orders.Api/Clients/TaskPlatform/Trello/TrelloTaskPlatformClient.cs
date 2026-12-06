using gxs_orders.Api.Application.Common.Integrations.TaskPlatform;
using Microsoft.Extensions.Options;

namespace gxs_orders.Api.Clients.TaskPlatform.Trello;

public class TrelloTaskPlatformClient : ITaskPlatformClient
{
    private readonly HttpClient _httpClient;
    private readonly TrelloOptions _options;

    public TrelloTaskPlatformClient(HttpClient httpClient, IOptions<TrelloOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<string> CreateTaskAsync(TaskPlatformRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.ListId))
            throw new ArgumentException("El ListId es requerido para crear una tarea.", nameof(request));

        Dictionary<string, string?> query = BuildQuery(request);

        using HttpResponseMessage response = await _httpClient.PostAsync(BuildUrl("cards", query), null, cancellationToken);

        return await ReadCardIdAsync(response, cancellationToken);
    }

    public async Task<string> UpdateTaskAsync(string taskId, TaskPlatformRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(taskId))
            throw new ArgumentException("El Id de la tarea es requerido.", nameof(taskId));

        using HttpResponseMessage response = await _httpClient.PutAsync(
            BuildUrl($"cards/{Uri.EscapeDataString(taskId)}", BuildQuery(request)), null, cancellationToken);

        return await ReadCardIdAsync(response, cancellationToken);
    }

    private static Dictionary<string, string?> BuildQuery(TaskPlatformRequest request)
    {
        Dictionary<string, string?> query = new() { ["name"] = request.Title };

        if (!string.IsNullOrWhiteSpace(request.ListId))
            query["idList"] = request.ListId;

        if (request.Description is not null)
            query["desc"] = request.Description;

        if (request.DueDate is not null)
            query["due"] = request.DueDate.Value.ToUniversalTime().ToString("o");

        return query;
    }

    private string BuildUrl(string path, Dictionary<string, string?> query)
    {
        query["key"] = _options.ApiKey;
        query["token"] = _options.Token;

        string queryString = string.Join("&", query.Select(kv =>
            $"{Uri.EscapeDataString(kv.Key)}={Uri.EscapeDataString(kv.Value ?? string.Empty)}"));

        return $"{path}?{queryString}";
    }

    private static async Task<string> ReadCardIdAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (!response.IsSuccessStatusCode)
        {
            string body = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new TaskPlatformException(
                $"Trello respondió {(int)response.StatusCode}: {body}", response.StatusCode);
        }

        TrelloCardResponse? card = await response.Content.ReadFromJsonAsync<TrelloCardResponse>(cancellationToken);

        if (card is null || string.IsNullOrEmpty(card.Id))
            throw new TaskPlatformException("Trello no devolvió el Id de la tarjeta.", response.StatusCode);

        return card.Id;
    }
}
