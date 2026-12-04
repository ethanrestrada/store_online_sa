using Common.DTOs;
using Common.Shared;
using Entities.Sucursales;
using Data.Repositories.Interfaces.Sucursales;
using Data.Repositories.Interfaces.Queries;
using Microsoft.EntityFrameworkCore;

namespace Data.Queries;

public sealed class TrasladoQueries(ITrasladoRepository repository) : ITrasladoQueries
{
    private readonly ITrasladoRepository _repository = repository;
    public async Task<PagedResult<TrasladoListado>> ObtenerTodos(
        int sucursalIDSolicitante,
        string filtro = "todos",
        int pageNumber = 1,
        int pageSize = 10,
        string orderBy = "fechaSolicitud asc",
        string? busqueda = null)
    {
        Pagination.Validate(pageNumber, pageSize);
        var query = _repository.ObtenerTodos()
            .Include(t => t.SucursalOrigen)
            .Include(t => t.SucursalDestino)
            .AsQueryable();

        if (filtro == "solicitados")
        {
            query = query.Where(t => t.SucursalOrigenID == sucursalIDSolicitante);
        }
        else if (filtro == "recibidos")
        {
            query = query.Where(t => t.SucursalDestinoID == sucursalIDSolicitante);
        }
        else
        {
            query = query.Where(t =>
                t.SucursalOrigenID == sucursalIDSolicitante ||
                t.SucursalDestinoID == sucursalIDSolicitante);
        }

        query = filtro switch
        {
            "pendiente" => query.Where(t => t.Estado == "SOLICITADO"),
            "enviado" => query.Where(t => t.Estado == "ENVIADO"),
            "recibido" => query.Where(t => t.Estado == "RECIBIDO"),
            "anulado" => query.Where(t => t.Estado == "ANULADO"),
            "reciente" => query.Where(t => t.FechaSolicitud >= DateTime.UtcNow.AddDays(-30)),
            _ => query
        };

        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            string pattern = $"%{busqueda}%";
            query = query.Where(t =>
                EF.Functions.Like(t.Serie, pattern) ||
                EF.Functions.Like(t.SucursalOrigen.Nombre, pattern) ||
                EF.Functions.Like(t.SucursalDestino.Nombre, pattern)
            );
        }

        query = orderBy.ToLower() switch
        {
            "solicitud desc" => query.OrderByDescending(t => t.FechaSolicitud),
            "solicitud asc" => query.OrderBy(t => t.FechaSolicitud),
            "nombre asc" => query.OrderBy(t => t.SucursalOrigen.Nombre),
            "nombre desc" => query.OrderByDescending(t => t.SucursalOrigen.Nombre),
            _ => query.OrderByDescending(t => t.FechaSolicitud)
        };

        query = ((IOrderedQueryable<Traslado>)query).ThenBy(item => item.TrasladoID);
        var totalCount = await query.CountAsync();

        var itemsDto = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new TrasladoListado
            {
                TrasladoID = t.TrasladoID,
                FechaSolicitud = t.FechaSolicitud,
                NombreSucursalOrigen = t.SucursalOrigen.Nombre,
                NombreSucursalDestino = t.SucursalDestino.Nombre,
                Estado = t.Estado,
                Serie = t.Serie,
            })
            .ToListAsync();

        return new PagedResult<TrasladoListado>
        {
            Items = itemsDto,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };


    }
}
