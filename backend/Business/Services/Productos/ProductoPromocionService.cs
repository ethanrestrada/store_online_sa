using Common.DTOs;
using Business.Interfaces.Productos;
using Data.Repositories.Interfaces.Productos;
using Entities.Productos;

namespace Business.Services.Productos
{
    public class ProductoPromocionService : IProductoPromocionService
    {
        private readonly IProductoPromocionRepository _repository;
        private readonly Data.Repositories.Interfaces.ICommerceSession _store;

        public ProductoPromocionService(IProductoPromocionRepository repository, Data.Repositories.Interfaces.ICommerceSession store)
        {
            _store = store;
            _repository = repository;
        }

        public async Task AgregarAsync(List<ProductoPromocionPostDTO> productoPromocionesDTO)
        {
            await _store.ExecuteAsync(async () =>
            {
                if (productoPromocionesDTO is null || productoPromocionesDTO.Any(p => p is null) ||
                    productoPromocionesDTO.GroupBy(p => (p.ProductoID, p.PromocionID)).Any(g => g.Count() > 1))
                    throw new ArgumentException("Las asociaciones no pueden ser nulas ni estar repetidas.");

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
            });
        }

        public async Task ActivarAsync(IEnumerable<int> ids)
        {
            ids = ids?.Distinct().ToArray() ?? [];

            if (ids is null || !ids.Any())
                throw new ArgumentException("Debe proporcionar al menos un ID válido de Producto en la Promoción.");

            if (ids.Any(id => id <= 0))
                throw new ArgumentException("Todos los IDs de los Productos en la Promoción deben ser enteros positivos mayores a cero.");

            var existentes = await _repository.ExistenPorIdsAsync(ids);

            var idsNoEncontrados = ids.Except(existentes).ToList();

            if (idsNoEncontrados.Any())
                throw new KeyNotFoundException($"Algunos Productos de la Promoción no existen: {string.Join(", ", idsNoEncontrados)}");

            await _repository.ActivarAsync(ids);

        }

        public async Task DesactivarAsync(IEnumerable<int> ids)
        {
            ids = ids?.Distinct().ToArray() ?? [];
            if (ids is null || !ids.Any())
                throw new ArgumentException("Debe proporcionar al menos un ID válido de Producto en la Promoción.");

            if (ids.Any(id => id <= 0))
                throw new ArgumentException("Todos los IDs de los Productos en la Promoción deben ser enteros positivos mayores a cero.");

            var existentes = await _repository.ExistenPorIdsAsync(ids);

            var idsNoEncontrados = ids.Except(existentes).ToList();

            if (idsNoEncontrados.Any())
                throw new KeyNotFoundException($"Algunos Productos de la Promoción no existen: {string.Join(", ", idsNoEncontrados)}");

            await _repository.DesactivarAsync(ids);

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

            return productosDto.ToArray();
        }
    }
}
