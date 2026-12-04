using Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace API;

public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var arguments = new ConfigurationBuilder().AddCommandLine(args).Build();
        var environment = arguments["environment"]
            ?? Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")
            ?? Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
            ?? "Development";
        var apiDirectory = arguments["content-root"] ?? FindApiDirectory();

        var configuration = new ConfigurationBuilder()
            .SetBasePath(apiDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile($"appsettings.{environment}.json", optional: true)
            .AddEnvironmentVariables()
            .AddCommandLine(args)
            .Build();

        var connection = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connection))
            throw new InvalidOperationException(
                $"Configure ConnectionStrings:DefaultConnection en API/appsettings.{environment}.json " +
                "o mediante ConnectionStrings__DefaultConnection.");

        return new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(connection)
            .UseSnakeCaseNamingConvention().Options);
    }

    private static string FindApiDirectory()
    {
        foreach (var start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            for (var directory = new DirectoryInfo(start); directory is not null; directory = directory.Parent)
            {
                foreach (var candidate in new[]
                {
                    directory.FullName,
                    Path.Combine(directory.FullName, "API"),
                    Path.Combine(directory.FullName, "backend", "API")
                })
                {
                    if (File.Exists(Path.Combine(candidate, "API.csproj")))
                        return candidate;
                }
            }
        }

        throw new InvalidOperationException(
            "No se encontró el proyecto API. Ejecute dotnet ef desde backend o indique -- --content-root <ruta-de-API>.");
    }
}