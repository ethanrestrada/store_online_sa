using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Xunit;

namespace StoreOnline.Tests;

public sealed class PostgresFactAttribute : FactAttribute
{
    public PostgresFactAttribute()
    {
        if (Environment.GetEnvironmentVariable("STOREONLINE_POSTGRES_TESTS") != "1")
            Skip = "Set STOREONLINE_POSTGRES_TESTS=1 to run against an isolated temporary PostgreSQL cluster.";
    }
}

public sealed class PostgresFixture : IDisposable
{
    private string? directory;
    private bool started;
    public int Port
    {
        get; private set;
    }
    public static string Tool(string name) => Path.Combine(
        Environment.GetEnvironmentVariable("STOREONLINE_PG_BIN") ?? "", name + (OperatingSystem.IsWindows() ? ".exe" : ""));

    public PostgresFixture()
    {
        if (Environment.GetEnvironmentVariable("STOREONLINE_POSTGRES_TESTS") != "1")
            return;
        directory = Path.Combine(Path.GetTempPath(), "storeonline-pg-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        Port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        try
        {
            Run(Tool("initdb"), "-D", Path.Combine(directory, "data"), "-U", "storeonline_test", "--auth=trust", "--encoding=UTF8", "--no-locale");
            // Use only loopback TCP; Ubuntu's default socket directory may require another OS user.
            File.AppendAllText(Path.Combine(directory, "data", "postgresql.conf"), "\nunix_socket_directories = ''\n");
            Run(Tool("pg_ctl"), "-D", Path.Combine(directory, "data"), "-l", Path.Combine(directory, "postgres.log"),
                "-o", $"-h 127.0.0.1 -p {Port} -F", "-w", "-t", "20", "start");
            started = true;
        }
        catch { Dispose(); throw; }
    }
    public string NewConnection() => new NpgsqlConnectionStringBuilder
    {
        Host = "127.0.0.1",
        Port = Port,
        Username = "storeonline_test",
        Database = "case_" + Guid.NewGuid().ToString("N"),
        SslMode = SslMode.Disable,
        IncludeErrorDetail = true
    }.ConnectionString;
    public AppDbContext Context(string connection) => new(new DbContextOptionsBuilder<AppDbContext>()
        .UseNpgsql(connection).UseSnakeCaseNamingConvention().Options);
    public static string Run(string executable, params string[] args)
    {
        var backgroundLauncher = Path.GetFileNameWithoutExtension(executable).Equals("pg_ctl", StringComparison.OrdinalIgnoreCase);
        var start = new ProcessStartInfo(executable)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = !backgroundLauncher,
            RedirectStandardError = !backgroundLauncher
        };
        foreach (var arg in args)
            start.ArgumentList.Add(arg);
        using var process = Process.Start(start)!;
        var output = backgroundLauncher ? Task.FromResult("") : process.StandardOutput.ReadToEndAsync();
        var error = backgroundLauncher ? Task.FromResult("") : process.StandardError.ReadToEndAsync();
        if (!process.WaitForExit(30000))
        {
            process.Kill(true);
            process.WaitForExit();
            throw new TimeoutException($"{Path.GetFileName(executable)} timed out.");
        }
        Task.WaitAll(output, error);
        if (process.ExitCode != 0)
            throw new InvalidOperationException($"{Path.GetFileName(executable)}: {error.Result}");
        return output.Result;
    }
    public void Dispose()
    {
        NpgsqlConnection.ClearAllPools();
        if (started || directory is not null && File.Exists(Path.Combine(directory, "data", "postmaster.pid")))
        {
            Run(Tool("pg_ctl"), "-D", Path.Combine(directory!, "data"), "-m", "fast", "-w", "stop");
            started = false;
        }
        if (directory is not null && Directory.Exists(directory))
            Directory.Delete(directory, true);
    }
}