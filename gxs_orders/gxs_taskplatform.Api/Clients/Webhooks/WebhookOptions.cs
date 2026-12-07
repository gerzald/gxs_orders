namespace gxs_taskplatform.Api.Clients.Webhooks;

public class WebhookOptions
{
    public const string SectionName = "Webhooks";

    public string Secret { get; set; } = string.Empty;
}
