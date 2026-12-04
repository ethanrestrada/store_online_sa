using Common.Shared;
using Microsoft.EntityFrameworkCore;

namespace Data.Queries;

public sealed record CategoriaMantenimientoDTO(int CategoriaID, string Nombre, bool Activo);
public sealed class CategoriaMantenimientoQueries(AppDbContext db)
{
    public async Task<PagedResult<CategoriaMantenimientoDTO>> Listar(string filtro, int pageNumber, int pageSize, string? busqueda)
    {
        Pagination.Validate(pageNumber, pageSize);
        var query = db.Categorias.AsNoTracking();
        if (filtro == "activo")
            query = query.Where(c => c.Activo);
        if (filtro == "inactivo")
            query = query.Where(c => !c.Activo);
        if (!string.IsNullOrWhiteSpace(busqueda))
            query = query.Where(c => c.Nombre.ToLower().Contains(busqueda.ToLower()));
        return new PagedResult<CategoriaMantenimientoDTO>
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = await query.CountAsync(),
            Items = await query.OrderBy(c => c.Nombre).ThenBy(c => c.CategoriaProductoID)
                .Skip((pageNumber - 1) * pageSize).Take(pageSize).Select(c => new CategoriaMantenimientoDTO(c.CategoriaProductoID, c.Nombre, c.Activo)).ToArrayAsync()
        };
    }
    public async Task<CategoriaMantenimientoDTO> Obtener(int id) => await db.Categorias.AsNoTracking().Where(c => c.CategoriaProductoID == id)
        .Select(c => new CategoriaMantenimientoDTO(c.CategoriaProductoID, c.Nombre, c.Activo)).SingleOrDefaultAsync()
        ?? throw new KeyNotFoundException("La categoría no existe.");
}