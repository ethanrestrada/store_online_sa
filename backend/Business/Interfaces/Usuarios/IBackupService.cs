namespace Business.Interfaces.Usuarios;

public interface IBackupService
{
    Task GenerarBackupAsync(CancellationToken cancellationToken = default);
}
