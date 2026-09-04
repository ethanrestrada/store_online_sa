using Business.DTOs;
using Business.Interfaces.Productos;
using Business.Interfaces.Sucursales;
using Business.Shared;
using Data.Repositories.Implementations.Ventas;
using Data.Repositories.Interfaces.Sucursales;
using Data.Repositories.Interfaces.Ventas;
using Entities.Sucursales;
using Entities.Ventas;
using Microsoft.EntityFrameworkCore;

namespace Business.Services.Sucursales
{
    public class TrasladoService : ITrasladoService
    {
        private readonly ITrasladoRepository _repository;
        private readonly IInventarioService _inventarioService;
        private readonly IDetalleTrasladoRepository _detalleTrasladoRepository;

        public TrasladoService(ITrasladoRepository repository, 
            IInventarioService inventarioService,
            IDetalleTrasladoRepository detalleTrasladoRepository)
        {
            _repository = repository;
            _inventarioService = inventarioService;
            _detalleTrasladoRepository = detalleTrasladoRepository;
        }

        public async Task AgregarAsync(TrasladoDTO trasladoDto)
        {
            ArgumentNullException.ThrowIfNull(trasladoDto);

            if (trasladoDto.SucursalOrigenID <= 0)
                throw new ArgumentException("La Sucursal de Origen es obligatoria.");

            if (trasladoDto.SucursalDestinoID <= 0)
                throw new ArgumentException("La Sucursal de Destino es obligatoria.");

            if (trasladoDto.UsuarioID <= 0)
                throw new ArgumentException("El Usuario es obligatorio.");

            if (trasladoDto.Detalles.Count == 0)
                throw new ArgumentException("Al menos un Producto es requerido para el Traslado .");

            try
            {
                var existeNumeroSerie = await _repository.ExisteNumeroSerie(trasladoDto.Serie);

                if (existeNumeroSerie)
                    throw new InvalidOperationException("El número de serie ya existe.");

                string serie = await GenerarSerieTrasladoAsync();

                var traslado = new Traslado
                {
                    FechaSolicitud = trasladoDto.FechaSolicitud,
                    Serie = serie,
                    FechaEnvio = trasladoDto.FechaEnvio,
                    FechaRecepcion = trasladoDto.FechaRecepcion,
                    UsuarioID = trasladoDto.UsuarioID,
                    SucursalOrigenID = trasladoDto.SucursalOrigenID,
                    SucursalDestinoID = trasladoDto.SucursalDestinoID,
                    Estado = "SOLICITADO",
                    Detalles = trasladoDto.Detalles.Select(dt => new DetalleTraslado
                    {
                        Cantidad = dt.Cantidad,
                        ProductoID = dt.ProductoID,
                        Activo = true
                    }).ToList()
                };

                await _repository.AgregarAsync(traslado);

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
                throw new InvalidOperationException($"Error inesperado al agregar el Traslado. {ex}");
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Ocurrió un error interno al agregar la Tras. {ex}");
            }
        }

        public async Task ActualizarAsync(int id, TrasladoPutDTO traslado)
        {
            try
            {
                bool existe = await _repository.ExistePorIdAsync(id);

                if (!existe)
                    throw new KeyNotFoundException($"La Venta no existe.");

                var venta = new Traslado
                {
                    TrasladoID = id,
                    FechaRecepcion = traslado.FechaRecepcion,
                    Estado = traslado.Estado,
                };

                await _repository.ActualizarAsync(venta);

                var detalles = await _detalleTrasladoRepository.ObtenerPorTraslado(id);

                if(traslado.Estado == "RECIBIDO")
                {
                    var productosVendidos = detalles
                    .Select(d => (d.ProductoID, d.Cantidad))
                    .ToList();

                    await _inventarioService.AumentarStockAsync(traslado.SucursalID, productosVendidos);
                }

            }
            catch (KeyNotFoundException ex)
            {
                throw new KeyNotFoundException(ex.Message);
            }
            catch (ArgumentException ex)
            {
                throw new ArgumentException(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Error inesperado al actualizar el traslado. {ex}", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Ocurrió un error interno al actualizar la Venta. {ex}");
            }
        }


        public async Task ActualizarFechaRecepcionAsync(int id, DateTime fechaRecepcion)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del Traslado debe ser un número entero positivo.");

            if (fechaRecepcion == default)
                throw new ArgumentException("La fecha de recepción no es válida.");

            if (fechaRecepcion > DateTime.Now)
                throw new ArgumentException("La fecha de recepción no puede ser una fecha futura.");

            try
            {
                bool existe = await _repository.ExistePorIdAsync(id);

                if (!existe)
                    throw new KeyNotFoundException($"El Traslado no existe.");

                await _repository.ActualizarFechaRecepcionAsync(id, fechaRecepcion);
            }
            catch (KeyNotFoundException ex)
            {
                throw new KeyNotFoundException(ex.Message);
            }
            catch (ArgumentException ex)
            {
                throw new ArgumentException(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Error inesperado al actualizar el Traslado.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Ocurrió un error interno al agregar la Traslado.", ex);
            }
        }

        public async Task ActualizarEstadoAsync(int id, string estado)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del Traslado debe ser un número entero positivo.");

            if (!estado.Equals("SOLICITADO")
            && !estado.Equals("ENVIADO")
            && !estado.Equals("RECIBIDO")
            && !estado.Equals("ANULADO")
            )
                throw new ArgumentException("Estado inválido.");
            
            try
            {
                    bool existe = await _repository.ExistePorIdAsync(id);

                    if (!existe)
                        throw new KeyNotFoundException($"El Traslado no existe.");

                    await _repository.CambiarEstadoAsync(id, estado);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Error al cambiar el estado del Traslado", ex);
            }
        }

        public async Task<TrasladoGetDTO> ObtenerPorIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del Traslado debe ser un número entero positivo.");

            try
            {
                var traslado = await _repository.ObtenerPorIdAsync(id);

                if (traslado is null)
                    throw new KeyNotFoundException($"El Traslado no existe.");

                return new TrasladoGetDTO
                {
                    TrasladoID = traslado.TrasladoID,
                    FechaSolicitud = traslado.FechaSolicitud,
                    Serie = traslado.Serie,
                    FechaEnvio = traslado.FechaEnvio,
                    FechaRecepcion = traslado.FechaRecepcion,
                    SucursalOrigenID = traslado.SucursalOrigenID,
                    SucursalDestinoID = traslado.SucursalDestinoID,
                    Estado = traslado.Estado,
                    UsuarioID = traslado.UsuarioID,
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Ocurrió un error interno al obtener el Traslado", ex);
            }
        }

        public async Task<string> GenerarSerieTrasladoAsync()
        {
            int anio = DateTime.Now.Year;

            int cantidad = await _repository.ContarTrasladosPorAnioAsync(anio);

            int siguienteNumero = cantidad + 1;
            string serie = $"TRSLD-{anio}-{siguienteNumero:D6}";

            return serie;
        }

        public async Task<PagedResult<TrasladoListado>> ObtenerTodos(
            int sucursalIDSolicitante,
            string filtro = "todos",
            int pageNumber = 1,
            int pageSize = 10,
            string orderBy = "fechaSolicitud asc",
            string? busqueda = null)
        {
            try
            {
                var query = _repository.ObtenerTodos()
                    .Include(t => t.SucursalOrigen)
                    .Include(t => t.SucursalDestino)
                    .AsQueryable();

                if (filtro == "solicitados")
                {
                    query = query.Where(t => t.SucursalOrigenID == sucursalIDSolicitante);
                }
                else if (filtro == "recibidos")
                {
                    query = query.Where(t => t.SucursalDestinoID == sucursalIDSolicitante);
                }
                else
                {
                    query = query.Where(t =>
                        t.SucursalOrigenID == sucursalIDSolicitante ||
                        t.SucursalDestinoID == sucursalIDSolicitante);
                }

                query = filtro switch
                {
                    "pendiente" => query.Where(t => t.Estado == "PENDIENTE"),
                    "enviado" => query.Where(t => t.Estado == "ENVIADO"),
                    "recibido" => query.Where(t => t.Estado == "RECIBIDO"),
                    "reciente" => query.Where(t => t.FechaSolicitud >= DateTime.UtcNow.AddDays(-30)),
                    _ => query
                };

                if (!string.IsNullOrWhiteSpace(busqueda))
                {
                    string pattern = $"%{busqueda}%";
                    query = query.Where(t =>
                        EF.Functions.Like(t.Serie, pattern) ||
                        EF.Functions.Like(t.SucursalOrigen.Nombre, pattern) ||
                        EF.Functions.Like(t.SucursalDestino.Nombre, pattern)
                    );
                }

                query = orderBy.ToLower() switch
                {
                    "solicitud desc" => query.OrderByDescending(t => t.FechaSolicitud),
                    "solicitud asc" => query.OrderBy(t => t.FechaSolicitud),
                    "nombre asc" => query.OrderBy(t => t.SucursalOrigen.Nombre),
                    "nombre desc" => query.OrderByDescending(t => t.SucursalOrigen.Nombre),
                    _ => query.OrderByDescending(t => t.FechaSolicitud)
                };

                var totalCount = await query.CountAsync();

                var itemsDto = await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(t => new TrasladoListado
                    {
                        TrasladoID = t.TrasladoID,
                        FechaSolicitud = t.FechaSolicitud,
                        NombreSucursalOrigen = t.SucursalOrigen.Nombre,
                        NombreSucursalDestino = t.SucursalDestino.Nombre,
                        Estado = t.Estado,
                        Serie = t.Serie,
                    })
                    .ToListAsync();

                return new PagedResult<TrasladoListado>
                {
                    Items = itemsDto,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al obtener los traslados", ex);
            }
        }
    }
}
