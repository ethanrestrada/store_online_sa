using Business.Services.Ventas;
using Common.DTOs;
using Business.Interfaces.Sucursales;
using Data.Repositories.Interfaces.Sucursales;

namespace Business.Services.Sucursales
{
    public class DetalleTrasladoService : IDetalleTrasladoService
    {
        private readonly IDetalleTrasladoRepository _repository;
        private readonly CommerceOperations _operations;

        public DetalleTrasladoService(IDetalleTrasladoRepository repository, CommerceOperations operations)
        {
            _operations = operations;
            _repository = repository;
        }

        public async Task<IEnumerable<TrasladoDetalleGetDTO>> ObtenerDetallesPorTraslado(int trasladoId)
        {
            await _operations.ReadTransferAsync(trasladoId);
            var items = await _repository.ObtenerPorTraslado(trasladoId);

            return items.Select(dt => new TrasladoDetalleGetDTO
            {
                TrasladoID = dt.TrasladoID,
                ProductoID = dt.ProductoID,
                NombreProducto = dt.Producto?.Nombre ?? string.Empty,
                Cantidad = dt.Cantidad
            });

        }
    }
}
