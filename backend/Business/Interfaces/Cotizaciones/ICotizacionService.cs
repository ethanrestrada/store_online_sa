using Common.DTOs;
using Common.Shared;

namespace Business.Interfaces.Cotizaciones;

public interface ICotizacionService
{
    Task<CotizacionGetDTO> AgregarAsync(CotizacionPostDTO request);
    Task<CotizacionGetDTO> AgregarDesdeCarritoAsync(int sucursalId);
    Task<CotizacionGetDTO> ObtenerPorIdAsync(int id);
    Task<PagedResult<CotizacionListadoDTO>> ObtenerTodasAsync(int? clienteId, int? sucursalId,
        string? estado, int pageNumber, int pageSize, DocumentoFiltrosDTO? filtros = null);
    Task<CotizacionGetDTO> ActualizarAsync(int id, CotizacionPutDTO request);
    Task<CotizacionGetDTO> CambiarEstadoAsync(int id, string estado);
}
