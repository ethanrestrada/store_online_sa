using Business.Interfaces.Ventas;
using Business.Services.Usuarios;
using Common.DTOs;
using Common.Shared;
using Data.Repositories.Interfaces.Queries;
using Data.Repositories.Interfaces.Ventas;
using Entities.Ventas;

namespace Business.Services.Ventas
{
    public class VentaService : IVentaService
    {
        private readonly IVentaQueries _queries;
        private readonly IVentaRepository _repository;
        private readonly CommerceOperations _operations;
        private readonly BranchAccess _access;

        public VentaService(IVentaRepository repository,
            CommerceOperations operations, BranchAccess access, IVentaQueries queries)
        {
            _queries = queries;
            _operations = operations;
            _access = access;
            _repository = repository;
        }

        public async Task AgregarAsync(VentaPostDTO ventaDto)
        {
            await _operations.CreateSaleAsync(ventaDto);
        }

        public async Task ActualizarAsync(int id, VentaPutDTO ventaDto)
        {
            ArgumentNullException.ThrowIfNull(ventaDto);
            await _operations.UpdateSaleAsync(id, ventaDto);
        }

        public async Task CambiarEstadoAsync(int id, string estado)
        {
            await _operations.ChangeSaleStateAsync(id, estado);
        }

        public async Task<string> GenerarSerieVentaAsync()
        {
            _ = _access.UserId;
            return await Task.FromResult($"VTA-{DateTime.UtcNow.Year}-AUTOMATICA");
        }

        public async Task<VentaGetDTO?> ObtenerPorIdAsync(int id)
        {
            var venta = await _operations.ReadSaleAsync(id);
            return new VentaGetDTO
            {
                VentaID = venta.VentaID,
                SucursalID = venta.SucursalID,
                Total = venta.Total,
                Detalles = venta.Detalles.Where(d => d.Activo).OrderBy(d => d.DetalleVentaID)
                    .Select(DescribirDetalle).ToList(),
                Serie = venta.Serie,
                Fecha = venta.Fecha,
                Estado = venta.Estado,
                Cliente = new ClienteListadoDTO { ClienteID = venta.ClienteID, Nombre = venta.Cliente.Nombre, Activo = venta.Cliente.Activo },
                Usuario = venta.Usuario is null ? null : new VentaUsuarioDTO { UsuarioID = venta.Usuario.UsuarioID, Nombre = venta.Usuario.Nombre }
            };
        }

        internal static DetalleVentaPaginadoDTO DescribirDetalle(DetalleVenta d) => new()
        {
            DetalleVentaID = d.DetalleVentaID,
            Cantidad = d.Cantidad,
            PrecioUnitario = d.PrecioUnitario,
            PrecioOriginal = d.PrecioOriginal,
            Subtotal = d.Subtotal,
            Producto = new VentaProductoDTO { ProductoID = d.ProductoID, Nombre = d.Producto.Nombre },
            Promocion = d.PromocionID.HasValue ? new VentaPromocionDTO
            {
                PromocionID = d.PromocionID.Value,
                PrecioFinal = d.PrecioUnitario,
                TipoDescuento = "FIJO",
                ValorDescuento = Math.Max(0m, d.PrecioOriginal - d.PrecioUnitario)
            } : null
        };

        public async Task<IEnumerable<Venta>> ObtenerParaCliente(int clienteId)
        {
            _ = _access.UserId;

            if (clienteId <= 0)
                throw new ArgumentException("Cliente inválido.");

            var sales = await _repository.ObtenerParaCliente(clienteId);

            return sales.Where(s => _access.IsAdministrator || s.SucursalID == _access.Resolve(null)).ToArray();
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
            sucursalId = _access.Resolve(sucursalId);
            return await _queries.ObtenerTodos(sucursalId, filtro, pageNumber, pageSize, orderBy, busqueda);
        }
    }
}