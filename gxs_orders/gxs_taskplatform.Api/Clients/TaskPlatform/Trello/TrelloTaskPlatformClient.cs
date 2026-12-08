using gxs_taskplatform.Api.Application.Common.Integrations.TaskPlatform;
using Microsoft.Extensions.Options;

namespace gxs_taskplatform.Api.Clients.TaskPlatform.Trello;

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

        try
        {
            using HttpResponseMessage response = await _httpClient.PostAsync(BuildUrl("cards", query), null, cancellationToken);

            return await ReadCardIdAsync(response, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            throw new TaskPlatformException("No fue posible comunicarse con Trello.", ex.StatusCode, ex);
        }
    }

    public async Task<string> UpdateTaskAsync(string taskId, TaskPlatformRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(taskId))
            throw new ArgumentException("El Id de la tarea es requerido.", nameof(taskId));

        try
        {
            using HttpResponseMessage response = await _httpClient.PutAsync(
                BuildUrl($"cards/{Uri.EscapeDataString(taskId)}", BuildQuery(request)), null, cancellationToken);

            return await ReadCardIdAsync(response, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            throw new TaskPlatformException("No fue posible comunicarse con Trello.", ex.StatusCode, ex);
        }
    }

    public async Task AddChecklistAsync(string taskId, string name, IReadOnlyList<string> items, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(taskId))
            throw new ArgumentException("El Id de la tarea es requerido.", nameof(taskId));

        try
        {
            Dictionary<string, string?> checklistQuery = new() { ["idCard"] = taskId, ["name"] = name };

            using HttpResponseMessage checklistResponse = await _httpClient.PostAsync(
                BuildUrl("checklists", checklistQuery), null, cancellationToken);
            await EnsureSuccessAsync(checklistResponse, cancellationToken);

            TrelloChecklistResponse? checklist = await checklistResponse.Content
                .ReadFromJsonAsync<TrelloChecklistResponse>(cancellationToken);

            if (checklist is null || string.IsNullOrEmpty(checklist.Id))
                throw new TaskPlatformException("Trello no devolvió el Id del checklist.", checklistResponse.StatusCode);

            foreach (string item in items)
            {
                Dictionary<string, string?> itemQuery = new() { ["name"] = item };

                using HttpResponseMessage itemResponse = await _httpClient.PostAsync(
                    BuildUrl($"checklists/{Uri.EscapeDataString(checklist.Id)}/checkItems", itemQuery), null, cancellationToken);
                await EnsureSuccessAsync(itemResponse, cancellationToken);
            }
        }
        catch (HttpRequestException ex)
        {
            throw new TaskPlatformException("No fue posible comunicarse con Trello.", ex.StatusCode, ex);
        }
    }

    public async Task<IReadOnlyList<TaskPlatformList>> GetListsAsync(string boardId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(boardId))
            throw new ArgumentException("El Id del tablero es requerido.", nameof(boardId));

        Dictionary<string, string?> query = new() { ["fields"] = "name,closed" };

        try
        {
            using HttpResponseMessage response = await _httpClient.GetAsync(
                BuildUrl($"boards/{Uri.EscapeDataString(boardId)}/lists", query), cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                string body = await response.Content.ReadAsStringAsync(cancellationToken);
                throw new TaskPlatformException(
                    $"Trello respondió {(int)response.StatusCode}: {body}", response.StatusCode);
            }

            List<TrelloListResponse>? lists = await response.Content.ReadFromJsonAsync<List<TrelloListResponse>>(cancellationToken);

            return (lists ?? new List<TrelloListResponse>())
                .Select(list => new TaskPlatformList(list.Id, list.Name, list.Closed))
                .ToList();
        }
        catch (HttpRequestException ex)
        {
            throw new TaskPlatformException("No fue posible comunicarse con Trello.", ex.StatusCode, ex);
        }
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

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
            return;

        string body = await response.Content.ReadAsStringAsync(cancellationToken);
        throw new TaskPlatformException(
            $"Trello respondió {(int)response.StatusCode}: {body}", response.StatusCode);
    }

    private static async Task<string> ReadCardIdAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        await EnsureSuccessAsync(response, cancellationToken);

        TrelloCardResponse? card = await response.Content.ReadFromJsonAsync<TrelloCardResponse>(cancellationToken);

        if (card is null || string.IsNullOrEmpty(card.Id))
            throw new TaskPlatformException("Trello no devolvió el Id de la tarjeta.", response.StatusCode);

        return card.Id;
    }
}
