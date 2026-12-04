using Common.DTOs;
using Common.Shared;
using Entities.Sucursales;
using Data.Repositories.Interfaces.Sucursales;
using Data.Repositories.Interfaces.Queries;
using Microsoft.EntityFrameworkCore;

namespace Data.Queries;

public sealed class SucursalQueries(ISucursalRepository repository) : ISucursalQueries
{
    private readonly ISucursalRepository _repository = repository;
    public async Task<PagedResult<SucursalListadoDTO>> ObtenerSucursalesAsync(
        string filtro = "todos",
        int pageNumber = 1,
        int pageSize = 10,
        string? busqueda = null,
        string orderBy = "nombre asc")
    {
        Pagination.Validate(pageNumber, pageSize);
        var query = _repository.ObtenerTodos();

        query = filtro switch
        {
            "activo" => query.Where(p => p.Activo == true),
            "inactivo" => query.Where(p => p.Activo == false),
            _ => query
        };

        if (!string.IsNullOrWhiteSpace(busqueda))
            query = query.Where(p =>
            EF.Functions.Like(p.Nombre.ToLower(), $"%{busqueda.ToLower()}%"));

        query = orderBy.ToLower() switch
        {
            "nombre desc" => query.OrderByDescending(u => u.Nombre),
            _ => query.OrderBy(u => u.Nombre)
        };

        query = ((IOrderedQueryable<Sucursal>)query).ThenBy(item => item.SucursalID);

        var totalCount = await query.CountAsync();

        var sucursales = await query
            .Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .Select(s => new SucursalListadoDTO
            {
                Activo = s.Activo,
                SucursalID = s.SucursalID,
                Nombre = s.Nombre,
                ImagenUrl = s.ImagenUrl,
            })
            .ToListAsync();

        return new PagedResult<SucursalListadoDTO>
        {
            Items = sucursales,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };


    }

    public async Task<List<SucursalBusquedaDTO>> BuscarSucursal(string? busqueda = null)
    {
        var query = _repository.ObtenerTodos();

        if (!string.IsNullOrWhiteSpace(busqueda))
            query = query.Where(p =>
            EF.Functions.Like(p.Nombre.ToLower(), $"%{busqueda.ToLower()}%"));

        query = query.OrderBy(s => s.Nombre);

        return await query.Select(s => new SucursalBusquedaDTO
        {
            SucursalID = s.SucursalID,
            Nombre = s.Nombre,
        }).ToListAsync();

    }
}