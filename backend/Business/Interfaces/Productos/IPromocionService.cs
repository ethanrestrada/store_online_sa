using Common.Shared;
using Entities.Productos;
using Common.DTOs;
using Business.Shared;

namespace Business.Interfaces.Productos
{
    public interface IPromocionService
    {
        Task AgregarAsync(PromocionPostDTO promocionDto);
        Task ActualizarAsync(int id, PromocionDTO promocionDto);
        Task ActivarAsync(int id);
        Task DesactivarAsync(int id);
        Task<Promocion?> ObtenerPorIdAsync(int id);
        Task<PagedResult<PromocionPaginadoDTO>> ObtenerTodos(
            string filtro = "todos",
            int pageNumber = 1,
            int pageSize = 10,
            string orderBy = "nombre asc",
            string? busqueda = null);
    }
}
