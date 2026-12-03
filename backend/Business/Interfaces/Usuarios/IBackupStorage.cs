namespace Business.Interfaces.Usuarios;

public interface IBackupStorage
{
    Task UploadAsync(string path, CancellationToken cancellationToken);
}
