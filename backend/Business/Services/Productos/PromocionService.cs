using Data.Repositories.Interfaces.Queries;
using Common.Utils;
using Common.Shared;
using Common.DTOs;
using Business.Interfaces.Productos;
using Data.Repositories.Interfaces.Productos;
using Entities.Productos;

namespace Business.Services.Productos
{
    public class PromocionService : IPromocionService
    {
        private readonly IPromocionQueries _queries;
        private readonly IPromocionRepository _repository;
        private readonly Data.Repositories.Interfaces.ICommerceSession _store;

        public PromocionService(IPromocionRepository repository, IPromocionQueries queries, Data.Repositories.Interfaces.ICommerceSession store)
        {
            _store = store;
            _queries = queries;
            _repository = repository;
        }

        public async Task AgregarAsync(PromocionPostDTO promocionDto)
        {

            await ValidarPromocionAsync(promocionDto);

            if (promocionDto.Productos is null || promocionDto.Productos.Count == 0 ||
                promocionDto.Productos.Any(p => p is null || p.ProductoID <= 0) ||
                promocionDto.Productos.Select(p => p.ProductoID).Distinct().Count() != promocionDto.Productos.Count)
                throw new ArgumentException("La Promoción debe iniciar con al menos un Producto.");

            var promocion = new Promocion
            {
                Nombre = promocionDto.Nombre,
                TipoDescuento = promocionDto.TipoDescuento,
                ValorDescuento = promocionDto.ValorDescuento,
                FechaInicio = promocionDto.FechaInicio,
                FechaFin = promocionDto.FechaFin,
                Activo = true,
                Productos = promocionDto.Productos
                    .Select(p => new PromocionProducto
                    {
                        ProductoID = p.ProductoID,
                        Activo = true,
                    }).ToList()
            };

            await _repository.AgregarAsync(promocion);

        }

        public async Task ActualizarAsync(int id, PromocionDTO promocionDto)
        {
            await _store.ExecuteAsync(async () =>
            {
                if (id <= 0)
                    throw new ArgumentException("El ID de la Promoción debe ser un número entero positivo.");

                await ValidarPromocionAsync(promocionDto, id);


                bool existe = await _repository.ExistePorIdAsync(id);

                if (!existe)
                    throw new KeyNotFoundException($"La Promoción no existe.");

                var promocion = new Promocion
                {
                    PromocionID = id,
                    Nombre = promocionDto.Nombre,
                    TipoDescuento = promocionDto.TipoDescuento,
                    ValorDescuento = promocionDto.ValorDescuento,
                    FechaInicio = promocionDto.FechaInicio,
                    FechaFin = promocionDto.FechaFin,
                };

                await _repository.ActualizarAsync(promocion);

                if (promocionDto.Productos is not null)
                {
                    var ids = promocionDto.Productos.Select(p => p?.ProductoID ?? 0).ToArray();
                    if (ids.Length > 100 || ids.Any(key => key <= 0) || ids.Distinct().Count() != ids.Length)
                        throw new ArgumentException("Indique hasta 100 productos válidos sin repetir.");
                    await _repository.ReemplazarProductosAsync(id, ids);
                }
            });
        }

        public async Task ActivarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Promoción debe ser un número entero positivo.");

            bool existe = await _repository.ExistePorIdAsync(id);

            if (!existe)
                throw new KeyNotFoundException($"La Promoción no existe.");

            await _repository.ActivarAsync(id);

        }

        public async Task DesactivarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Promoción debe ser un número entero positivo.");

            bool existe = await _repository.ExistePorIdAsync(id);

            if (!existe)
                throw new KeyNotFoundException($"La Promoción no existe.");

            await _repository.DesactivarAsync(id);

        }

        public async Task<Promocion?> ObtenerPorIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Promoción debe ser un número entero positivo.");

            var promocion = await _repository.ObtenerPorIdAsync(id);

            if (promocion is null)
                throw new KeyNotFoundException($"La Promoción no existe.");

            return promocion;

        }

        public async Task<PagedResult<PromocionPaginadoDTO>> ObtenerTodos(
            string filtro = "todos",
            int pageNumber = 1,
            int pageSize = 10,
            string orderBy = "nombre asc",
            string? busqueda = null
            )
        {
            return await _queries.ObtenerTodos(filtro, pageNumber, pageSize, orderBy, busqueda);
        }

        private async Task ValidarPromocionAsync(PromocionDTO promocion, int? id = null)
        {
            ArgumentNullException.ThrowIfNull(promocion);
            promocion.TipoDescuento = (promocion.TipoDescuento ?? "").Trim().ToUpperInvariant();
            promocion.FechaInicio = promocion.FechaInicio.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(promocion.FechaInicio, DateTimeKind.Utc) : promocion.FechaInicio.ToUniversalTime();
            promocion.FechaFin = promocion.FechaFin.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(promocion.FechaFin, DateTimeKind.Utc) : promocion.FechaFin.ToUniversalTime();

            if (string.IsNullOrWhiteSpace(promocion.Nombre))
                throw new ArgumentException("El nombre de la Promoción es obligatorio.");

            if (string.IsNullOrWhiteSpace(promocion.TipoDescuento))
                throw new ArgumentException("El tipo de descuento de la Promoción es obligatorio.");

            if (promocion.ValorDescuento <= 0)
                throw new ArgumentException("El valor de descuento de la Promoción debe ser un número decimal positivo.");

            PromotionPricing.Validate(promocion.TipoDescuento, promocion.ValorDescuento, promocion.FechaInicio, promocion.FechaFin);

            bool existeNombre = await _repository.ExisteNombreAsync(promocion.Nombre, id);

            if (existeNombre)
                throw new ArgumentException($"Ya existe una Promoción con el nombre '{promocion.Nombre}.'");
        }
    }
}