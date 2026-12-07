using System.Text.Json.Serialization;

namespace gxs.core.Webhooks;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum TaskNotificationOperation
{
    Create,
    Update
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum TaskNotificationStatus
{
    Completed,
    Failed
}

public sealed record TaskPlatformNotification(
    string IdempotencyKey,
    TaskNotificationOperation Operation,
    TaskNotificationStatus Status,
    string? TaskId,
    string? Error,
    DateTime OccurredAt);
