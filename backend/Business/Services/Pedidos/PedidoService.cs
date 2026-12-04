using Business.Interfaces.Usuarios;
using Business.Services.Productos;
using Business.Services.Usuarios;
using Business.Services.Ventas;
using Business.Shared;
using Common.DTOs;
using Common.Shared;
using Data.Repositories.Implementations;
using Data.Repositories.Interfaces;
using Entities.Pedidos;

namespace Business.Services.Pedidos;

public sealed class PedidoService(PedidoRepository repository, ICommerceSession store, ICurrentActor actor,
    BranchAccess access, DocumentPricingService pricing, CommerceOperations commerce,
    Business.Interfaces.Carritos.ICarritoService carts)
{
    public async Task<PedidoGetDTO> CrearDesdeCarritoAsync(PedidoDesdeCarritoDTO request)
    {
        if (!actor.IsCustomer || actor.UserId <= 0)
            throw new AccessDeniedException();
        if (request.SolicitudID == Guid.Empty)
            throw new ArgumentException("La clave de solicitud es obligatoria.");
        PedidoGetDTO? result = null;
        await store.ExecuteAsync(async () =>
        {
            var existing = await repository.PorSolicitudAsync(actor.UserId, request.SolicitudID);
            if (existing is not null)
            {
                if (existing.SucursalID != request.SucursalID)
                    throw new ConflictException("La solicitud ya se usó para otra sucursal.");
                result = Describir(existing);
                return;
            }
            var cart = await carts.ObtenerActualAsync();
            if (request.DetallesEsperados is not null)
            {
                var expected = DocumentPricingService.Validar(request.DetallesEsperados);
                if (cart.Detalles.Count != expected.Length || expected.Any(e =>
                    !cart.Detalles.Any(d => d.ProductoID == e.ProductoID && d.Cantidad == e.Cantidad)))
                    throw new ConflictException("El carrito cambió. Actualice y revise sus cantidades antes de enviar el pedido.");
            }
            result = await CrearAsync(new PedidoPostDTO
            {
                SolicitudID = request.SolicitudID,
                SucursalID = request.SucursalID,
                Detalles = cart.Detalles.Select(d => new ProductoCantidadDTO { ProductoID = d.ProductoID, Cantidad = d.Cantidad }).ToList()
            });
            await carts.VaciarAsync();
        });
        return result!;
    }

    public async Task<PedidoGetDTO> CrearAsync(PedidoPostDTO request)
    {
        if (!actor.IsCustomer || actor.UserId <= 0)
            throw new AccessDeniedException();
        if (request.SolicitudID == Guid.Empty)
            throw new ArgumentException("La clave de solicitud es obligatoria.");
        var items = DocumentPricingService.Validar(request.Detalles);
        PedidoGetDTO? result = null;
        await store.ExecuteAsync(async () =>
        {
            var existing = await repository.PorSolicitudAsync(actor.UserId, request.SolicitudID);
            if (existing is not null)
            {
                if (existing.SucursalID != request.SucursalID || existing.Detalles.Count != items.Length ||
                    items.Any(d => !existing.Detalles.Any(e => e.ProductoID == d.ProductoID && e.Cantidad == d.Cantidad)))
                    throw new ConflictException("La solicitud ya se usó con otro contenido.");
                result = Describir(existing);
                return;
            }
            if (!await store.ActiveCustomerAsync(actor.UserId))
                throw new AccessDeniedException();
            var lines = await pricing.CalcularAsync(items, request.SucursalID);
            if (lines.Any(l => !l.ExistenciaDisponible))
                throw new ConflictException("Stock insuficiente en la sucursal. Revise las cantidades.");
            var order = new Pedido
            {
                SolicitudID = request.SolicitudID,
                ClienteID = actor.UserId,
                SucursalID = request.SucursalID,
                Fecha = DateTime.UtcNow,
                TotalEstimado = lines.Sum(l => l.Subtotal),
                Detalles = lines.Select(l => new DetallePedido
                {
                    ProductoID = l.ProductoID,
                    NombreProducto = l.Nombre,
                    Cantidad = l.Cantidad,
                    PrecioUnitario = l.PrecioUnitario,
                    Subtotal = l.Subtotal
                }).ToList()
            };
            await repository.AgregarAsync(order);
            result = Describir((await repository.ObtenerAsync(order.PedidoID))!);
        });
        return result!;
    }

    private async Task<Pedido> AutorizadoAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Pedido inválido.");
        var order = await repository.ObtenerAsync(id) ?? throw new KeyNotFoundException("El pedido no existe.");
        if (actor.IsCustomer)
        {
            if (order.ClienteID != actor.UserId)
                throw new AccessDeniedException();
        }
        else
            access.Require(order.SucursalID);
        return order;
    }

    public async Task<PedidoGetDTO> ObtenerAsync(int id) => Describir(await AutorizadoAsync(id));

    public async Task<PagedResult<PedidoGetDTO>> ListarAsync(string? estado, int pageNumber, int pageSize,
        int? sucursalId = null, DocumentoFiltrosDTO? filtros = null)
    {
        Pagination.Validate(pageNumber, pageSize);
        filtros?.Validar();
        if (sucursalId is <= 0)
            throw new ArgumentException("La sucursal debe ser positiva.");
        if (estado is not null && !new[] { "PENDIENTE", "CONVERTIDO", "ANULADO" }.Contains(estado))
            throw new ArgumentException("Estado inválido.");
        int? customer = null, branch = sucursalId;
        if (actor.IsCustomer)
            customer = actor.UserId;
        else
        {
            _ = access.UserId;
            if (!actor.IsAdministrator || sucursalId.HasValue)
                branch = access.Resolve(sucursalId);
        }
        var list = await repository.ListarAsync(customer, branch, estado, pageNumber, pageSize, filtros);
        return new PagedResult<PedidoGetDTO>
        {
            Items = list.Items.Select(Describir),
            TotalCount = list.TotalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<PedidoGetDTO> ConvertirAsync(int id)
    {
        _ = access.UserId;
        PedidoGetDTO? result = null;
        await store.ExecuteAsync(async () =>
        {
            var order = await AutorizadoAsync(id);
            if (order.Estado == "CONVERTIDO")
            {
                result = Describir(order);
                return;
            }
            if (order.Estado != "PENDIENTE")
                throw new ConflictException("Solo se convierten pedidos pendientes.");
            var items = order.Detalles.Select(d => new ProductoCantidadDTO { ProductoID = d.ProductoID, Cantidad = d.Cantidad }).ToArray();
            var prices = await pricing.CalcularAsync(items, order.SucursalID);
            if (prices.Any(p => !p.ExistenciaDisponible))
                throw new ConflictException("Stock insuficiente para procesar el pedido.");
            var sale = await commerce.CreateSaleDocumentAsync(new VentaPostDTO
            {
                ClienteID = order.ClienteID,
                SucursalID = order.SucursalID,
                Fecha = DateTime.UtcNow,
                Detalles = items.Select(d => new DetalleVentaPostDTO { ProductoID = d.ProductoID, Cantidad = d.Cantidad }).ToList()
            });
            order.VentaID = sale.VentaID;
            order.Estado = "CONVERTIDO";
            result = Describir(order);
        });
        return result!;
    }

    public async Task<PedidoGetDTO> AnularAsync(int id)
    {
        PedidoGetDTO? result = null;
        await store.ExecuteAsync(async () =>
        {
            var order = await AutorizadoAsync(id);
            if (order.Estado == "CONVERTIDO")
                throw new ConflictException("El pedido ya tiene una venta; gestione su estado en ventas.");
            order.Estado = "ANULADO";
            result = Describir(order);
        });
        return result!;
    }

    private static PedidoGetDTO Describir(Pedido p) => new()
    {
        PedidoID = p.PedidoID,
        ClienteID = p.ClienteID,
        NombreCliente = p.Cliente?.Nombre ?? "",
        SucursalID = p.SucursalID,
        NombreSucursal = p.Sucursal?.Nombre ?? "",
        Fecha = p.Fecha,
        Estado = p.Estado,
        TotalEstimado = p.TotalEstimado,
        VentaID = p.VentaID,
        Detalles = p.Detalles.OrderBy(d => d.ProductoID).Select(d => new PedidoDetalleDTO
        {
            ProductoID = d.ProductoID,
            NombreProducto = d.NombreProducto,
            Cantidad = d.Cantidad,
            PrecioUnitario = d.PrecioUnitario,
            Subtotal = d.Subtotal
        }).ToList()
    };
}