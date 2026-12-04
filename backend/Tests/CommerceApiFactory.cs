using Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace StoreOnline.Tests;

public sealed class CommerceApiFactory(string connection) : WebApplicationFactory<Program>
{
    public ConcurrentQueue<string> Errors { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:DefaultConnection", connection);
        builder.UseSetting("Jwt:Secret", "StoreOnline-Postgres-Tests-Signing-Key-At-Least-32-Bytes");
        builder.UseSetting("Jwt:Issuer", "Commerce.Tests");
        builder.UseSetting("Jwt:Audience", "Commerce.Tests");
        builder.ConfigureTestServices(services =>
        {
            services.AddLogging(logging => logging.AddProvider(new ErrorLogProvider(Errors)));
            services.RemoveAll<AppDbContext>();
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.AddDbContext<AppDbContext>(o => o.UseNpgsql(connection).UseSnakeCaseNamingConvention());
        });
    }

    private sealed class ErrorLogProvider(ConcurrentQueue<string> errors) : ILoggerProvider
    {
        public ILogger CreateLogger(string categoryName) => new ErrorLogger(categoryName, errors);
        public void Dispose()
        {
        }
    }
    private sealed class ErrorLogger(string category, ConcurrentQueue<string> errors) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel level) => level >= LogLevel.Error;
        public void Log<TState>(LogLevel level, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (IsEnabled(level))
                errors.Enqueue($"{category}: {formatter(state, exception)}\n{exception}");
        }
    }
}