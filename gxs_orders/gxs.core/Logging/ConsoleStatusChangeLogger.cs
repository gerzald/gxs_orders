using Microsoft.Extensions.Logging;

namespace gxs.core.Logging;

public class ConsoleStatusChangeLogger : IStatusChangeLogger
{
    private readonly ILogger<ConsoleStatusChangeLogger> _logger;

    public ConsoleStatusChangeLogger(ILogger<ConsoleStatusChangeLogger> logger)
    {
        _logger = logger;
    }

    public Task LogAsync(StatusChangeEntry entry, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "{Entity} {EntityId} - Nuevo estado: {CurrentStatus} - Fecha: {ChangedAt:yyyy-MM-dd HH:mm:ss}",
            entry.Entity,
            entry.EntityId,
            entry.CurrentStatus,
            entry.ChangedAt);

        return Task.CompletedTask;
    }
}
