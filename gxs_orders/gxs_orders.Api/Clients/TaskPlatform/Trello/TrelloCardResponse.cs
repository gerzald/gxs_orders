using System.Text.Json.Serialization;

namespace gxs_orders.Api.Clients.TaskPlatform.Trello;

internal sealed class TrelloCardResponse
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
}
