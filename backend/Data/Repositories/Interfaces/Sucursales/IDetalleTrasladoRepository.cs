using Entities.Sucursales;

namespace Data.Repositories.Interfaces.Sucursales
{
    public interface IDetalleTrasladoRepository
    {
        Task<IEnumerable<DetalleTraslado>> ObtenerPorTraslado(int trasladoId);
    }
}
