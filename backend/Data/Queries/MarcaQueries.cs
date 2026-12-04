using Common.DTOs;
using Common.Shared;
using Entities.Productos;
using Data.Repositories.Interfaces.Productos;
using Data.Repositories.Interfaces.Queries;
using Microsoft.EntityFrameworkCore;

namespace Data.Queries;

public sealed class MarcaQueries(IMarcaRepository repository) : IMarcaQueries
{
    private readonly IMarcaRepository _repository = repository;
    public IEnumerable<MarcaDTO> ObtenerTodosAsync()
    {
        return _repository.ObtenerTodos()
            .Where(m => m.Activo == true)
            .Select(m => new MarcaDTO
            {
                MarcaID = m.MarcaID,
                Nombre = m.Nombre,
            }).ToArray();


    }

    public IEnumerable<MarcaConImagenDTO> ObtenerTodosConImagenAsync()
    {
        return _repository.ObtenerTodos()
            .Where(m => m.Activo == true)
            .Select(m => new MarcaConImagenDTO
            {
                ImagenUrl = m.ImagenUrl,
                Nombre = m.Nombre,
            }).ToArray();


    }

    public async Task<PagedResult<MarcaPaginadaDTO>> ObtenerTodosPaginados(
        int pageNumber = 1,
        int pageSize = 10,
        string orderBy = "nombre asc",
        string filtro = "todos",
        string? busqueda = null)
    {
        Pagination.Validate(pageNumber, pageSize);
        var query = _repository.ObtenerTodos();
        if (!string.IsNullOrWhiteSpace(busqueda))
            query = query.Where(m =>
            EF.Functions.Like(m.Nombre.ToLower(), $"%{busqueda.ToLower()}%"));

        query = filtro switch
        {
            "activo" => query.Where(p => p.Activo == true),
            "inactivo" => query.Where(p => p.Activo == false),
            _ => query
        };

        query = orderBy switch
        {
            "nombre desc" => query.OrderByDescending(p => p.Nombre),
            _ => query.OrderBy(p => p.Nombre)
        };

        query = ((IOrderedQueryable<Marca>)query).ThenBy(item => item.MarcaID);
        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var itemsDto = items.Select(m => new MarcaPaginadaDTO
        {
            Activo = m.Activo,
            MarcaID = m.MarcaID,
            Nombre = m.Nombre,
            ImagenUrl = m.ImagenUrl,
        });

        return new PagedResult<MarcaPaginadaDTO>
        {
            Items = itemsDto,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

    }
}
