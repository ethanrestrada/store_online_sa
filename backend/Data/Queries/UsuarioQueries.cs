using Common.DTOs;
using Common.Shared;
using Entities.Usuarios;
using Data.Repositories.Interfaces.Usuarios;
using Data.Repositories.Interfaces.Queries;
using Microsoft.EntityFrameworkCore;

namespace Data.Queries;

public sealed class UsuarioQueries(IUsuarioRepository repository) : IUsuarioQueries
{
    private readonly IUsuarioRepository _repository = repository;
    public async Task<PagedResult<UsuarioPaginadoDTO>> ObtenerUsuariosPaginadosAsync(
        int sucursalId = 0,
        string filtro = "todos",
        int pageNumber = 1,
        int pageSize = 10,
        string orderBy = "nombre asc",
        string? busqueda = null)
    {
        Pagination.Validate(pageNumber, pageSize);
        var query = _repository.ObtenerTodos().Where(u => u.SucursalID == sucursalId);

        query = filtro.ToLower() switch
        {
            "activo" => query = query.Where(u => u.Activo == true),
            "inactivo" => query = query.Where(u => u.Activo == false),
            "administrador" => query = query.Where(u => u.Rol.Nombre.ToLower() == "administrador"),
            "gerente" => query = query.Where(u => u.Rol.Nombre.ToLower() == "gerente"),
            "recientes" => query.OrderByDescending(u => u.CreadoEl),
            _ => query.OrderBy(u => u.Nombre)
        };

        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            query = query.Where(u => EF.Functions.Like(u.Nombre, $"%{busqueda}%"));
        }

        query = (filtro == "recientes" && orderBy == "nombre asc" ? "creacion desc" : orderBy.ToLower()) switch
        {
            "nombre desc" => query.OrderByDescending(u => u.Nombre),
            "rol asc" => query.OrderBy(u => u.Rol.Nombre),
            "rol desc" => query.OrderByDescending(u => u.Rol.Nombre),
            "creacion asc" => query.OrderBy(u => u.CreadoEl),
            "creacion desc" => query.OrderByDescending(u => u.CreadoEl),
            _ => query.OrderBy(u => u.Nombre)
        };

        query = ((IOrderedQueryable<Usuario>)query).ThenBy(item => item.UsuarioID);
        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var itemsDto = items.Select(u => new UsuarioPaginadoDTO
        {
            Activo = u.Activo,
            UsuarioID = u.UsuarioID,
            Nombre = u.Nombre,
            NombreRol = u.Rol.Nombre,
            ImagenUrl = u.ImagenUrl
        });

        return new PagedResult<UsuarioPaginadoDTO>
        {
            Items = itemsDto,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }
}
