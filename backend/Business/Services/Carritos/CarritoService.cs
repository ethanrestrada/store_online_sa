using Business.Interfaces.Carritos;
using Business.Interfaces.Usuarios;
using Business.Services.Productos;
using Business.Shared;
using Common.DTOs;
using Common.Utils;
using Data.Repositories.Interfaces;
using Data.Repositories.Interfaces.Carritos;
using Entities.Carrito;

namespace Business.Services.Carritos;

public sealed class CarritoService(ICarritoRepository repository, ICommerceSession store,
    ICurrentActor actor, DocumentPricingService pricing) : ICarritoService
{
    public async Task<CarritoGetDTO> ObtenerActualAsync()
    {
        var clientId = ClienteActual();
        CarritoGetDTO? result = null;
        await store.ExecuteAsync(async () =>
        {
            await ValidarClienteAsync(clientId);
            var cart = await repository.ObtenerPorCliente(clientId);
            result = await DescribirAsync(cart, clientId);
        });
        return result!;
    }

    public Task<CarritoGetDTO> GuardarAsync(CarritoGuardarDTO request)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ModificarAsync(_ => request.Detalles);
    }

    public Task<CarritoGetDTO> GuardarProductoAsync(int productoId, int cantidad)
    {
        if (productoId <= 0 || cantidad <= 0)
            throw new ArgumentException("Producto y cantidad deben ser positivos.");

        return ModificarAsync(cart => (cart?.Detalles ?? [])
            .Where(d => d.ProductoID != productoId)
            .Select(d => new ProductoCantidadDTO { ProductoID = d.ProductoID, Cantidad = d.Cantidad })
            .Append(new ProductoCantidadDTO { ProductoID = productoId, Cantidad = cantidad }));
    }

    public Task<CarritoGetDTO> ImportarAsync(CarritoGuardarDTO request)
    {
        ArgumentNullException.ThrowIfNull(request);
        var incoming = DocumentPricingService.Validar(request.Detalles, allowEmpty: true);
        return ModificarAsync(cart => (cart?.Detalles ?? [])
            .Select(d => new ProductoCantidadDTO { ProductoID = d.ProductoID, Cantidad = d.Cantidad })
            .Concat(incoming).GroupBy(d => d.ProductoID)
            .Select(g => new ProductoCantidadDTO { ProductoID = g.Key, Cantidad = g.Max(d => d.Cantidad) }));
    }

    public Task EliminarProductoAsync(int productoId)
    {
        if (productoId <= 0)
            throw new ArgumentException("El identificador de producto debe ser positivo.");

        return QuitarAsync(productoId);
    }

    public Task VaciarAsync() => QuitarAsync(null);

    private async Task<CarritoGetDTO> ModificarAsync(Func<Carrito?, IEnumerable<ProductoCantidadDTO>> update)
    {
        var clientId = ClienteActual();
        CarritoGetDTO? result = null;

        await store.ExecuteAsync(async () =>
        {
            await ValidarClienteAsync(clientId);
            var cart = await repository.ObtenerPorCliente(clientId);
            var lines = await pricing.CalcularAsync(update(cart), allowEmpty: true);

            if (cart is null && lines.Length == 0)
            {
                result = new CarritoGetDTO { ClienteID = clientId };
                return;
            }

            var isNew = cart is null;

            cart ??= new Carrito { ClienteID = clientId, FechaCreacion = DateTime.UtcNow };
            cart.Detalles = lines.Select(p => new DetalleCarrito
            {
                ProductoID = p.ProductoID,
                Cantidad = p.Cantidad,
                PrecioUnitario = p.PrecioUnitario,
                Subtotal = p.Subtotal
            }).ToList();
            cart.Total = lines.Sum(p => p.Subtotal);

            if (isNew)
                await repository.AgregarAsync(cart);
            else
                await repository.ActualizarAsync(cart);

            result = new CarritoGetDTO
            {
                CarritoID = cart.CarritoID,
                ClienteID = clientId,
                FechaCreacion = cart.FechaCreacion,
                Total = cart.Total,
                Detalles = lines.OrderBy(p => p.ProductoID).Select(p => new CarritoDetalleDTO
                {
                    ProductoID = p.ProductoID,
                    NombreProducto = p.Nombre,
                    Cantidad = p.Cantidad,
                    PrecioUnitario = p.PrecioUnitario,
                    Subtotal = p.Subtotal,
                    ProductoActivo = true
                }).ToList()
            };
        });

        return result!;
    }

    private Task QuitarAsync(int? productoId)
    {
        var clientId = ClienteActual();

        return store.ExecuteAsync(async () =>
        {
            await ValidarClienteAsync(clientId);
            var cart = await repository.ObtenerPorCliente(clientId);
            if (cart is null)
                return;
            if (productoId.HasValue && !cart.Detalles.Any(d => d.ProductoID == productoId.Value))
                return;
            cart.Detalles = productoId.HasValue
                ? cart.Detalles.Where(d => d.ProductoID != productoId.Value).ToList() : [];
            cart.Total = cart.Detalles.Sum(d => d.Subtotal);
            await repository.ActualizarAsync(cart);
        });
    }

    private async Task<CarritoGetDTO> DescribirAsync(Carrito? cart, int clientId)
    {
        var result = new CarritoGetDTO
        {
            CarritoID = cart?.CarritoID,
            ClienteID = clientId,
            FechaCreacion = cart?.FechaCreacion
        };
        var now = DateTime.UtcNow;
        foreach (var line in (cart?.Detalles ?? []).OrderBy(d => d.ProductoID))
        {
            var product = await store.ProductAsync(line.ProductoID);
            var active = product is { Activo: true, PrecioUnitario: > 0 } && line.Cantidad > 0;
            var price = active ? PromotionPricing.Price(product!.PrecioUnitario, PromotionPricing.Select(product, now)) : line.PrecioUnitario;
            result.Detalles.Add(new CarritoDetalleDTO
            {
                ProductoID = line.ProductoID,
                NombreProducto = product?.Nombre ?? string.Empty,
                Cantidad = line.Cantidad,
                PrecioUnitario = price,
                Subtotal = checked(price * line.Cantidad),
                ProductoActivo = active
            });
        }
        result.Total = result.Detalles.Sum(d => d.Subtotal);
        return result;
    }

    private int ClienteActual() => actor.IsCustomer && actor.UserId > 0 ? actor.UserId : throw new AccessDeniedException();
    private async Task ValidarClienteAsync(int id)
    {
        if (!await store.ActiveCustomerAsync(id))
            throw new AccessDeniedException();
    }
}