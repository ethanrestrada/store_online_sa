using Business.Interfaces.Usuarios;
using Common.Interfaces;
using Common.Shared;

namespace Business.Utils;

public sealed class BackupService(IDatabaseBackupExporter exporter, IBackupStorage storage, bool enabled) : IBackupService
{
    public Task GenerarBackupAsync(CancellationToken cancellationToken = default)
    {
        if (!enabled) 
            throw new FeatureUnavailableException("Los respaldos están deshabilitados. Configure Backup:Enabled y sus opciones.");
        
        return exporter.ExportAsync(storage.UploadAsync, cancellationToken);
    }
}
