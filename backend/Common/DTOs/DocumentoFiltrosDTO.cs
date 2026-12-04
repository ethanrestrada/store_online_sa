namespace Common.DTOs;

public sealed class DocumentoFiltrosDTO
{
    public string? Busqueda
    {
        get; set;
    }
    public DateOnly? FechaDesde
    {
        get; set;
    }
    public DateOnly? FechaHasta
    {
        get; set;
    }

    public void Validar()
    {
        if (Busqueda?.Trim().Length > 100)
            throw new ArgumentException("La búsqueda admite hasta 100 caracteres.");
        if (FechaDesde.HasValue && FechaHasta.HasValue && FechaDesde > FechaHasta)
            throw new ArgumentException("La fecha inicial no puede ser posterior a la final.");
    }

    public DateTime? DesdeUtc => FechaDesde?.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
    public DateTime? HastaUtcExclusiva => FechaHasta is { } hasta && hasta < DateOnly.MaxValue
        ? hasta.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc) : null;
}