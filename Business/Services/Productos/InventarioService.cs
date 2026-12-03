using Data.Repositories.Interfaces.Queries;
using Common.DTOs;
using Business.Interfaces.Productos;
using Business.Services.Usuarios;
using Data.Repositories.Interfaces;
using Data.Repositories.Interfaces.Productos;
using Entities.Productos;

namespace Business.Services.Productos;

public sealed class InventarioService(IInventarioRepository repository, ICommerceSession store, BranchAccess access, IInventarioQueries queries) : IInventarioService
{
    private readonly IInventarioQueries _queries = queries;
    public Task AgregarAsync(List<InventarioPostDTO> items) => store.ExecuteAsync(async () =>
    {
        if (items is null 
            || items.Count == 0 
            || items.Any(i => i is null 
            || i.ProductoID <= 0 
            || i.Stock < 0) 
            || items.GroupBy(i => (i.ProductoID, i.SucursalID)).Any(g => g.Count() > 1))
            throw new ArgumentException("Inventarios inválidos o repetidos.");
        
        var additions = new List<Inventario>();
        
        foreach (var item in items)
        {
            access.Require(item.SucursalID);

            if (!await store.ActiveBranchAsync(item.SucursalID) || await store.ProductAsync(item.ProductoID) is not { Activo: true })
                throw new ArgumentException("Producto o sucursal inexistentes o inactivos.");
            
            var existing = await repository.ObtenerPorProductoYSucursalAsync(item.ProductoID, item.SucursalID);
            
            if (existing is null) 
                additions.Add(new Inventario { ProductoID = item.ProductoID, SucursalID = item.SucursalID, Stock = item.Stock, Activo = true });
            else existing.Stock = item.Stock;
        }
        
        if (additions.Count > 0) 
            await repository.AgregarAsync(additions);
    });

    public Task ActualizarAsync(List<InventarioPutDTO> items) => store.ExecuteAsync(async () =>
    {
        if (items is null 
            || items.Count == 0 
            || items.Any(i => i is null 
            || i.InventarioID <= 0 
            || i.Stock < 0) 
            || items.Select(i => i.InventarioID).Distinct().Count() != items.Count)
            throw new ArgumentException("Inventarios inválidos o repetidos.");
        
        foreach (var item in items)
        {
            var existing = await repository.ObtenerPorIdAsync(item.InventarioID) ?? throw new KeyNotFoundException("El inventario no existe.");
            access.Require(existing.SucursalID);
            existing.Stock = item.Stock;
        }
    });

    public Task ActivarAsync(int id) => SetActive(id, true);
    public Task DesactivarAsync(int id) => SetActive(id, false);
    
    private Task SetActive(int id, bool active) => store.ExecuteAsync(async () =>
    {
        var inventory = await repository.ObtenerPorIdAsync(id) ?? throw new KeyNotFoundException("El inventario no existe.");
        access.Require(inventory.SucursalID);
        inventory.Activo = active;
    });
    
    public async Task<IEnumerable<InventarioDTO>> ObtenerInventariosPorProducto(int productId)
    {
        _ = access.UserId;
        var items = await repository.ObtenerInventariosPorProducto(productId);
        return items.Where(i => access.IsAdministrator || i.SucursalID == access.Resolve(null)).Select(i => new InventarioDTO
        { InventarioID = i.InventarioID, SucursalID = i.SucursalID, SucursalNombre = i.Sucursal.Nombre, Stock = i.Stock }).ToArray();
    }
    
    public IEnumerable<InventarioSucursalDTO> ObtenerInventariosPorSucursal(int branchId)
    {
        access.Require(branchId);
        return _queries.ObtenerInventariosPorSucursal(branchId);
    }
    
    public async Task<InventarioPutDTO?> ObtenerPorProductoYSucursalAsync(int productId, int branchId)
    {
        access.Require(branchId);
        var inventory = await repository.ObtenerPorProductoYSucursalAsync(productId, branchId);
        return inventory is null ? null : new InventarioPutDTO { InventarioID = inventory.InventarioID, Stock = inventory.Stock };
    }

    public async Task<IEnumerable<InventarioStockDTO>> ObtenerStockPorProductosYSucursalAsync(IEnumerable<int> ids, int branchId)
    {
        access.Require(branchId);
        return await _queries.ObtenerStockPorProductosYSucursalAsync(ids, branchId);
    }
    
    public Task ReducirStockAsync(int branchId, List<(int productoId, int cantidad)> items) => Move(branchId, items, -1);
    public Task AumentarStockAsync(int branchId, List<(int productoId, int cantidad)> items) => Move(branchId, items, 1);
    
    private Task Move(int branchId, List<(int productoId, int cantidad)> items, int direction) => store.ExecuteAsync(async () =>
    {
        access.Require(branchId);
        if (items is null || items.Count == 0 || items.Any(i => i.productoId <= 0 || i.cantidad <= 0))
            throw new ArgumentException("Cantidades inválidas.");
        foreach (var group in items.GroupBy(i => i.productoId).OrderBy(g => g.Key))
        {
            var quantity = group.Sum(i => i.cantidad);
            var inventory = await repository.ObtenerPorProductoYSucursalAsync(group.Key, branchId)
                ?? throw new KeyNotFoundException("El inventario no existe.");
            if (!inventory.Activo || direction < 0 && inventory.Stock < quantity) throw new ArgumentException("Stock insuficiente o inactivo.");
            inventory.Stock = checked(inventory.Stock + direction * quantity);
        }
    });
}
