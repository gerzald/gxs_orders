namespace gxs.core.Logging;

public interface IStatusChangeLogger
{
    Task LogAsync(StatusChangeEntry entry, CancellationToken cancellationToken = default);
}
