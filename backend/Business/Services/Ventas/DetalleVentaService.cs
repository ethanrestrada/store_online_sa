using Common.DTOs;
using Business.Interfaces.Ventas;
using Data.Repositories.Interfaces.Ventas;

namespace Business.Services.Ventas
{
    public class DetalleVentaService : IDetalleVentaService
    {
        private readonly IDetalleVentaRepository _repository;
        private readonly CommerceOperations _operations;

        public DetalleVentaService(IDetalleVentaRepository repository, CommerceOperations operations)
        {
            _operations = operations;
            _repository = repository;
        }

        public async Task AgregarAsync(List<DetalleVentaPostDTO> detallesDto)
        {
            await _operations.AddLinesAsync(detallesDto);
        }


        public async Task ActualizarAsync(List<DetalleVentaDTO> detallesDto)
        {
            await _operations.EditLinesAsync(detallesDto);
        }

        public async Task ActivarAsync(IEnumerable<int> ids)
        {
            await _operations.SetLinesActiveAsync(ids, true);
        }

        public async Task DesactivarAsync(IEnumerable<int> ids)
        {
            await _operations.SetLinesActiveAsync(ids, false);
        }


        public async Task<IEnumerable<DetalleVentaPaginadoDTO>> ObtenerDetallesPaginadosPorVenta(
            int ventaId)
        {
            await _operations.ReadSaleAsync(ventaId);
            var items = await _repository.ObtenerPorVenta(ventaId);

            var itemsDto = items.Select(d =>
            {
                decimal precioFinal = d.PrecioUnitario;

                return new DetalleVentaPaginadoDTO
                {
                    DetalleVentaID = d.DetalleVentaID,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario,
                    PrecioOriginal = d.PrecioOriginal,
                    Subtotal = d.Subtotal,
                    Producto = new VentaProductoDTO
                    {
                        ProductoID = d.Producto.ProductoID,
                        Nombre = d.Producto.Nombre ?? string.Empty,
                    },
                    Promocion = d.PromocionID.HasValue ? new VentaPromocionDTO
                    {
                        PromocionID = d.PromocionID.Value,
                        PrecioFinal = precioFinal,
                        TipoDescuento = "FIJO",
                        ValorDescuento = Math.Max(0m, d.PrecioOriginal - d.PrecioUnitario)
                    } : null
                };
            });

            return itemsDto.ToArray();

        }
    }
}
