namespace gxs_taskplatform.Api.Application.Common.Integrations.TaskPlatform;

public sealed record TaskPlatformRequest(
    string Title,
    string? ListId = null,
    string? Description = null,
    DateTime? DueDate = null);
