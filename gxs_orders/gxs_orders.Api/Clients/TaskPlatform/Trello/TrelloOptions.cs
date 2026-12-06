namespace gxs_orders.Api.Clients.TaskPlatform.Trello;

public class TrelloOptions
{
    public const string SectionName = "Trello";
    public const string PlatformName = "Trello";

    public string BaseUrl { get; set; } = "https://api.trello.com/1/";
    public string ApiKey { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
}
