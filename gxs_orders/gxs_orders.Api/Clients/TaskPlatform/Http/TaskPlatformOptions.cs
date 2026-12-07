namespace gxs_orders.Api.Clients.TaskPlatform.Http;

public class TaskPlatformOptions
{
    public const string SectionName = "TaskPlatform";

    public string Client { get; set; } = "Http";
    public string BaseUrl { get; set; } = string.Empty;
    public string CallbackUrl { get; set; } = string.Empty;
}
