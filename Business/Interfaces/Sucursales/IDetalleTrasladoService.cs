using Business.DTOs;

namespace Business.Interfaces.Sucursales
{
    public interface IDetalleTrasladoService
    {
        Task<IEnumerable<TrasladoDetalleGetDTO>> ObtenerDetallesPorTraslado(
            int trasladoId);
    }
}
