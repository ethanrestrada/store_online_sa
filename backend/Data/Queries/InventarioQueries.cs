using Common.DTOs;
using Data.Repositories.Interfaces.Productos;
using Data.Repositories.Interfaces.Queries;
using Microsoft.EntityFrameworkCore;

namespace Data.Queries;

public sealed class InventarioQueries(IInventarioRepository repository) : IInventarioQueries
{

    public IEnumerable<InventarioSucursalDTO> ObtenerInventariosPorSucursal(int branchId)
    {
        return repository.ObtenerInventariosPorSucursal(branchId).Where(i => i.Activo)
            .Select(i => new InventarioSucursalDTO { InventarioID = i.InventarioID, ProductoID = i.ProductoID, ProductoNombre = i.Producto.Nombre, Stock = i.Stock }).ToArray();

    }

    public async Task<IEnumerable<InventarioStockDTO>> ObtenerStockPorProductosYSucursalAsync(IEnumerable<int> ids, int branchId)
    {
        var keys = ids?.Distinct().ToArray() ?? [];
        
        if (keys.Length == 0 || keys.Any(id => id <= 0)) 
            throw new ArgumentException("Productos inválidos.");
        
        return await repository.ObtenerQuery()
            .Where(i => i.Activo && i.SucursalID == branchId && keys.Contains(i.ProductoID))
            .Select(i => new InventarioStockDTO { ProductoID = i.ProductoID, Stock = i.Stock })
            .ToArrayAsync();

    }
}
