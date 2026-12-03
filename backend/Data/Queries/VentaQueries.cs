using Common.DTOs;
using Common.Shared;
using Entities.Ventas;
using Data.Repositories.Interfaces.Ventas;
using Data.Repositories.Interfaces.Queries;
using Microsoft.EntityFrameworkCore;

namespace Data.Queries;

public sealed class VentaQueries(IVentaRepository repository) : IVentaQueries
{
    private readonly IVentaRepository _repository = repository;
    public async Task<PagedResult<VentaPaginadaDTO>> ObtenerTodos(
        int sucursalId = 0,
        string filtro = "todos",
        int pageNumber = 1,
        int pageSize = 10,
        string orderBy = "nombre asc",
        string? busqueda = null
    )
    {
        Pagination.Validate(pageNumber, pageSize);

        var query = _repository.ObtenerTodos()
            .Where(v => v.SucursalID == sucursalId)
            .Include(c => c.Cliente)
            .AsQueryable();

        query = filtro.ToLower() switch
        {
            "pendiente" => query = query.Where(v => v.Estado == "PENDIENTE"),
            "pagado" => query = query.Where(v => v.Estado == "PAGADO"),
            "cancelado" => query = query.Where(v => v.Estado == "CANCELADO"),
            _ => query.OrderBy(u => u.Fecha)
        };

        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            query = query.Where(u => EF.Functions.Like(u.Cliente.Nombre, $"%{busqueda}%") || EF.Functions.Like(u.Serie, $"%{busqueda}%"));
        }

        query = orderBy.ToLower() switch
        {
            "fecha desc" => query.OrderByDescending(v => v.Fecha),
            "nombrecliente asc" => query.OrderBy(v => v.Cliente.Nombre),
            "nombrecliente desc" => query.OrderByDescending(v => v.Cliente.Nombre),
            "total asc" => query.OrderBy(v => v.Total),
            "total desc" => query.OrderByDescending(v => v.Total),
            "estado asc" => query.OrderBy(v => v.Estado),
            "estado desc" => query.OrderByDescending(v => v.Estado),
            _ => query.OrderBy(v => v.Fecha)
        };

        query = ((IOrderedQueryable<Venta>)query).ThenBy(item => item.VentaID);
        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var itemsDto = items.Select(v => new VentaPaginadaDTO
        {
            VentaID = v.VentaID,
            Serie = v.Serie,
            Fecha = v.Fecha,
            Estado = v.Estado,
            NombreCliente = v.Cliente.Nombre,
            Total = v.Total,
        });

        return new PagedResult<VentaPaginadaDTO>
        {
            Items = itemsDto,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };


    }
}
