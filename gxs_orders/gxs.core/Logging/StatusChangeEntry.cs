namespace gxs.core.Logging;

public sealed record StatusChangeEntry(string Entity, string EntityId, string CurrentStatus, DateTime ChangedAt);
