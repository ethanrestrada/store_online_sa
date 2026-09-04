using Microsoft.EntityFrameworkCore;
using Business.DTOs;
using Business.Interfaces.Productos;
using Business.Shared;
using Data.Repositories.Interfaces.Productos;
using Entities.Productos;

namespace Business.Services.Productos
{
    public class PromocionService : IPromocionService
    {
        private readonly IPromocionRepository _repository;

        public PromocionService(IPromocionRepository repository)
        {
            _repository = repository;
        }

        public async Task AgregarAsync(PromocionPostDTO promocionDto)
        { 

            try
            {
                await ValidarPromocionAsync(promocionDto);

                if (promocionDto.Productos.Count == 0)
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
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("promocion_tipo_descuento_check") == true)
            {
                throw new InvalidOperationException("Tipo de promoción incorrecto.");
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
                throw new InvalidOperationException($"Error inesperado al agregar la Promoción. {ex}");
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Ocurrió un error interno al agregar la Promoción. {ex}");
            }
        }

        public async Task ActualizarAsync(int id,PromocionDTO promocionDto)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Promoción debe ser un número entero positivo.");
            try
            {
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
            }
            catch (ArgumentException ex)
            {
                throw new ArgumentException(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Error inesperado al actualizar la Promoción.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Ocurrió un error interno al actualizar la Promoción.", ex);
            }
        }

        public async Task ActivarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Promoción debe ser un número entero positivo.");

            try
            {
                bool existe = await _repository.ExistePorIdAsync(id);

                if (!existe)
                    throw new KeyNotFoundException($"La Promoción no existe.");

                await _repository.ActivarAsync(id);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Error al activar la Promoción", ex);
            }
        }

        public async Task DesactivarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Promoción debe ser un número entero positivo.");

            try
            {
                bool existe = await _repository.ExistePorIdAsync(id);

                if (!existe)
                    throw new KeyNotFoundException($"La Promoción no existe.");

                await _repository.DesactivarAsync(id);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Error al desactivar la Promoción", ex);
            }
        }

        public async Task<Promocion?> ObtenerPorIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Promoción debe ser un número entero positivo.");

            try
            {
                var promocion = await _repository.ObtenerPorIdAsync(id);

                if (promocion is null)
                    throw new KeyNotFoundException($"La Promoción no existe.");

                return promocion;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Ocurrió un error interno al obtener el Producto", ex);
            }
        }

        public async Task<PagedResult<PromocionPaginadoDTO>> ObtenerTodos(
            string filtro = "todos",
            int pageNumber = 1,
            int pageSize = 10,
            string orderBy = "nombre asc",
            string? busqueda = null
            )
        {
            try
            {
                var query = _repository.ObtenerTodos();

                query = filtro switch
                {
                    "activo" => query.Where(p => p.Activo == true),
                    "inactivo" => query.Where(p => p.Activo == false),
                    "porcentaje" => query.Where(p => p.TipoDescuento.Equals("PORCENTAJE")),
                    "fijo" => query.Where(p => p.TipoDescuento.Equals("FIJO")),
                    "vigente" => query.Where(p =>
                                             p.Activo == true &&
                                             DateTime.Now.Date >= p.FechaInicio.Date &&
                                             DateTime.Now.Date <= p.FechaFin.Date),
                    _ => query
                };

                if (!string.IsNullOrEmpty(busqueda))
                {
                    query = query.Where(p =>
                        EF.Functions.Like(p.Nombre, $"%{busqueda}%")
                    );
                }

                query = orderBy switch
                {
                    "fechaInicio asc" => query.OrderBy(p => p.FechaInicio),
                    "fechaInicio desc" => query.OrderByDescending(p => p.FechaInicio),
                    "nombre desc" => query.OrderByDescending(p => p.Nombre),
                    "tipoDescuento asc" => query.OrderBy(p => p.TipoDescuento),
                    "tipoDescuento desc" => query.OrderByDescending(p => p.TipoDescuento),
                    "valorDescuento asc" => query.OrderBy(p => p.ValorDescuento),
                    "valorDescuento desc" => query.OrderByDescending(p => p.ValorDescuento),
                    _ => query.OrderBy(t => t.Nombre)
                };

                var totalCount = await query.CountAsync();
                var itemsDto = await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(p => new PromocionPaginadoDTO
                    {
                        Nombre = p.Nombre,
                        PromocionID = p.PromocionID,
                        TipoDescuento = p.TipoDescuento,
                        ValorDescuento = p.ValorDescuento,
                        FechaInicio = p.FechaInicio,
                        FechaFin = p.FechaFin,
                    })
                    .ToListAsync();

                return new PagedResult<PromocionPaginadoDTO>
                {
                    Items = itemsDto,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Error al obtener las Promociones", ex);
            }
        }

        private async Task ValidarPromocionAsync(PromocionDTO promocion, int? id = null)
        {
            ArgumentNullException.ThrowIfNull(promocion);

            if (string.IsNullOrWhiteSpace(promocion.Nombre))
                throw new ArgumentException("El nombre de la Promoción es obligatorio.");

            if (string.IsNullOrWhiteSpace(promocion.TipoDescuento))
                throw new ArgumentException("El tipo de descuento de la Promoción es obligatorio.");

            if (promocion.ValorDescuento <= 0)
                throw new ArgumentException("El valor de descuento de la Promoción debe ser un número decimal positivo.");

            bool existeNombre = await _repository.ExisteNombreAsync(promocion.Nombre, id);

            if (existeNombre)
                throw new ArgumentException($"Ya existe una Promoción con el nombre '{promocion.Nombre}.'");
        }
    }
}
