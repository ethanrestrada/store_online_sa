namespace Common.Interfaces;

public interface IDatabaseBackupExporter
{
    Task ExportAsync(Func<string, CancellationToken, Task> consume, CancellationToken cancellationToken = default);
}
