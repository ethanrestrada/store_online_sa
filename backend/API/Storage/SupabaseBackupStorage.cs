using Business.Interfaces.Usuarios;

namespace API.Storage;

public sealed class SupabaseBackupStorage(IConfiguration configuration) : IBackupStorage
{
    public async Task UploadAsync(string path, CancellationToken cancellationToken)
    {
        var url = configuration["Supabase:Url"];
        var key = configuration["Supabase:ApiKey"];
        var bucket = configuration["Supabase:Bucket"];

        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) 
            || uri.Scheme != "https" 
            || string.IsNullOrWhiteSpace(key) 
            || string.IsNullOrWhiteSpace(bucket))
            throw new InvalidOperationException("Configure la URL, clave y bucket de Supabase para respaldos.");
        
        cancellationToken.ThrowIfCancellationRequested();
        var client = new Supabase.Client(url!, key!);
        
        await client.InitializeAsync();
        cancellationToken.ThrowIfCancellationRequested();
        await client.Storage.From(bucket!).Upload(path, Path.GetFileName(path),
            new Supabase.Storage.FileOptions { Upsert = false }, null, false, cancellationToken);
        
        cancellationToken.ThrowIfCancellationRequested();
    }
}
