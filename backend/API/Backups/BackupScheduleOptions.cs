namespace API.Backups;

public sealed record BackupScheduleOptions(bool Enabled, TimeSpan Interval)
{
    public static BackupScheduleOptions Read(IConfiguration configuration)
    {
        var enabledValue = configuration["Backup:Schedule:Enabled"];
        
        if (enabledValue is not null && !bool.TryParse(enabledValue, out _))
            throw new InvalidOperationException("Backup:Schedule:Enabled debe ser true o false.");
        
        var enabled = bool.TryParse(enabledValue, out var value) && value;
        var minutesValue = configuration["Backup:Schedule:IntervalMinutes"];
        var minutes = 1440;
        
        if (minutesValue is not null && (!int.TryParse(minutesValue, out minutes) || minutes < 1 || minutes > 43200))
            throw new InvalidOperationException("Backup:Schedule:IntervalMinutes debe estar entre 1 y 43200.");
        
        if (enabled && !string.Equals(configuration["Backup:Enabled"], "true", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("La programación requiere Backup:Enabled=true.");
        
        return new(enabled, TimeSpan.FromMinutes(minutes));
    }
}