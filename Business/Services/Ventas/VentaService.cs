using Business.DTOs;
using Business.Interfaces.Ventas;
using Business.Shared;
using Data.Repositories.Interfaces.Ventas;
using Business.Interfaces.Productos;
using Entities.Ventas;
using Microsoft.EntityFrameworkCore;

namespace Business.Services.Ventas
{
    public class VentaService : IVentaService
    {
        private readonly IVentaRepository _repository;
        private readonly IInventarioService _inventarioService;
        private readonly IDetalleVentaRepository _detalleVentaRepository;

        public VentaService(IVentaRepository repository,
            IInventarioService inventarioService,
            IDetalleVentaRepository detalleVentaRepository)
        {
            _repository = repository;
            _inventarioService = inventarioService;
            _detalleVentaRepository = detalleVentaRepository;
        }

        public async Task AgregarAsync(VentaPostDTO ventaDto)
        {
            ArgumentNullException.ThrowIfNull(ventaDto);

            if (ventaDto.Total <= 0)
                throw new ArgumentException("El total de la venta debe ser un número decimal positivo.");

            if (ventaDto.ClienteID <= 0)
                throw new ArgumentException("El ID del Cliente debe ser un número entero positico.");
            
            if (ventaDto.SucursalID <= 0)
                throw new ArgumentException("El ID de la Sucursal debe ser un número entero positico.");

            if (ventaDto.Detalles.Count == 0)
                throw new ArgumentException("Al menos un Producto es requerido para la Venta.");

            string serie = await GenerarSerieVentaAsync();

            try
            {
                var venta = new Venta
                {
                    Serie = serie,
                    Fecha = ventaDto.Fecha,
                    Total = ventaDto.Total,
                    ClienteID = ventaDto.ClienteID,
                    SucursalID = ventaDto.SucursalID,
                    UsuarioID = ventaDto.UsuarioID ?? null,
                    Estado = "PENDIENTE",
                    Detalles = ventaDto.Detalles.Select(v => new DetalleVenta
                    {
                        Cantidad = v.Cantidad,
                        PrecioUnitario = v.PrecioUnitario,
                        ProductoID = v.ProductoID,
                        Subtotal = v.Subtotal,
                        PromocionID = v.PromocionID ?? null,
                        Activo = true,
                        PrecioOriginal = v.PrecioOriginal,
                    }).ToList()
                };

                await _repository.AgregarAsync(venta);

                if (ventaDto.UsuarioID is not null)
                {
                    await _repository.RegistrarLogVenta(
                        accion: "Registro de Venta",
                        observacion: $"Se registró la venta {venta.Serie} con total de Q{venta.Total}.",
                        usuarioId: ventaDto.UsuarioID.Value,
                        sucursalId: ventaDto.SucursalID,
                        ventaId: venta.VentaID
                    );
                }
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
                throw new InvalidOperationException("Error inesperado al agregar la Venta.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Ocurrió un error interno al agregar la Venta.", ex);
            }
        }

        public async Task ActualizarAsync(int id, VentaPutDTO ventaDto)
        {
            ArgumentNullException.ThrowIfNull(ventaDto);

            if (id <= 0)
                throw new ArgumentException("El ID de la venta debe ser un número entero positivo.");

            if (ventaDto.Total <= 0)
                throw new ArgumentException("El total de la venta debe ser un número decimal positivo.");
            try
            {
                bool existe = await _repository.ExistePorIdAsync(id);

                if (!existe)
                    throw new KeyNotFoundException($"La Venta no existe.");

                var venta = new Venta
                {
                    VentaID = id,
                    Total = ventaDto.Total,
                    UsuarioID = ventaDto.UsuarioID,
                    Estado = ventaDto.Estado,
                };

                await _repository.ActualizarAsync(venta);

                await _repository.RegistrarLogVenta(
                    accion: "Actualización de Venta",
                    observacion: $"Se actualizó la venta {ventaDto.Serie}. Nuevo total: Q{venta.Total}, estado: {venta.Estado}.",
                    usuarioId: ventaDto.UsuarioID,
                    sucursalId: ventaDto.SucursalID,
                    ventaId: id
                );

                var detalles = await _detalleVentaRepository.ObtenerPorVenta(id);

                var productosVendidos = detalles
                    .Select(d => (d.ProductoID, d.Cantidad))
                    .ToList();


                if (ventaDto.Estado == "PAGADO") { 
                    await _inventarioService.ReducirStockAsync(ventaDto.SucursalID, productosVendidos);
                }
                else if (ventaDto.Estado == "CANCELADO")
                {
                    await _inventarioService.AumentarStockAsync(ventaDto.SucursalID, productosVendidos);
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
                throw new InvalidOperationException("Error inesperado al actualizar la Venta.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Ocurrió un error interno al actualizar la Venta. {ex}");
            }
        }

        public async Task CambiarEstadoAsync(int id, string estado)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Venta debe ser un número entero positivo.");

            if (!estado.Equals("PENDIENTE")
            && !estado.Equals("PAGADO")
            && !estado.Equals("CANCELADO")
            )
                throw new ArgumentException("Estado inválido");

            try
            {
                bool existe = await _repository.ExistePorIdAsync(id);

                if (!existe)
                    throw new KeyNotFoundException($"La Venta no existe.");

                await _repository.CambiarEstadoAsync(id, estado);

                //await _repository.RegistrarLogVenta(
                //    accion: "Actualización de Venta",
                //    observacion: $"Se actualizó la venta con ID {existe.VentaID}. Nuevo estado: {estado}.",
                //    usuarioId: existe.UsuarioID,
                //    sucursalId: existe.SucursalID,
                //    ventaId: id
                //);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Error al cambiar el estado de la Venta", ex);
            }
        }

        public async Task<string> GenerarSerieVentaAsync()
        {
            int anio = DateTime.Now.Year;
            int cantidad = await _repository.ContarVentasPorAnioAsync(anio);
            int siguienteNumero = cantidad + 1;
            string serie = $"VTA-{anio}-{siguienteNumero:D6}";

            return serie;
        }

        public async Task<VentaGetDTO?> ObtenerPorIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Venta debe ser un número entero positivo.");
            try
            {
                var venta = await _repository.ObtenerPorIdAsync(id);

                if (venta is null)
                    throw new KeyNotFoundException($"La Venta no existe.");

                return new VentaGetDTO
                {
                    Serie = venta.Serie,
                    Fecha = venta.Fecha,
                    Estado = venta.Estado,
                    Cliente = new ClienteListadoDTO
                    {
                        ClienteID = venta.Cliente.ClienteID,
                        Nombre = venta.Cliente.Nombre
                    },
                    Usuario = venta.UsuarioID != null ? new VentaUsuarioDTO
                    {
                        UsuarioID = venta.Usuario.UsuarioID,
                        Nombre = venta.Usuario.Nombre
                    } : null,
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Ocurrió un error interno al obtener las Ventas", ex);
            }
        }
        
        public async Task<IEnumerable<Venta>> ObtenerParaCliente(int clienteId)
        {
            if (clienteId <= 0)
                throw new ArgumentException("El ID del Cliente debe ser un número entero positivo.");
            try
            {
                return await _repository.ObtenerParaCliente(clienteId);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Ocurrió un error interno al obtener la Venta", ex);
            }
        }

        public async Task<PagedResult<VentaPaginadaDTO>> ObtenerTodos(
            int sucursalId = 0,
            string filtro = "todos",
            int pageNumber = 1,
            int pageSize = 10,
            string orderBy = "nombre asc",
            string? busqueda = null
        )
        {
            try
            {
                var query = _repository.ObtenerTodos()
                    .Where(v => v.SucursalID == sucursalId)
                    .Include(c => c.Cliente)
                    .AsQueryable();

                query = filtro.ToLower() switch
                {
                    "pendiente" => query = query.Where(v => v.Estado == "PENDIENTE"),
                    "pagado" => query = query.Where(v => v.Estado == "PAGADO"),
                    "cancelado" => query = query.Where(v => v.Estado == "CANCELADO"),
                    _ => query.OrderBy(u => u.Fecha)
                };

                if (!string.IsNullOrWhiteSpace(busqueda))
                {
                    query = query.Where(u => EF.Functions.Like(u.Cliente.Nombre, $"%{busqueda}%"));
                    query = query.Where(u => EF.Functions.Like(u.Serie, $"%{busqueda}%"));
                }

                query = orderBy.ToLower() switch
                {
                    "fecha desc" => query.OrderByDescending(v => v.Fecha),
                    "nombreCliente asc" => query.OrderBy(v => v.Cliente.Nombre),
                    "nombreCliente desc" => query.OrderByDescending(v => v.Cliente.Nombre),
                    "total asc" => query.OrderBy(v => v.Total),
                    "total desc" => query.OrderByDescending(v => v.Total),
                    "estado asc" => query.OrderBy(v => v.Estado),
                    "estado desc" => query.OrderByDescending(v => v.Estado),
                    _ => query.OrderBy(v => v.Fecha)
                };

                var totalCount = await query.CountAsync();

                var items = await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var itemsDto = items.Select(v => new VentaPaginadaDTO
                {
                    VentaID = v.VentaID,
                    Serie = v.Serie,
                    Fecha = v.Fecha,
                    Estado = v.Estado,
                    NombreCliente = v.Cliente.Nombre,
                    Total = v.Total,
                });

                return new PagedResult<VentaPaginadaDTO>
                {
                    Items = itemsDto,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al obtener las Ventas", ex);
            }
        }
    }
}
