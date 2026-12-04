using Common.Utils;
using Common.DTOs;
using Business.Services.Usuarios;
using Business.Services.Productos;
using Business.Utils;
using Data.Repositories.Interfaces;
using Entities.Productos;
using Entities.Sucursales;
using Entities.Usuarios;
using Entities.Ventas;

namespace Business.Services.Ventas;

public sealed class CommerceOperations(ICommerceSession store, BranchAccess access)
{
    public async Task<Venta> ReadSaleAsync(int id)
    {
        var sale = await store.SaleAsync(id) ?? throw new KeyNotFoundException("La venta no existe.");
        access.Require(sale.SucursalID);
        return sale;
    }
    public async Task<Traslado> ReadTransferAsync(int id)
    {
        var transfer = await store.TransferAsync(id) ?? throw new KeyNotFoundException("El traslado no existe.");
        access.RequireEither(transfer.SucursalOrigenID, transfer.SucursalDestinoID);
        return transfer;
    }
    public Task CreateSaleAsync(VentaPostDTO dto) => CreateSaleDocumentAsync(dto);

    public async Task<Venta> CreateSaleDocumentAsync(VentaPostDTO dto)
    {
        Venta? result = null;
        await store.ExecuteAsync(async () =>
        {
        ArgumentNullException.ThrowIfNull(dto);
        access.Require(dto.SucursalID);
        
        if (dto.ClienteID <= 0 || !await store.ActiveCustomerAsync(dto.ClienteID))
            throw new ArgumentException("El cliente no existe o está inactivo.");
        
        await RequireActiveBranch(dto.SucursalID);
        
        if (dto.Detalles is null || dto.Detalles.Count == 0)
            throw new ArgumentException("La venta necesita detalles.");
        
        if (dto.Detalles.Any(d => d is null || d.ProductoID <= 0 || d.Cantidad <= 0) ||
            dto.Detalles.Select(d => d.ProductoID).Distinct().Count() != dto.Detalles.Count)
            throw new ArgumentException("Los detalles deben tener cantidades positivas y productos sin repetir.");
        
        var sale = new Venta
        {
            Serie = Guid.NewGuid().ToString("N")[..15],
            Fecha = Utc(dto.Fecha),
            ClienteID = dto.ClienteID,
            UsuarioID = access.UserId,
            SucursalID = dto.SucursalID,
            Estado = "PENDIENTE"
        };
        
        foreach (var line in dto.Detalles)
        {
            var detail = new DetalleVenta { ProductoID = line.ProductoID, Cantidad = line.Cantidad, Activo = true };
            sale.Detalles.Add(detail);
        }
        
        await RepriceAsync(sale);
        await store.AddSaleAsync(sale);
        
        sale.Serie = $"VTA-{sale.Fecha.Year}-{sale.VentaID:D6}";
        Log(sale, "Registro de Venta");
        result = sale;
        });
        return result!;
    }

    public Task UpdateSaleAsync(int id, VentaPutDTO request) => store.ExecuteAsync(async () =>
    {
        ArgumentNullException.ThrowIfNull(request);
        var sale = await ReadSaleAsync(id);
        var target = State(request.Estado, "PENDIENTE", "PAGADO", "CANCELADO");
        if (request.Detalles is not null)
        {
            var lines = DocumentPricingService.Validar(request.Detalles);
            if (sale.Estado != "PENDIENTE")
            {
                // Replaying an already completed payment must not edit or move stock a second time.
                var active = sale.Detalles.Where(d => d.Activo).ToArray();
                if (sale.Estado == target && active.Length == lines.Length &&
                    lines.All(l => active.Any(d => d.ProductoID == l.ProductoID && d.Cantidad == l.Cantidad))) return;
                throw new Common.Shared.ConflictException("Solo se pueden editar detalles de ventas pendientes.");
            }
            await RequireActiveBranch(sale.SucursalID);
            foreach (var detail in sale.Detalles) detail.Activo = false;
            foreach (var line in lines)
            {
                var detail = sale.Detalles.SingleOrDefault(d => d.ProductoID == line.ProductoID);
                if (detail is null)
                {
                    detail = new DetalleVenta { ProductoID = line.ProductoID };
                    sale.Detalles.Add(detail);
                }
                detail.Cantidad = line.Cantidad;
                detail.Activo = true;
            }
            await RepriceAsync(sale);
            Log(sale, "Actualización de detalles de Venta");
        }
        // CommerceSession joins nested operations to the same transaction and retries them together.
        await ChangeSaleStateAsync(id, target);
    });

    public Task ChangeSaleStateAsync(int id, string state) => store.ExecuteAsync(async () =>
    {
        var sale = await ReadSaleAsync(id);
        state = State(state, "PENDIENTE", "PAGADO", "CANCELADO");
        
        if (sale.Estado == state) 
            return;
        
        if (sale.Estado == "CANCELADO" || state == "PENDIENTE")
            throw new ArgumentException("La transición de estado de venta no está permitida.");
        
        var details = sale.Detalles.Where(d => d.Activo).ToList();
        
        if (state == "PAGADO")
        {
            await RequireActiveBranch(sale.SucursalID);
            
            if (details.Count == 0) throw new ArgumentException("No se puede pagar una venta sin detalles activos.");
            
            await RepriceAsync(sale);
            
            foreach (var detail in details.OrderBy(d => d.ProductoID))
                await ChangeStockAsync(detail.ProductoID, sale.SucursalID, -detail.Cantidad);
        }
        else if (sale.Estado == "PAGADO")
        {
            foreach (var detail in details.OrderBy(d => d.ProductoID))
                await ChangeStockAsync(detail.ProductoID, sale.SucursalID, detail.Cantidad);
        }
        
        sale.Estado = state;
        
        Log(sale, "Cambio de estado de Venta");
    });

    public Task AddLinesAsync(List<DetalleVentaPostDTO> lines) => store.ExecuteAsync(async () =>
    {
        if (lines is null 
            || lines.Count == 0 
            || lines.Any(l => l is null 
            || l.VentaID <= 0 
            || l.ProductoID <= 0
            || l.Cantidad <= 0))
            throw new ArgumentException("Los detalles no son válidos.");
        
        if (lines.GroupBy(l => (l.VentaID, l.ProductoID)).Any(g => g.Count() != 1))
            throw new ArgumentException("El lote contiene productos repetidos en la misma venta.");
        
        foreach (var group in lines.GroupBy(l => l.VentaID))
        {
            var sale = await EditableSale(group.Key);
            
            foreach (var line in group)
            {
                var detail = sale.Detalles.SingleOrDefault(d => d.ProductoID == line.ProductoID);
                if (detail is null) sale.Detalles.Add(new DetalleVenta
                { ProductoID = line.ProductoID, Cantidad = line.Cantidad, Activo = true });
                else { detail.Cantidad = line.Cantidad; detail.Activo = true; }
            }

            await RepriceAsync(sale);
            Log(sale, "Actualización de detalles de Venta");
        }
    });

    public Task EditLinesAsync(List<DetalleVentaDTO> lines) => store.ExecuteAsync(async () =>
    {
        if (lines is null 
            || lines.Count == 0 
            || lines.Any(l => l is null 
            || l.DetalleVentaID <= 0 
            || l.VentaID <= 0 
            || l.Cantidad <= 0) 
            || lines.Select(l => l.DetalleVentaID).Distinct().Count() != lines.Count)
            throw new ArgumentException("Cada detalle requiere un identificador único, venta y cantidad positivos.");
        
        foreach (var group in lines.GroupBy(l => l.VentaID))
        {
            var sale = await EditableSale(group.Key);
            foreach (var line in group)
            {
                var stored = sale.Detalles.SingleOrDefault(d => d.DetalleVentaID == line.DetalleVentaID)
                    ?? throw new KeyNotFoundException("El detalle no pertenece a la venta.");
            
                if (!stored.Activo)
                    throw new ArgumentException("El detalle está inactivo.");
                
                stored.Cantidad = line.Cantidad;
            }

            await RepriceAsync(sale);
            Log(sale, "Actualización de detalles de Venta");
        }
    });

    public Task SetLinesActiveAsync(IEnumerable<int> ids, bool active) => store.ExecuteAsync(async () =>
    {
        var keys = ids?.Distinct().ToArray() ?? [];
        
        if (keys.Length == 0 || keys.Any(id => id <= 0)) 
            throw new ArgumentException("IDs de detalle inválidos.");
        
        var sales = new Dictionary<int, Venta>();
        
        foreach (var id in keys)
        {
            var line = await store.SaleLineAsync(id) ?? throw new KeyNotFoundException("El detalle no existe.");
            
            if (!sales.TryGetValue(line.VentaID, out var sale))
                sales[line.VentaID] = sale = await EditableSale(line.VentaID);
            
            sale.Detalles.Single(l => l.DetalleVentaID == id).Activo = active;
        }

        foreach (var sale in sales.Values) { 
            await RepriceAsync(sale); Log(sale, "Actualización de detalles de Venta"); 
        }
    });

    private async Task<Venta> EditableSale(int id)
    {
        var sale = await ReadSaleAsync(id);
        if (sale.Estado != "PENDIENTE") throw new ArgumentException("Solo se pueden editar ventas pendientes.");
        return sale;
    }

    private async Task RepriceAsync(Venta sale)
    {
        decimal total = 0;
        
        foreach (var line in sale.Detalles.Where(l => l.Activo))
        {
            if (line.Cantidad <= 0) 
                throw new ArgumentException("La cantidad debe ser positiva.");
            
            var product = await store.ProductAsync(line.ProductoID)
                ?? throw new KeyNotFoundException("El producto no existe.");
            
            if (!product.Activo) 
                throw new ArgumentException("El producto está inactivo.");
            
            var inventory = await store.InventoryAsync(line.ProductoID, sale.SucursalID);
            
            if (inventory is not { Activo: true }) 
                throw new ArgumentException("El inventario no existe o está inactivo.");
            
            var promotion = PromotionPricing.Select(product, DateTime.UtcNow);
            
            line.PrecioOriginal = product.PrecioUnitario;
            line.PrecioUnitario = PromotionPricing.Price(product.PrecioUnitario, promotion);
            line.PromocionID = promotion?.PromocionID;
            line.Subtotal = checked(line.PrecioUnitario * line.Cantidad);
            total = checked(total + line.Subtotal);
        }

        sale.Total = total;
    }

    public Task CreateTransferAsync(TrasladoDTO dto) => store.ExecuteAsync(async () =>
    {
        ArgumentNullException.ThrowIfNull(dto);
        access.Require(dto.SucursalOrigenID);

        if (dto.SucursalOrigenID == dto.SucursalDestinoID) 
            throw new ArgumentException("Origen y destino deben ser diferentes.");
        
        await RequireActiveBranch(dto.SucursalOrigenID);
        await RequireActiveBranch(dto.SucursalDestinoID);
        
        if (dto.Detalles is null 
            || dto.Detalles.Count == 0 
            || dto.Detalles.Any(d => d is null 
            || d.ProductoID <= 0 || d.Cantidad <= 0) 
            || dto.Detalles.Select(d => d.ProductoID).Distinct().Count() != dto.Detalles.Count)
            throw new ArgumentException("Los detalles de traslado deben ser positivos y sin productos repetidos.");
        
        foreach (var line in dto.Detalles)
            if (await store.ProductAsync(line.ProductoID) is not { Activo: true })
                throw new ArgumentException("El producto no existe o está inactivo.");

        var transfer = new Traslado
        {
            Serie = Guid.NewGuid().ToString("N")[..15],
            FechaSolicitud = Utc(dto.FechaSolicitud),
            Estado = "SOLICITADO",
            SucursalOrigenID = dto.SucursalOrigenID,
            SucursalDestinoID = dto.SucursalDestinoID,
            UsuarioID = access.UserId,
            Detalles = dto.Detalles.Select(d => new DetalleTraslado
            { ProductoID = d.ProductoID, Cantidad = d.Cantidad, Activo = true }).ToList()
        };

        await store.AddTransferAsync(transfer);
        transfer.Serie = $"TRSLD-{transfer.FechaSolicitud.Year}-{transfer.TrasladoID:D6}";
    });

    public Task ChangeTransferStateAsync(int id, string state, DateTime? receipt = null, DateTime? sent = null)
        => store.ExecuteAsync(async () =>
    {
        var transfer = await ReadTransferAsync(id);
        
        state = State(state, "SOLICITADO", "ENVIADO", "RECIBIDO", "ANULADO");
        access.Require(state == "RECIBIDO" ? transfer.SucursalDestinoID : transfer.SucursalOrigenID);
        
        if (transfer.Estado == state) 
            return;
        
        if (transfer.Estado is "ANULADO" or "RECIBIDO" 
            || state == "SOLICITADO" 
            || state == "RECIBIDO" && transfer.Estado != "ENVIADO" 
            || state == "ENVIADO" && transfer.Estado != "SOLICITADO")
            throw new ArgumentException("La transición de traslado no está permitida.");
        
        var details = transfer.Detalles
            .Where(d => d.Activo).OrderBy(d => d.ProductoID).ToList();
        
        if (details.Count == 0 || details.Any(d => d.Cantidad <= 0))
            throw new ArgumentException("Detalles de traslado inválidos.");
        
        if (state == "ENVIADO")
        {
            await RequireActiveBranch(transfer.SucursalOrigenID);
            await RequireActiveBranch(transfer.SucursalDestinoID);

            transfer.FechaEnvio = Utc(sent ?? DateTime.UtcNow);
            
            if (transfer.FechaEnvio < transfer.FechaSolicitud) 
                throw new ArgumentException("El envío no puede preceder a la solicitud.");
            
            foreach (var detail in details)
            {
                if (await store.ProductAsync(detail.ProductoID) is not { Activo: true }) 
                    throw new ArgumentException("Producto inactivo.");
                
                await ChangeStockAsync(detail.ProductoID, transfer.SucursalOrigenID, -detail.Cantidad);
            }
        }
        else if (state == "RECIBIDO")
        {
            await RequireActiveBranch(transfer.SucursalDestinoID);
            
            transfer.FechaRecepcion = Utc(receipt ?? DateTime.UtcNow);
            
            if (transfer.FechaRecepcion < transfer.FechaEnvio) 
                throw new ArgumentException("La recepción no puede preceder al envío.");
            
            foreach (var detail in details)
                await ChangeStockAsync(detail.ProductoID, transfer.SucursalDestinoID, detail.Cantidad);
        }
        else if (transfer.Estado == "ENVIADO")
        {
            foreach (var detail in details)
                await ChangeStockAsync(detail.ProductoID, transfer.SucursalOrigenID, detail.Cantidad);
        }
        transfer.Estado = state;
    });

    public Task SetReceiptDateAsync(int id, DateTime date) => store.ExecuteAsync(async () =>
    {
        var transfer = await ReadTransferAsync(id);
        access.Require(transfer.SucursalDestinoID);

        if (transfer.Estado != "RECIBIDO") 
            throw new ArgumentException("El traslado aún no está recibido.");
        
        date = Utc(date);
        
        if (date < transfer.FechaEnvio) 
            throw new ArgumentException("La recepción no puede preceder al envío.");
        
        transfer.FechaRecepcion = date;
    });

    private async Task ChangeStockAsync(int productId, int branchId, int delta)
    {
        var inventory = await store.InventoryAsync(productId, branchId);
        
        if (inventory is null)
        {
            if (delta < 0)
                throw new ArgumentException("No existe inventario de origen.");
            
            inventory = new Inventario { ProductoID = productId, SucursalID = branchId, Activo = true };
            store.AddInventory(inventory);
        }

        if (delta < 0 && (!inventory.Activo || inventory.Stock < -(long)delta))
            throw new ArgumentException("Inventario inactivo o stock insuficiente.");
        
        inventory.Stock = checked(inventory.Stock + delta);
    }

    private async Task RequireActiveBranch(int id)
    {
        if (id <= 0 || !await store.ActiveBranchAsync(id)) throw new ArgumentException("La sucursal no existe o está inactiva.");
    }

    private void Log(Venta sale, string action) => store.AddLog(new Log
    {
        Fecha = DateTime.UtcNow,
        Accion = action,
        UsuarioID = access.UserId,
        SucursalID = sale.SucursalID,
        VentaID = sale.VentaID,
        Observacion = $"Venta {sale.Serie}; estado {sale.Estado}; total Q{sale.Total}."
    });

    private static string State(string value, params string[] allowed)
    {
        value = value?.Trim().ToUpperInvariant() ?? "";
        
        if (!allowed.Contains(value)) 
            throw new ArgumentException("Estado inválido.");
        
        return value;
    }
    private static DateTime Utc(DateTime value)
    {
        if (value == default)
            return DateTime.UtcNow;

        value = value.Kind == DateTimeKind.Unspecified 
            ? DateTime.SpecifyKind(value, DateTimeKind.Utc) 
            : value.ToUniversalTime();
        
        if (value > DateTime.UtcNow.AddMinutes(1)) 
            throw new ArgumentException("La fecha no puede ser futura.");
        
        return value;
    }
}
