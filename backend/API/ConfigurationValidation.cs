using Npgsql;
using System.Text;

namespace API;

public static class ConfigurationValidation
{
    public static void Validate(IConfiguration config)
    {
        _ = Backups.BackupScheduleOptions.Read(config);
        if (string.IsNullOrWhiteSpace(config["Jwt:Secret"]) 
            || Encoding.UTF8.GetByteCount(config["Jwt:Secret"]!) < 32 
            || string.IsNullOrWhiteSpace(config["Jwt:Issuer"]) 
            || string.IsNullOrWhiteSpace(config["Jwt:Audience"]))
            throw new InvalidOperationException("Configure Jwt:Secret (al menos 32 bytes), Jwt:Issuer y Jwt:Audience.");
        
        var connection = config.GetConnectionString("DefaultConnection");
        
        if (string.IsNullOrWhiteSpace(connection)) 
            throw new InvalidOperationException("Configure ConnectionStrings:DefaultConnection.");
        
        NpgsqlConnectionStringBuilder db;
        
        try { 
            db = new(connection); 
        }
        catch (ArgumentException) { 
            throw new InvalidOperationException("La cadena de conexión PostgreSQL no tiene un formato válido."); 
        }
        
        if (string.IsNullOrWhiteSpace(db.Host) 
            || string.IsNullOrWhiteSpace(db.Database) 
            || string.IsNullOrWhiteSpace(db.Username))
            throw new InvalidOperationException("La conexión PostgreSQL debe indicar Host, Database y Username.");
       
        var enabled = config["Backup:Enabled"];
       
        if (enabled is not null && !bool.TryParse(enabled, out _))
            throw new InvalidOperationException("Backup:Enabled debe ser true o false.");
        
        if (enabled?.Equals("true", StringComparison.OrdinalIgnoreCase) != true) return;
        
        if (!Uri.TryCreate(config["Supabase:Url"], UriKind.Absolute, out var uri) 
            || uri.Scheme != "https" 
            || string.IsNullOrWhiteSpace(config["Supabase:ApiKey"])
            || string.IsNullOrWhiteSpace(config["Supabase:Bucket"]))
            throw new InvalidOperationException("Configure Supabase:Url, Supabase:ApiKey y Supabase:Bucket para habilitar respaldos.");
        
        if (config["Backup:TimeoutSeconds"] is { } timeout && (!int.TryParse(timeout, out var seconds) || seconds <= 0))
            throw new InvalidOperationException("Backup:TimeoutSeconds debe ser un entero positivo.");
    }
}
