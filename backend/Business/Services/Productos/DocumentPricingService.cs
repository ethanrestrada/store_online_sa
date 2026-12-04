using Common.DTOs;
using Common.Shared;
using Common.Utils;
using Data.Repositories.Interfaces;

namespace Business.Services.Productos;

public sealed record ProductoCalculado(int ProductoID, string Nombre, int Cantidad,
    decimal PrecioUnitario, decimal Subtotal, bool ExistenciaDisponible);

public sealed class DocumentPricingService(ICommerceSession store)
{
    public static ProductoCantidadDTO[] Validar(IEnumerable<ProductoCantidadDTO>? lines, bool allowEmpty = false)
    {
        var items = lines?.ToArray() ?? throw new ArgumentException("Debe indicar los productos.");
        if ((!allowEmpty && items.Length == 0) || items.Length > 100 ||
            items.Any(p => p is null || p.ProductoID <= 0 || p.Cantidad <= 0) ||
            items.Select(p => p.ProductoID).Distinct().Count() != items.Length)
            throw new ArgumentException("Indique hasta 100 productos distintos con identificadores y cantidades positivos.");
        return items;
    }

    public async Task<ProductoCalculado[]> CalcularAsync(IEnumerable<ProductoCantidadDTO>? lines, int? branchId = null,
        bool allowEmpty = false)
    {
        var items = Validar(lines, allowEmpty);
        if (branchId.HasValue && (branchId <= 0 || !await store.ActiveBranchAsync(branchId.Value)))
            throw new ArgumentException("La sucursal no existe o está inactiva.");
        var now = DateTime.UtcNow;
        var result = new List<ProductoCalculado>();
        foreach (var item in items)
        {
            var product = await store.ProductAsync(item.ProductoID)
                ?? throw new KeyNotFoundException("Uno de los productos no existe.");
            if (!product.Activo)
                throw new ConflictException("No se pueden incluir productos inactivos.");
            var price = PromotionPricing.Price(product.PrecioUnitario, PromotionPricing.Select(product, now));
            var inventory = branchId.HasValue ? await store.InventoryAsync(item.ProductoID, branchId.Value) : null;
            result.Add(new ProductoCalculado(item.ProductoID, product.Nombre, item.Cantidad, price,
                checked(price * item.Cantidad), inventory is { Activo: true } && inventory.Stock >= item.Cantidad));
        }
        return result.ToArray();
    }
}