using Common.DTOs;
using Common.Shared;
using Entities.Ventas;
using Microsoft.EntityFrameworkCore;

namespace Data.Queries;

public sealed class ReporteQueries(AppDbContext db)
{
    private IQueryable<Venta> Compras(DateOnly desde, DateOnly hasta, int? sucursalId, int? clienteId)
    {
        if (desde > hasta)
            throw new ArgumentException("La fecha inicial no puede superar la fecha final.");
        if (sucursalId is <= 0 || clienteId is <= 0)
            throw new ArgumentException("Los identificadores deben ser positivos.");
        var inicio = desde.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var query = db.Ventas.AsNoTracking().Where(v => v.Estado == "PAGADO" && v.Fecha >= inicio);
        if (hasta < DateOnly.MaxValue)
        {
            var fin = hasta.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(v => v.Fecha < fin);
        }
        if (sucursalId.HasValue)
            query = query.Where(v => v.SucursalID == sucursalId);
        if (clienteId.HasValue)
            query = query.Where(v => v.ClienteID == clienteId);
        return query;
    }

    public async Task<PagedResult<ClienteFrecuenteDTO>> ClientesFrecuentes(DateOnly desde, DateOnly hasta, int? sucursalId, int pageNumber, int pageSize)
    {
        Pagination.Validate(pageNumber, pageSize);
        var query = Compras(desde, hasta, sucursalId, null)
            .GroupBy(v => new { v.ClienteID, v.Cliente.Nombre })
            .Select(g => new ClienteFrecuenteDTO
            {
                ClienteID = g.Key.ClienteID,
                Nombre = g.Key.Nombre,
                Compras = g.Count(),
                TotalComprado = g.Sum(v => v.Total),
                UltimaCompra = g.Max(v => v.Fecha)
            });
        var count = await query.CountAsync();
        var items = await query.OrderByDescending(v => v.Compras).ThenByDescending(v => v.TotalComprado).ThenBy(v => v.ClienteID)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
        return new()
        {
            Items = items,
            TotalCount = count,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<PagedResult<CompraReporteDTO>> ComprasPorRango(DateOnly desde, DateOnly hasta, int? sucursalId, int? clienteId, int pageNumber, int pageSize)
    {
        Pagination.Validate(pageNumber, pageSize);
        var query = Compras(desde, hasta, sucursalId, clienteId);
        var count = await query.CountAsync();
        var items = await query.OrderByDescending(v => v.Fecha).ThenByDescending(v => v.VentaID)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .Select(v => new CompraReporteDTO
            {
                VentaID = v.VentaID,
                Serie = v.Serie,
                Fecha = v.Fecha,
                ClienteID = v.ClienteID,
                Cliente = v.Cliente.Nombre,
                SucursalID = v.SucursalID,
                Sucursal = db.Sucursales.Where(s => s.SucursalID == v.SucursalID).Select(s => s.Nombre).First(),
                Total = v.Total
            }).ToListAsync();
        return new()
        {
            Items = items,
            TotalCount = count,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }
}