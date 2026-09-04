using Microsoft.EntityFrameworkCore;
using Business.DTOs;
using Business.Interfaces.Ventas;
using Business.Shared;
using Data.Repositories.Interfaces.Ventas;
using Entities.Ventas;

namespace Business.Services.Ventas
{
    public class DetalleVentaService : IDetalleVentaService
    {
        private readonly IDetalleVentaRepository _repository;

        public DetalleVentaService(IDetalleVentaRepository repository)
        {
            _repository = repository;
        }

        public async Task AgregarAsync(List<DetalleVentaPostDTO> detallesDto)
        {
            try
            {
                ArgumentNullException.ThrowIfNull(detallesDto);

                if (detallesDto is null || detallesDto.Count == 0)
                    throw new ArgumentException("No hay Detalles para agregar.");

                var detallesParaAgregar = new List<DetalleVenta>();
                var detallesParaActualizar = new List<DetalleVenta>();

                foreach (var dto in detallesDto)
                {
                    ValidarDetalle(dto);

                    if (dto.ProductoID <= 0)
                        throw new ArgumentException("El ID del Producto debe ser un número entero positivo.");

                    var detalleExistente = await _repository.ObtenerPorProductoYVentaAsync(dto.VentaID, dto.ProductoID);

                    if (detalleExistente is not null)
                    {
                        detalleExistente.Activo = true;
                        detalleExistente.Cantidad = dto.Cantidad;
                        detalleExistente.PrecioUnitario = dto.PrecioUnitario;
                        detalleExistente.Subtotal = dto.Subtotal;
                        detalleExistente.PromocionID = dto.PromocionID ?? null;
                        detalleExistente.PrecioOriginal = dto.PrecioOriginal;
                        detallesParaActualizar.Add(detalleExistente);
                    }
                    else
                    {
                        detallesParaAgregar.Add(new DetalleVenta
                        {
                            Cantidad = dto.Cantidad,
                            PrecioUnitario = dto.PrecioUnitario,
                            VentaID = dto.VentaID,
                            ProductoID = dto.ProductoID,
                            PromocionID = dto.PromocionID ?? null,
                            Subtotal = dto.Subtotal,
                            PrecioOriginal = dto.PrecioOriginal,
                            Activo = true
                        });
                    }
                }

                if (detallesParaActualizar.Count > 0)
                    await _repository.ActualizarAsync(detallesParaActualizar);

                if (detallesParaAgregar.Count > 0)
                    await _repository.AgregarAsync(detallesParaAgregar);
            }
            catch (ArgumentException ex)
            {
                throw new ArgumentException(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Error inesperado al agregar los Detalles de la Venta. {ex.Message}");
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Ocurrió un error interno al agregar los Detalles de la Venta. {ex.Message}");
            }
        }


        public async Task ActualizarAsync(List<DetalleVentaDTO> detallesDto)
        {
            try
            {
                if (detallesDto == null || detallesDto.Count == 0)
                    throw new ArgumentException("No hay detalles para actualizar.");

                foreach (var dto in detallesDto)
                {
                    ValidarDetalle(dto);
                }

                var inventarios = detallesDto.Select(dto => new DetalleVenta
                {
                    Cantidad = dto.Cantidad,
                    PrecioUnitario = dto.PrecioUnitario,
                    VentaID = dto.VentaID,
                    PromocionID = dto.PromocionID ?? null,
                    Subtotal = dto.Subtotal,
                });

                await _repository.ActualizarAsync(inventarios);
            }
            catch (KeyNotFoundException ex)
            {
                throw new KeyNotFoundException(ex.Message);
            }
            catch (ArgumentException ex)
            {
                throw new ArgumentException(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Error inesperado al actualizar los Inventarios.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Ocurrió un error interno al agregar el Producto.", ex);
            }
        }

        public async Task ActivarAsync(IEnumerable<int> ids)
        {
            if (ids is null || !ids.Any())
                throw new ArgumentException("Debe proporcionar al menos un ID válido de Detalle de Venta.");

            if (ids.Any(id => id <= 0))
                throw new ArgumentException("Todos los IDs de los Detalles de Venta deben ser enteros positivos mayores a cero.");

            try
            {
                var existentes = await _repository.ExistenPorIdsAsync(ids);

                var idsNoEncontrados = ids.Except(existentes).ToList();
                if (idsNoEncontrados.Any())
                    throw new KeyNotFoundException($"Algunos Detalles de la Venta no existen: {string.Join(", ", idsNoEncontrados)}");

                await _repository.ActivarAsync(ids);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Error al activar los Detalles de la Venta.", ex);
            }
        }

        public async Task DesactivarAsync(IEnumerable<int> ids)
        {
            if (ids is null || !ids.Any())
                throw new ArgumentException("Debe proporcionar al menos un ID válido de Detalle de Venta.");

            if (ids.Any(id => id <= 0))
                throw new ArgumentException("Todos los IDs de los Detalles de Venta deben ser enteros positivos mayores a cero.");

            try
            {
                var existentes = await _repository.ExistenPorIdsAsync(ids);

                var idsNoEncontrados = ids.Except(existentes).ToList();
                if (idsNoEncontrados.Any())
                    throw new KeyNotFoundException($"Algunos Detalles de la Venta no existen: {string.Join(", ", idsNoEncontrados)}");

                await _repository.DesactivarAsync(ids);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Error al desactivar los Detalles de la Venta.", ex);
            }
        }


        public async Task<IEnumerable<DetalleVentaPaginadoDTO>> ObtenerDetallesPaginadosPorVenta(
            int ventaId)
        {
            try
            {
                var items = await _repository.ObtenerPorVenta(ventaId);

                var itemsDto = items.Select(d =>
                {
                    decimal precioFinal = d.PrecioUnitario;
                    string valorDescuentoStr = string.Empty;

                    if (d.Promocion != null && d.Promocion.Activo)
                    {
                        if (d.Promocion.TipoDescuento == "PORCENTAJE")
                        {
                            precioFinal -= d.PrecioUnitario * (d.Promocion.ValorDescuento / 100m);
                            valorDescuentoStr = $"{d.Promocion.ValorDescuento}%";
                        }
                        else if (d.Promocion.TipoDescuento == "FIJO")
                        {
                            precioFinal -= d.Promocion.ValorDescuento;
                            valorDescuentoStr = d.Promocion.ValorDescuento.ToString("0.##");
                        }
                    }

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
                        Promocion = d.Promocion != null ? new VentaPromocionDTO
                        {
                            PromocionID = d.Promocion.PromocionID,
                            PrecioFinal = precioFinal,
                            TipoDescuento = d.Promocion.TipoDescuento,
                            ValorDescuento = d.Promocion.ValorDescuento
                        } : null
                    };
                });

                return itemsDto;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error al obtener los detalles de la venta.", ex);
            }
        }


        private void ValidarDetalle(DetalleVentaDTO detalle)
        {
            if (detalle.Cantidad <= 0)
                throw new ArgumentException("La cantidad de unidades debe ser un número entero positivo.");

            if (detalle.PrecioUnitario <= 0)
                throw new ArgumentException("El precio unitario debe ser un número entero positivo.");

            if (detalle.VentaID < 0)
                throw new ArgumentException("El ID de la Venta debe ser un número entero positivo,");
        }
    }
}
