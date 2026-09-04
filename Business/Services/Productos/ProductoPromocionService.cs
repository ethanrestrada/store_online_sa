using Business.DTOs;
using Business.Interfaces.Productos;
using Data.Repositories.Interfaces.Productos;
using Entities.Productos;
using Microsoft.EntityFrameworkCore;

namespace Business.Services.Productos
{
    public class ProductoPromocionService : IProductoPromocionService
    {
        private readonly IProductoPromocionRepository _repository;

        public ProductoPromocionService(IProductoPromocionRepository repository)
        {
            _repository = repository;
        }

        public async Task AgregarAsync(List<ProductoPromocionPostDTO> productoPromocionesDTO)
        {
            try
            {
                ArgumentNullException.ThrowIfNull(productoPromocionesDTO);

                if (productoPromocionesDTO is null || productoPromocionesDTO.Count == 0)
                    throw new ArgumentException("No hay Productos para agregar.");

                var productosParaAgregar = new List<PromocionProducto>();
                var idsParaActivar = new List<int>();

                foreach (var dto in productoPromocionesDTO)
                {
                    if (dto.ProductoID <= 0)
                        throw new ArgumentException("El ID del Producto debe ser un número entero positivo.");
                    if (dto.PromocionID <= 0)
                        throw new ArgumentException("El ID de la Promoción debe ser un número entero positivo.");

                    var productoExistente = await _repository.ObtenerPorPromocionYProductoAsync(dto.PromocionID, dto.ProductoID);

                    if (productoExistente is not null)
                    {
                        idsParaActivar.Add(productoExistente.PromocionProductoID);
                    }
                    else
                    {
                        productosParaAgregar.Add(new PromocionProducto
                        {
                            PromocionID = dto.PromocionID,
                            ProductoID = dto.ProductoID,
                            Activo = true
                        });
                    }
                }

                if (idsParaActivar.Count > 0)
                    await _repository.ActivarAsync(idsParaActivar);

                if (productosParaAgregar.Count > 0)
                    await _repository.AgregarAsync(productosParaAgregar);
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
                throw new InvalidOperationException($"Error inesperado al agregar los Productos. {ex}");
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Ocurrió un error interno al agregar los Productos.{ex}");
            }
        }

        public async Task ActivarAsync(IEnumerable<int> ids)
        {
            if (ids is null || !ids.Any())
                throw new ArgumentException("Debe proporcionar al menos un ID válido de Producto en la Promoción.");

            if (ids.Any(id => id <= 0))
                throw new ArgumentException("Todos los IDs de los Productos en la Promoción deben ser enteros positivos mayores a cero.");

            try
            {
                var existentes = await _repository.ExistenPorIdsAsync(ids);

                var idsNoEncontrados = ids.Except(existentes).ToList();
                if (idsNoEncontrados.Any())
                    throw new KeyNotFoundException($"Algunos Productos de la Promoción no existen: {string.Join(", ", idsNoEncontrados)}");

                await _repository.ActivarAsync(ids);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Error al activar los Productos de la Promoción.", ex);
            }
        }

        public async Task DesactivarAsync(IEnumerable<int> ids)
        {
            if (ids is null || !ids.Any())
                throw new ArgumentException("Debe proporcionar al menos un ID válido de Producto en la Promoción.");

            if (ids.Any(id => id <= 0))
                throw new ArgumentException("Todos los IDs de los Productos en la Promoción deben ser enteros positivos mayores a cero.");

            try
            {
                var existentes = await _repository.ExistenPorIdsAsync(ids);

                var idsNoEncontrados = ids.Except(existentes).ToList();
                if (idsNoEncontrados.Any())
                    throw new KeyNotFoundException($"Algunos Productos de la Promoción no existen: {string.Join(", ", idsNoEncontrados)}");

                await _repository.DesactivarAsync(ids);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Error al desactivar los Productos de la Promoción.", ex);
            }
        }

        public async Task<IEnumerable<ProductoPromocionDTO>> ObtenerProductosPorPromocion(int promocionId)
        {
            var productos = await _repository.ObtenerPorPromocion(promocionId);

            var productosDto = productos.Select(p => new ProductoPromocionDTO
            {
                PromocionProductoID = p.PromocionProductoID,
                ProductoID = p.ProductoID,
                Nombre = p.Producto.Nombre
            });

            return productosDto;
        }
    }
}
