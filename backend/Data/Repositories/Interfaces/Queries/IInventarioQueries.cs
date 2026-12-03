using Common.DTOs;
using Common.Shared;
using Common.Utils;
using Entities.Productos;
using Entities.Usuarios;
using Entities.Sucursales;
using Entities.Ventas;
using Data.Repositories.Interfaces.Productos;
using Data.Repositories.Interfaces.Usuarios;
using Data.Repositories.Interfaces.Sucursales;
using Data.Repositories.Interfaces.Ventas;
using Data.Repositories.Interfaces.Queries;

namespace Data.Repositories.Interfaces.Queries;

public interface IInventarioQueries
{
    IEnumerable<InventarioSucursalDTO> ObtenerInventariosPorSucursal(int branchId);
    Task<IEnumerable<InventarioStockDTO>> ObtenerStockPorProductosYSucursalAsync(IEnumerable<int> ids, int branchId);
}
