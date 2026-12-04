using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using API.Backups;
using Business.Interfaces.Usuarios;
using Business.Utils;
using Common.Interfaces;
using Common.Shared;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace StoreOnline.Tests;

public sealed class BackupTests
{
    [Theory]
    [InlineData("Backup:Schedule:Enabled", "yes")]
    [InlineData("Backup:Schedule:IntervalMinutes", "0")]
    [InlineData("Backup:Schedule:IntervalMinutes", "-1")]
    [InlineData("Backup:Schedule:IntervalMinutes", "43201")]
    [InlineData("Backup:Schedule:IntervalMinutes", "daily")]
    [InlineData("Backup:Schedule:Enabled", "true")]
    public void Invalid_schedule_is_rejected(string key, string value)
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { [key] = value }).Build();
        Assert.Throws<InvalidOperationException>(() => BackupScheduleOptions.Read(config));
    }

    [Fact]
    public void Schedule_is_opt_in_and_interval_is_configurable()
    {
        var values = new Dictionary<string, string?>();
        Assert.False(BackupScheduleOptions.Read(new ConfigurationBuilder().AddInMemoryCollection(values).Build()).Enabled);
        values["Backup:Enabled"] = "true";
        values["Backup:Schedule:Enabled"] = "true";
        values["Backup:Schedule:IntervalMinutes"] = "60";
        var options = BackupScheduleOptions.Read(new ConfigurationBuilder().AddInMemoryCollection(values).Build());
        Assert.True(options.Enabled);
        Assert.Equal(TimeSpan.FromHours(1), options.Interval);
    }

    [Fact]
    public async Task Shared_lock_rejects_overlapping_scopes_and_releases_after_failure()
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var finish = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var exporter = new Mock<IDatabaseBackupExporter>();
        exporter.Setup(e => e.ExportAsync(It.IsAny<Func<string, CancellationToken, Task>>(), It.IsAny<CancellationToken>()))
            .Returns(async () => { started.TrySetResult(); await finish.Task; });
        var gate = new BackupExecutionLock();
        var storage = Mock.Of<IBackupStorage>();
        var first = new BackupService(exporter.Object, storage, true, gate);
        var second = new BackupService(exporter.Object, storage, true, gate);
        var running = first.GenerarBackupAsync();
        await started.Task.WaitAsync(TimeSpan.FromSeconds(5));
        await Assert.ThrowsAsync<ConflictException>(() => second.GenerarBackupAsync());
        finish.SetException(new InvalidOperationException("export failed"));
        await Assert.ThrowsAsync<InvalidOperationException>(() => running);
        exporter.Setup(e => e.ExportAsync(It.IsAny<Func<string, CancellationToken, Task>>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        await second.GenerarBackupAsync();
        exporter.Verify(e => e.ExportAsync(It.IsAny<Func<string, CancellationToken, Task>>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task Disabled_backup_does_not_export_and_timeout_has_a_specific_error()
    {
        var exporter = new Mock<IDatabaseBackupExporter>();
        var gate = new BackupExecutionLock();
        await Assert.ThrowsAsync<FeatureUnavailableException>(() => new BackupService(exporter.Object, Mock.Of<IBackupStorage>(), false, gate).GenerarBackupAsync());
        exporter.VerifyNoOtherCalls();
        exporter.Setup(e => e.ExportAsync(It.IsAny<Func<string, CancellationToken, Task>>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new OperationCanceledException());
        var service = new BackupService(exporter.Object, Mock.Of<IBackupStorage>(), true, gate);
        var error = await Assert.ThrowsAsync<FeatureUnavailableException>(() => service.GenerarBackupAsync());
        Assert.Contains("tiempo límite", error.Message);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => service.GenerarBackupAsync(cancellation.Token));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Scheduler_recovers_from_errors_and_stops_cleanly(bool disabled)
    {
        var completed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var calls = 0;
        var service = new Mock<IBackupService>();
        service.Setup(s => s.GenerarBackupAsync(It.IsAny<CancellationToken>())).Returns(() =>
        {
            if (Interlocked.Increment(ref calls) == 1)
                throw new InvalidOperationException("simulated storage error");
            completed.TrySetResult();
            return Task.CompletedTask;
        });
        using var provider = new ServiceCollection().AddScoped(_ => service.Object).BuildServiceProvider();
        using var scheduler = new BackupScheduler(provider.GetRequiredService<IServiceScopeFactory>(),
            new(!disabled, TimeSpan.FromMilliseconds(10)), TimeProvider.System, NullLogger<BackupScheduler>.Instance);
        await scheduler.StartAsync(CancellationToken.None);
        if (disabled)
            await scheduler.ExecuteTask!.WaitAsync(TimeSpan.FromSeconds(5));
        else
            await completed.Task.WaitAsync(TimeSpan.FromSeconds(5));
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        await scheduler.StopAsync(deadline.Token);
        var stoppedCalls = calls;
        if (disabled)
            Assert.Equal(0, stoppedCalls);
        else
            Assert.True(stoppedCalls >= 2);
        Assert.True(scheduler.ExecuteTask!.IsCompletedSuccessfully);
    }

    [Fact]
    public async Task Stopping_scheduler_cancels_an_in_progress_backup()
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var cancelled = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var service = new Mock<IBackupService>();
        service.Setup(s => s.GenerarBackupAsync(It.IsAny<CancellationToken>())).Returns(async (CancellationToken token) =>
        {
            started.TrySetResult();
            try
            {
                await Task.Delay(Timeout.InfiniteTimeSpan, token);
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { cancelled.TrySetResult(); throw; }
        });
        using var provider = new ServiceCollection().AddScoped(_ => service.Object).BuildServiceProvider();
        using var scheduler = new BackupScheduler(provider.GetRequiredService<IServiceScopeFactory>(),
            new(true, TimeSpan.FromMilliseconds(10)), TimeProvider.System, NullLogger<BackupScheduler>.Instance);
        await scheduler.StartAsync(CancellationToken.None);
        await started.Task.WaitAsync(TimeSpan.FromSeconds(5));
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        await scheduler.StopAsync(deadline.Token);
        Assert.True(cancelled.Task.IsCompletedSuccessfully);
        Assert.True(scheduler.ExecuteTask!.IsCompletedSuccessfully);
    }

    [Fact]
    public async Task Manual_endpoint_returns_json_after_completion_and_propagates_conflict()
    {
        var service = new Mock<IBackupService>();
        service.Setup(s => s.GenerarBackupAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        using var original = new SecurityApiFactory();
        using var factory = original.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IBackupService>();
            services.AddSingleton(service.Object);
        }));
        using var client = factory.CreateClient(new()
        {
            BaseAddress = new Uri("https://localhost")
        });
        using var login = await client.PostAsJsonAsync("/api/usuarios/login", new
        {
            nombreUsuario = "admin",
            contrasena = SecurityApiFactory.Password
        });
        var credentials = await login.Content.ReadFromJsonAsync<JsonElement>();
        client.DefaultRequestHeaders.Authorization = new("Bearer", credentials.GetProperty("token").GetString());
        using var response = await client.PostAsync("/api/backup/ejecutar", null);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType!.MediaType);
        Assert.Contains("almacenado", (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("mensaje").GetString());
        service.Setup(s => s.GenerarBackupAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new ConflictException("Ya hay un respaldo en ejecución."));
        Assert.Equal(HttpStatusCode.Conflict, (await client.PostAsync("/api/backup/ejecutar", null)).StatusCode);
        service.Setup(s => s.GenerarBackupAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new FeatureUnavailableException("Deshabilitado"));
        Assert.Equal(HttpStatusCode.ServiceUnavailable, (await client.PostAsync("/api/backup/ejecutar", null)).StatusCode);
    }
}