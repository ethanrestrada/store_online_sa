using Microsoft.Extensions.Configuration;
using System.Diagnostics;

namespace Business.Utils
{
    public class BackupService
    {
        private readonly IConfiguration _config;

        public BackupService(IConfiguration config)
        {
            _config = config;
        }

        public async Task GenerarBackupAsync()
        {
           
            var connectionString = _config.GetConnectionString("DefaultConnection");
            var database = ObtenerParametro(connectionString, "Database");
            var user = ObtenerParametro(connectionString, "Username");
            var password = ObtenerParametro(connectionString, "Password");
            var host = ObtenerParametro(connectionString, "Host");
            var port = ObtenerParametro(connectionString, "Port");

            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var backupFile = Path.Combine(Path.GetTempPath(), $"{database}_backup_{timestamp}.sql");

            var pgDumpPath = @"";

            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = pgDumpPath,
                    Arguments = $"-h {host} -p {port} -U {user} -F c -b -v -f \"{backupFile}\" {database}",
                    RedirectStandardInput = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();
            await process.StandardInput.WriteLineAsync(password);
            process.StandardInput.Close();

            string error = await process.StandardError.ReadToEndAsync();
            await process.WaitForExitAsync();

            if (!File.Exists(backupFile))
                throw new Exception($"Error al generar backup: {error}");

            await SubirASupabaseAsync(backupFile);

            LimpiarBackupsLocales(database);
        }

        private async Task SubirASupabaseAsync(string filePath)
        {
            var url = _config["Supabase:Url"];
            var key = _config["Supabase:ApiKey"];
            var bucket = _config["Supabase:Bucket"];

            var client = new Supabase.Client(url, key);
            await client.InitializeAsync();

            var storage = client.Storage;
            var bucketRef = storage.From(bucket);

            var fileName = Path.GetFileName(filePath);
            var fileBytes = await File.ReadAllBytesAsync(filePath);

            await bucketRef.Upload(filePath, fileName, new Supabase.Storage.FileOptions { Upsert = true });
        }

        private static string ObtenerParametro(string connectionString, string key)
        {
            var partes = connectionString.Split(';');
            foreach (var parte in partes)
            {
                var kv = parte.Split('=');
                if (kv.Length == 2 && kv[0].Trim().Equals(key, StringComparison.OrdinalIgnoreCase))
                    return kv[1].Trim();
            }
            return "";
        }

        private static void LimpiarBackupsLocales(string database)
        {
            var dir = Path.GetTempPath();
            foreach (var file in Directory.GetFiles(dir, $"{database}_backup_*.sql"))
            {
                var info = new FileInfo(file);
                if (info.CreationTime < DateTime.Now.AddDays(-7))
                    File.Delete(file);
            }
        }
    }
}
