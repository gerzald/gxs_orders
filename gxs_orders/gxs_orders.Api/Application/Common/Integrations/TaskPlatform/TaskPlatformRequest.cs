namespace gxs_orders.Api.Application.Common.Integrations.TaskPlatform;

public sealed record TaskPlatformRequest(
    string Title,
    string? ListId = null,
    string? Description = null,
    DateTime? DueDate = null,
    IReadOnlyList<string>? ChecklistItems = null);
