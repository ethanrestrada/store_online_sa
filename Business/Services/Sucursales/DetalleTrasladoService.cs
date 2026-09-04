using Business.DTOs;
using Business.Interfaces.Sucursales;
using Data.Repositories.Interfaces.Sucursales;

namespace Business.Services.Sucursales
{
    public class DetalleTrasladoService : IDetalleTrasladoService
    {
        private readonly IDetalleTrasladoRepository _repository;

        public DetalleTrasladoService(IDetalleTrasladoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<TrasladoDetalleGetDTO>> ObtenerDetallesPorTraslado(int trasladoId)
        {
            try
            {
                var items = await _repository.ObtenerPorTraslado(trasladoId);

                return items.Select(dt => new TrasladoDetalleGetDTO
                {
                    TrasladoID = dt.TrasladoID,
                    NombreProducto = dt.Producto?.Nombre ?? string.Empty,
                    Cantidad = dt.Cantidad
                });

            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error al obtener los detalles de la venta. {ex}");
            }
        }
    }
}
