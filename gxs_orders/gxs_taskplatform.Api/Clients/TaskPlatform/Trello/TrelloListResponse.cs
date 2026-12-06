using System.Text.Json.Serialization;

namespace gxs_taskplatform.Api.Clients.TaskPlatform.Trello;

internal sealed class TrelloListResponse
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("closed")]
    public bool Closed { get; set; }
}
