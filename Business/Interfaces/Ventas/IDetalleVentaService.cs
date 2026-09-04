using Business.DTOs;
using Business.Shared;

namespace Business.Interfaces.Ventas
{
    public interface IDetalleVentaService
    {
        Task AgregarAsync(List<DetalleVentaPostDTO> detallesDto);
        Task ActualizarAsync(List<DetalleVentaDTO> detallesDto);
        Task ActivarAsync(IEnumerable<int> ids);
        Task DesactivarAsync(IEnumerable<int> ids);
        Task<IEnumerable<DetalleVentaPaginadoDTO>> ObtenerDetallesPaginadosPorVenta(int ventaId);
    }
}
