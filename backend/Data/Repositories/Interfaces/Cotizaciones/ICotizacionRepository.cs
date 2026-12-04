using Entities.Cotizaciones;

namespace Data.Repositories.Interfaces.Cotizaciones
{
    public interface ICotizacionRepository
    {
        Task AgregarAsync(Cotizacion cotizacion);
        Task ActualizarAsync(Cotizacion cotizacion);
        Task CambiarEstado(int id, string estado);
        Task<bool> ExistePorIdAsync(int id);
        Task<Cotizacion?> ObtenerPorIdAsync(int id);
        IQueryable<Cotizacion> ObtenerTodos();
        Task<Common.Shared.PagedResult<Common.DTOs.CotizacionListadoDTO>> ObtenerPaginadasAsync(int? clienteId, int? sucursalId,
            string? estado, int pageNumber, int pageSize, Common.DTOs.DocumentoFiltrosDTO? filtros = null);
    }
}
