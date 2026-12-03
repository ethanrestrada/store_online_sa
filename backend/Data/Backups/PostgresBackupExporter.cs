using System.Diagnostics;
using Common.Interfaces;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Data.Backups;

public sealed class PostgresBackupExporter(IConfiguration configuration) : IDatabaseBackupExporter
{
    public async Task ExportAsync(Func<string, CancellationToken, Task> consume, CancellationToken cancellationToken = default)
    {
        var connection = configuration.GetConnectionString("DefaultConnection");
        
        if (string.IsNullOrWhiteSpace(connection)) 
            throw new InvalidOperationException("Configure la conexión PostgreSQL.");
        
        var db = new NpgsqlConnectionStringBuilder(connection);
        
        if (string.IsNullOrWhiteSpace(db.Host) 
            || string.IsNullOrWhiteSpace(db.Database) 
            || string.IsNullOrWhiteSpace(db.Username))
            throw new InvalidOperationException("La conexión de respaldos debe indicar servidor, base y usuario.");
        
        var executable = configuration["Backup:PgDumpPath"];
        
        if (string.IsNullOrWhiteSpace(executable)) 
            executable = "pg_dump";
        
        var timeoutValue = configuration["Backup:TimeoutSeconds"];
        
        var timeoutSeconds = timeoutValue is null 
            ? 120 
            : int.TryParse(timeoutValue, out var seconds)
                ? seconds 
                : throw new InvalidOperationException("El tiempo límite del respaldo debe ser un número entero.");
        
        if (timeoutSeconds <= 0) 
            throw new InvalidOperationException("El tiempo límite del respaldo debe ser positivo.");
        
        var directory = Path.Combine(Path.GetTempPath(), "storeonline-backup-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        
        try
        {
            var passfile = Path.Combine(directory, "pgpass.conf");
            
            static string Escape(string value) => value.Replace("\\", "\\\\").Replace(":", "\\:");
            
            await File.WriteAllTextAsync(passfile, 
                string.Join(":", 
                    new[] { db.Host, 
                        db.Port.ToString(), 
                        db.Database!, 
                        db.Username!,
                        db.Password ?? "" }.Select(Escape)), cancellationToken);
            
            if (!OperatingSystem.IsWindows()) 
                File.SetUnixFileMode(passfile, UnixFileMode.UserRead | UnixFileMode.UserWrite);
            
            var file = Path.Combine(directory, $"backup_{DateTime.UtcNow:yyyyMMdd_HHmmss}_{Guid.NewGuid():N}.backup");
            
            var start = new ProcessStartInfo(executable)
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };
            
            foreach (var arg in new[] { "--no-password", "-h", db.Host, "-p", db.Port.ToString(), "-U", db.Username!, "-F", "c", "-b", "-f", file, db.Database! })
                start.ArgumentList.Add(arg);
            
            start.Environment["PGPASSFILE"] = passfile;
            start.Environment.Remove("PGPASSWORD");
            
            start.Environment["PGSSLMODE"] = db.SslMode switch
            {
                SslMode.VerifyFull => "verify-full",
                SslMode.VerifyCA => "verify-ca",
                _ => db.SslMode.ToString().ToLowerInvariant()
            };
            
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            
            timeout.CancelAfter(TimeSpan.FromSeconds(timeoutSeconds));
            
            using var process = new Process { StartInfo = start };
            
            try { process.Start(); }
            catch (System.ComponentModel.Win32Exception ex)
            { throw new InvalidOperationException("No se pudo iniciar pg_dump. Configure Backup:PgDumpPath o instale las herramientas PostgreSQL en PATH.", ex); }
            
            var stdout = process.StandardOutput.ReadToEndAsync();
            var stderr = process.StandardError.ReadToEndAsync();
            
            try { await process.WaitForExitAsync(timeout.Token); }
            catch (OperationCanceledException)
            {
                if (!process.HasExited) process.Kill(entireProcessTree: true);
                await process.WaitForExitAsync(CancellationToken.None);
                await Task.WhenAll(stdout, stderr);
                throw;
            }
            
            await Task.WhenAll(stdout, stderr);
            
            if (process.ExitCode != 0 || !File.Exists(file) || new FileInfo(file).Length == 0)
                throw new InvalidOperationException($"pg_dump no completó el respaldo (código {process.ExitCode}). Verifique conexión, permisos y versión de PostgreSQL.");
            
            await consume(file, timeout.Token);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }
}
