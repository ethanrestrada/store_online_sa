using Common.DTOs;
using Common.Utils;
using Microsoft.EntityFrameworkCore;

namespace Data.Queries;

public sealed class TiendaQueries(AppDbContext db)
{
    public async Task<object> SucursalesAsync() => await db.Sucursales.AsNoTracking().Where(s => s.Activo)
        .OrderBy(s => s.Nombre).Select(s => new { s.SucursalID, s.Nombre }).ToArrayAsync();

    public async Task<SucursalDisponibilidadDTO[]> DisponibilidadAsync(int productoId)
    {
        if (productoId <= 0)
            throw new ArgumentException("Producto inválido.");
        return await db.Inventarios.AsNoTracking().Where(i => i.ProductoID == productoId && i.Producto.Activo &&
            i.Sucursal.Activo && i.Activo && i.Stock > 0)
            .OrderBy(i => i.SucursalID).Select(i => new SucursalDisponibilidadDTO(i.SucursalID, i.Sucursal.Nombre, i.Stock)).ToArrayAsync();
    }

    private async Task ValidarSucursal(int id)
    {
        if (id <= 0 || !await db.Sucursales.AnyAsync(s => s.SucursalID == id && s.Activo))
            throw new ArgumentException("La sucursal no existe o está inactiva.");
    }

    public async Task<DisponibilidadTiendaDTO[]> StockAsync(int sucursalId, int[]? ids)
    {
        await ValidarSucursal(sucursalId);
        if (ids is null || ids.Length > 100 || ids.Any(id => id <= 0))
            throw new ArgumentException("Indique hasta 100 productos válidos.");
        var products = await db.Productos.AsNoTracking().Where(p => ids.Contains(p.ProductoID) && p.Activo)
            .Include(p => p.Inventarios.Where(i => i.SucursalID == sucursalId && i.Activo))
            .Include(p => p.PromocionProductos).ThenInclude(p => p.Promocion).ToArrayAsync();
        return ids.Distinct().Select(id =>
        {
            var product = products.SingleOrDefault(p => p.ProductoID == id);
            return new DisponibilidadTiendaDTO(id, product?.Inventarios.SingleOrDefault()?.Stock ?? 0,
                product is null ? 0 : PromotionPricing.Price(product.PrecioUnitario, PromotionPricing.Select(product, DateTime.UtcNow)));
        }).ToArray();
    }

    public async Task<ProductoConPromocionDTO[]> BuscarAsync(int sucursalId, string? busqueda)
    {
        await ValidarSucursal(sucursalId);
        if (busqueda?.Length > 100)
            throw new ArgumentException("Búsqueda demasiado larga.");
        var query = db.Productos.AsNoTracking().Where(p => p.Activo);
        if (!string.IsNullOrWhiteSpace(busqueda))
            query = query.Where(p => p.Nombre.ToLower().Contains(busqueda.ToLower()));
        var products = await query.OrderBy(p => p.ProductoID).Take(50)
            .Include(p => p.Inventarios.Where(i => i.SucursalID == sucursalId && i.Activo))
            .Include(p => p.PromocionProductos).ThenInclude(p => p.Promocion).ToArrayAsync();
        return products.Select(p =>
        {
            var promotion = PromotionPricing.Select(p, DateTime.UtcNow);
            return new ProductoConPromocionDTO
            {
                ProductoID = p.ProductoID,
                Nombre = p.Nombre,
                PrecioOriginal = p.PrecioUnitario,
                Stock = p.Inventarios.SingleOrDefault()?.Stock ?? 0,
                Promocion = promotion is null ? null : new PromocionAplicadaDTO
                {
                    PromocionID = promotion.PromocionID,
                    PrecioFinal = PromotionPricing.Price(p.PrecioUnitario, promotion),
                    TipoDescuento = promotion.TipoDescuento,
                    ValorDescuento = promotion.ValorDescuento
                }
            };
        }).ToArray();
    }
}