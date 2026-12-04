using Common.DTOs;
using Common.Shared;
using Entities.Productos;
using Data.Repositories.Interfaces.Productos;
using Data.Repositories.Interfaces.Queries;
using Microsoft.EntityFrameworkCore;

namespace Data.Queries;

public sealed class PromocionQueries(IPromocionRepository repository) : IPromocionQueries
{
    private readonly IPromocionRepository _repository = repository;
    public async Task<PagedResult<PromocionPaginadoDTO>> ObtenerTodos(
        string filtro = "todos",
        int pageNumber = 1,
        int pageSize = 10,
        string orderBy = "nombre asc",
        string? busqueda = null
        )
    {
        Pagination.Validate(pageNumber, pageSize);
        var query = _repository.ObtenerTodos();

        query = filtro switch
        {
            "activo" => query.Where(p => p.Activo == true),
            "inactivo" => query.Where(p => p.Activo == false),
            "porcentaje" => query.Where(p => p.TipoDescuento.Equals("PORCENTAJE")),
            "fijo" => query.Where(p => p.TipoDescuento.Equals("FIJO")),
            "vigente" => query.Where(p =>
                                     p.Activo == true &&
                                     DateTime.UtcNow >= p.FechaInicio &&
                                     DateTime.UtcNow <= p.FechaFin),
            _ => query
        };

        if (!string.IsNullOrEmpty(busqueda))
        {
            query = query.Where(p =>
                EF.Functions.Like(p.Nombre, $"%{busqueda}%")
            );
        }

        query = orderBy switch
        {
            "fechaInicio asc" => query.OrderBy(p => p.FechaInicio),
            "fechaInicio desc" => query.OrderByDescending(p => p.FechaInicio),
            "nombre desc" => query.OrderByDescending(p => p.Nombre),
            "tipoDescuento asc" => query.OrderBy(p => p.TipoDescuento),
            "tipoDescuento desc" => query.OrderByDescending(p => p.TipoDescuento),
            "valorDescuento asc" => query.OrderBy(p => p.ValorDescuento),
            "valorDescuento desc" => query.OrderByDescending(p => p.ValorDescuento),
            _ => query.OrderBy(t => t.Nombre)
        };

        query = ((IOrderedQueryable<Promocion>)query).ThenBy(item => item.PromocionID);
        var totalCount = await query.CountAsync();
        var itemsDto = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new PromocionPaginadoDTO
            {
                Activo = p.Activo,
                Nombre = p.Nombre,
                PromocionID = p.PromocionID,
                TipoDescuento = p.TipoDescuento,
                ValorDescuento = p.ValorDescuento,
                FechaInicio = p.FechaInicio,
                FechaFin = p.FechaFin,
            })
            .ToListAsync();

        return new PagedResult<PromocionPaginadoDTO>
        {
            Items = itemsDto,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };


    }
}