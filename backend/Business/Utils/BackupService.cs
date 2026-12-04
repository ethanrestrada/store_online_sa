using Business.Interfaces.Usuarios;
using Common.Interfaces;
using Common.Shared;

namespace Business.Utils;

public sealed class BackupService(IDatabaseBackupExporter exporter, IBackupStorage storage, bool enabled,
    BackupExecutionLock executionLock) : IBackupService
{
    public async Task GenerarBackupAsync(CancellationToken cancellationToken = default)
    {
        if (!enabled) 
            throw new FeatureUnavailableException("Los respaldos están deshabilitados. Configure Backup:Enabled y sus opciones.");
        
        if (!await executionLock.Semaphore.WaitAsync(0, cancellationToken))
            throw new ConflictException("Ya hay un respaldo en ejecución. Espere a que termine.");
        try
        {
            await exporter.ExportAsync(storage.UploadAsync, cancellationToken);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new FeatureUnavailableException("El respaldo superó el tiempo límite configurado.");
        }
        finally { executionLock.Semaphore.Release(); }
    }
}
