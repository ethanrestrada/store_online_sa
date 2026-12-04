using Business.Interfaces.Usuarios;
using Common.Shared;

namespace API.Backups;

public sealed class BackupScheduler(IServiceScopeFactory scopeFactory, BackupScheduleOptions options,
    TimeProvider clock, ILogger<BackupScheduler> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!options.Enabled) return;
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // Delay after completion: a slow backup never queues missed executions.
                await Task.Delay(options.Interval, clock, stoppingToken);
                await using var scope = scopeFactory.CreateAsyncScope();
                await scope.ServiceProvider.GetRequiredService<IBackupService>().GenerarBackupAsync(stoppingToken);
                logger.LogInformation("Respaldo programado completado.");
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
            catch (ConflictException) { logger.LogInformation("Respaldo programado omitido: ya hay uno en ejecución."); }
            catch (Exception ex) { logger.LogError(ex, "Falló el respaldo programado; se intentará en el próximo intervalo."); }
        }
    }
}
