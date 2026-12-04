using Common.DTOs;
using Common.Shared;
using Entities.Ventas;
using Data.Repositories.Interfaces.Ventas;
using Data.Repositories.Interfaces.Queries;
using Microsoft.EntityFrameworkCore;

namespace Data.Queries;

public sealed class ClienteQueries(IClienteRepository repository) : IClienteQueries
{
    private readonly IClienteRepository _repository = repository;
    public IEnumerable<ClienteListadoDTO> BuscarClientes(string? busqueda = null)
    {
        var query = _repository.ObtenerTodos();

        if (!string.IsNullOrEmpty(busqueda))
        {
            var lowerBusqueda = busqueda.ToLower();
            query = query.Where(c =>
                EF.Functions.Like(c.Nombre.ToLower(), $"%{lowerBusqueda}%")
            );
        }

        return query
            .OrderBy(c => c.ClienteID)
            .Select(c => new ClienteListadoDTO
            {
                ClienteID = c.ClienteID,
                Activo = c.Activo,
                Nombre = c.Nombre
            })
            .ToList();

    }

    public async Task<PagedResult<ClienteListadoDTO>> ObtenerTodos(
        string filtro = "todos",
        int pageNumber = 1,
        int pageSize = 10,
        string orderBy = "nombre asc",
        string? busqueda = "")
    {
        Pagination.Validate(pageNumber, pageSize);
        var query = _repository.ObtenerTodos();

        if (!string.IsNullOrEmpty(busqueda))
            query = query.Where(p => EF.Functions.Like(p.Nombre, $"%{busqueda}%"));

        query = filtro switch
        {
            "activo" => query.Where(p => p.Activo == true),
            "inactivo" => query.Where(p => p.Activo == false),
            _ => query
        };

        query = orderBy switch
        {
            "nombre desc" => query.OrderByDescending(p => p.Nombre),
            "recientes asc" => query.OrderBy(p => p.FechaRegistro),
            "recientes desc" => query.OrderByDescending(p => p.FechaRegistro),
            _ => query.OrderBy(p => p.Nombre)
        };

        query = ((IOrderedQueryable<Cliente>)query).ThenBy(item => item.ClienteID);
        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var itemsDto = items.Select(p => new ClienteListadoDTO
        {
            Activo = p.Activo,
            ClienteID = p.ClienteID,
            Nombre = p.Nombre,
        });

        return new PagedResult<ClienteListadoDTO>
        {
            Items = itemsDto,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };


    }
}
