namespace Business.Utils;

// Shared by manual and scheduled backups within this API process.
public sealed class BackupExecutionLock
{
    internal SemaphoreSlim Semaphore { get; } = new(1, 1);
}
