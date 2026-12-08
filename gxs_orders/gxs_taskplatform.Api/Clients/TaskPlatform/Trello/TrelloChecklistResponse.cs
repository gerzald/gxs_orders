using System.Text.Json.Serialization;

namespace gxs_taskplatform.Api.Clients.TaskPlatform.Trello;

internal sealed class TrelloChecklistResponse
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
}
