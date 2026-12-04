using Business.Interfaces.Cotizaciones;
using Business.Interfaces.Usuarios;
using Business.Services.Productos;
using Business.Services.Usuarios;
using Business.Shared;
using Common.DTOs;
using Common.Shared;
using Data.Repositories.Interfaces;
using Data.Repositories.Interfaces.Carritos;
using Data.Repositories.Interfaces.Cotizaciones;
using Entities.Cotizaciones;
using Entities.Usuarios;

namespace Business.Services.Cotizaciones;

public sealed class CotizacionService(ICotizacionRepository repository, ICarritoRepository carts,
    ICommerceSession store, ICurrentActor actor, BranchAccess access, DocumentPricingService pricing) : ICotizacionService
{
    private static readonly string[] Estados = ["BORRADOR", "EMITIDA", "ACEPTADA", "RECHAZADA", "ANULADA"];

    public Task<CotizacionGetDTO> AgregarAsync(CotizacionPostDTO request)
    {
        ArgumentNullException.ThrowIfNull(request);
        return CrearAsync(request, desdeCarrito: false);
    }

    public Task<CotizacionGetDTO> AgregarDesdeCarritoAsync(int sucursalId)
    {
        if (!actor.IsCustomer) throw new AccessDeniedException();
        return CrearAsync(new CotizacionPostDTO { SucursalID = sucursalId }, desdeCarrito: true);
    }

    private async Task<CotizacionGetDTO> CrearAsync(CotizacionPostDTO request, bool desdeCarrito)
    {
        ValidarActor();
        var clientId = ClienteDeSolicitud(request.ClienteID);

        if (actor.IsEmployee) 
            access.Require(request.SucursalID);
        
        CotizacionGetDTO? result = null;
        
        await store.ExecuteAsync(async () =>
        {
            await ValidarClienteAsync(clientId);
            IEnumerable<ProductoCantidadDTO> items = request.Detalles;
            
            if (desdeCarrito)
            {
                var cart = await carts.ObtenerPorCliente(clientId);
                
                if (cart is null || cart.Detalles.Count == 0)
                    throw new ConflictException("El carrito está vacío.");
                
                items = cart.Detalles.Select(d => new ProductoCantidadDTO { ProductoID = d.ProductoID, Cantidad = d.Cantidad });
            }

            var lines = await pricing.CalcularAsync(items, request.SucursalID);
            
            var quote = new Cotizacion
            {
                ClienteID = clientId, SucursalID = request.SucursalID, Fecha = DateTime.UtcNow, Estado = "BORRADOR"
            };

            AplicarPrecios(quote, lines);
            
            await repository.AgregarAsync(quote);
            
            RegistrarLog(quote, "Registro de Cotización");
            result = await DescribirAsync(quote);
        });
        
        return result!;
    }

    public async Task<CotizacionGetDTO> ObtenerPorIdAsync(int id)
    {
        var quote = await ObtenerAutorizadaAsync(id);
        return await DescribirAsync(quote);
    }

    public Task<PagedResult<CotizacionListadoDTO>> ObtenerTodasAsync(int? clienteId, int? sucursalId,
        string? estado, int pageNumber, int pageSize, DocumentoFiltrosDTO? filtros = null)
    {
        ValidarActor();
        
        Pagination.Validate(pageNumber, pageSize);
        filtros?.Validar();
        
        if (clienteId is <= 0 || sucursalId is <= 0) 
            throw new ArgumentException("Cliente y sucursal deben ser positivos.");
        
        if (actor.IsCustomer)
        {
            if (clienteId.HasValue && clienteId.Value != actor.UserId) throw new AccessDeniedException();
            clienteId = actor.UserId;
        }
        else if (!actor.IsAdministrator || sucursalId.HasValue)
            sucursalId = access.Resolve(sucursalId);
        
        var normalized = string.IsNullOrWhiteSpace(estado) ? null : EstadoValido(estado);
        
        return repository.ObtenerPaginadasAsync(clienteId, sucursalId, normalized, pageNumber, pageSize, filtros);
    }

    public async Task<CotizacionGetDTO> ActualizarAsync(int id, CotizacionPutDTO request)
    {
        ArgumentNullException.ThrowIfNull(request);
        CotizacionGetDTO? result = null;

        await store.ExecuteAsync(async () =>
        {
            var quote = await ObtenerAutorizadaAsync(id);
            if (quote.Estado != "BORRADOR") throw new ConflictException("Solo se pueden editar cotizaciones en borrador.");
            await ValidarClienteAsync(quote.ClienteID);
            AplicarPrecios(quote, await pricing.CalcularAsync(request.Detalles, quote.SucursalID));
            await repository.ActualizarAsync(quote);
            RegistrarLog(quote, "Actualización de Cotización");
            result = await DescribirAsync(quote);
        });

        return result!;
    }

    public async Task<CotizacionGetDTO> CambiarEstadoAsync(int id, string estado)
    {
        var target = EstadoValido(estado);
        CotizacionGetDTO? result = null;
        await store.ExecuteAsync(async () =>
        {
            var quote = await ObtenerAutorizadaAsync(id);
            
            if (target == "EMITIDA" && !actor.IsEmployee) 
                throw new AccessDeniedException();
            
            if (quote.Estado == target)
            {
                result = await DescribirAsync(quote);
                return;
            }
            
            var permitted = (quote.Estado == "BORRADOR" && target is "EMITIDA" or "ANULADA") ||
                (quote.Estado == "EMITIDA" && target is "ACEPTADA" or "RECHAZADA" or "ANULADA");
            
            if (!permitted) 
                throw new ConflictException("La transición de cotización no está permitida.");
            
            if (target == "EMITIDA")
            {
                await ValidarClienteAsync(quote.ClienteID);
                var items = quote.Detalles.Select(d => new ProductoCantidadDTO { ProductoID = d.ProductoID, Cantidad = d.Cantidad });
                AplicarPrecios(quote, await pricing.CalcularAsync(items, quote.SucursalID));
            }
            
            if (target == "ACEPTADA" && !await store.ActiveBranchAsync(quote.SucursalID))
                throw new ConflictException("La sucursal de la cotización está inactiva.");
            
            quote.Estado = target;
            await repository.ActualizarAsync(quote);
            
            RegistrarLog(quote, "Cambio de estado de Cotización");
            result = await DescribirAsync(quote);
        });
        
        return result!;
    }

    private async Task<Cotizacion> ObtenerAutorizadaAsync(int id)
    {
        ValidarActor();
        if (id <= 0) 
            throw new ArgumentException("El identificador de cotización debe ser positivo.");
        
        var quote = await repository.ObtenerPorIdAsync(id) 
            ?? throw new KeyNotFoundException("La cotización no existe.");
        
        if (actor.IsCustomer)
        {
            if (quote.ClienteID != actor.UserId) throw new AccessDeniedException();
        }
        else access.Require(quote.SucursalID);
        
        return quote;
    }

    private int ClienteDeSolicitud(int? id)
    {
        if (actor.IsCustomer)
        {
            if (id.HasValue && id.Value != actor.UserId) 
                throw new AccessDeniedException();
            
            return actor.UserId;
        }

        if (id is not > 0) 
            throw new ArgumentException("El empleado debe indicar un cliente válido.");
        
        return id.Value;
    }

    private void ValidarActor()
    {
        if (actor.UserId <= 0 || !actor.IsEmployee && !actor.IsCustomer) 
            throw new AccessDeniedException();
    }

    private async Task ValidarClienteAsync(int id)
    {
        if (!await store.ActiveCustomerAsync(id)) 
            throw new ArgumentException("El cliente no existe o está inactivo.");
    }

    private static string EstadoValido(string value)
    {
        var state = value?.Trim().ToUpperInvariant() ?? string.Empty;
        
        if (!Estados.Contains(state)) 
            throw new ArgumentException("Estado de cotización inválido.");
        
        return state;
    }

    private static void AplicarPrecios(Cotizacion quote, ProductoCalculado[] lines)
    {
        quote.Detalles = lines.Select(p => new DetalleCotizacion
        {
            ProductoID = p.ProductoID, Cantidad = p.Cantidad, PrecioUnitario = p.PrecioUnitario,
            Subtotal = p.Subtotal, ExistenciaDisponible = p.ExistenciaDisponible
        }).ToList();

        quote.TotalEstimado = lines.Sum(p => p.Subtotal);
    }

    private async Task<CotizacionGetDTO> DescribirAsync(Cotizacion quote)
    {
        var result = new CotizacionGetDTO
        {
            CotizacionID = quote.CotizacionID,
            ClienteID = quote.ClienteID, 
            SucursalID = quote.SucursalID,
            Fecha = quote.Fecha,
            Estado = quote.Estado, 
            TotalEstimado = quote.TotalEstimado
        };

        foreach (var line in quote.Detalles.OrderBy(d => d.ProductoID))
        {
            var product = await store.ProductAsync(line.ProductoID);
            
            result.Detalles.Add(new CotizacionDetalleDTO
            {
                ProductoID = line.ProductoID, NombreProducto = product?.Nombre ?? string.Empty,
                Cantidad = line.Cantidad, PrecioUnitario = line.PrecioUnitario,
                Subtotal = line.Subtotal, ExistenciaDisponible = line.ExistenciaDisponible
            });
        }

        return result;
    }

    private void RegistrarLog(Cotizacion quote, string action)
    {
        if (actor.IsEmployee) store.AddLog(new Log
        {
            Fecha = DateTime.UtcNow,
            Accion = action, 
            UsuarioID = access.UserId,
            SucursalID = quote.SucursalID,
            Observacion = $"Cotización {quote.CotizacionID}; estado {quote.Estado}."
        });
    }
}
