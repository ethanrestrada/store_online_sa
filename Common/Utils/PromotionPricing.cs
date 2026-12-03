using Entities.Productos;
namespace Common.Utils;

public static class PromotionPricing
{
    public static void Validate(string type, decimal value, DateTime start, DateTime end)
    {
        if (type is not ("PORCENTAJE" or "FIJO") || value <= 0 || type == "PORCENTAJE" && value > 100)
            throw new ArgumentException("Tipo o valor de descuento inválido.");
        
        if (start == default || end == default || end < start)
            throw new ArgumentException("El período de la promoción no es válido.");
    }

    public static Promocion? Select(Producto product, DateTime now) => product.PromocionProductos
        .Where(p => p.Activo 
            && p.Promocion.Activo 
            && p.Promocion.FechaInicio <= now 
            && p.Promocion.FechaFin >= now 
            && p.Promocion.FechaFin >= p.Promocion.FechaInicio 
            && p.Promocion.ValorDescuento > 0 
            && (p.Promocion.TipoDescuento == "FIJO" 
                || p.Promocion.TipoDescuento == "PORCENTAJE" 
                && p.Promocion.ValorDescuento <= 100))
        .OrderByDescending(p => p.PromocionID)
        .Select(p => p.Promocion)
        .FirstOrDefault();
   
    public static decimal Price(decimal original, Promocion? promotion)
    {
        if (original <= 0) 
            throw new ArgumentException("El precio de catálogo debe ser positivo.");
        
        var discount = promotion is null 
            ? 0 
            : promotion.TipoDescuento == "PORCENTAJE"
                ? original * promotion.ValorDescuento / 100m 
                : promotion.ValorDescuento;
        
        return decimal.Round(Math.Max(0, original - discount), 2, MidpointRounding.AwayFromZero);
    }
}
