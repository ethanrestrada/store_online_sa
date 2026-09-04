using Microsoft.EntityFrameworkCore;
using Business.Shared;
using Business.DTOs;
using Entities.Productos;
using Data.Repositories.Interfaces.Productos;
using Business.Interfaces.Productos;

namespace Business.Services.Productos
{
    public class InventarioService : IInventarioService
    {
        private readonly IInventarioRepository _repository;

        public InventarioService(IInventarioRepository repository)
        {
            _repository = repository;
        }

        public async Task AgregarAsync(List<InventarioPostDTO> inventariosDto)
        {
            ArgumentNullException.ThrowIfNull(inventariosDto);

            var inventariosParaAgregar = new List<Inventario>();

            if (inventariosDto == null || inventariosDto.Count == 0)
                throw new ArgumentException("No hay inventarios para agregar.");

            try
            {
                foreach (var dto in inventariosDto)
                {
                    if (dto.ProductoID <= 0)
                        throw new ArgumentException("El ID del Producto debe ser un número entero positivo.");

                    if (dto.SucursalID <= 0)
                        throw new ArgumentException("El ID de la Sucursal debe ser un número entero positivo.");

                    if (dto.Stock < 0)
                        throw new ArgumentException("El stock no puede ser negativo.");

                    var inventarioExistente = await _repository.ObtenerPorProductoYSucursalAsync(dto.ProductoID, dto.SucursalID);

                    if (inventarioExistente is not null)
                    {
                        inventarioExistente.Stock = dto.Stock;
                        await _repository.ActualizarAsync(inventarioExistente);
                        continue;
                    }

                    inventariosParaAgregar.Add(new Inventario
                    {
                        ProductoID = dto.ProductoID,
                        SucursalID = dto.SucursalID,
                        Stock = dto.Stock,
                        Activo = true
                    });
                }

                if (inventariosParaAgregar.Count > 0)
                    await _repository.AgregarAsync(inventariosParaAgregar);
            }
            catch (ArgumentException ex)
            {
                throw new ArgumentException(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Error inesperado al agregar los Inventarios.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Ocurrió un error interno al agregar los Inventarios.", ex);
            }
        }

        public async Task ActualizarAsync(List<InventarioPutDTO> inventariosDTO)
        {
            try
            {
                if (inventariosDTO == null || inventariosDTO.Count == 0)
                    throw new ArgumentException("No hay inventarios para actualizar.");

                foreach (var i in inventariosDTO)
                {
                    if (i.InventarioID <= 0)
                        throw new ArgumentException("El ID del Inventario debe ser positivo.");
                    if (i.Stock < 0)
                        throw new ArgumentException("El Stock no puede ser negativo.");
                }

                var inventarios = inventariosDTO.Select(dto => new Inventario
                {
                    InventarioID = dto.InventarioID,
                    Stock = dto.Stock
                });

                await _repository.ActualizarAsync(inventarios);
            }
            catch (KeyNotFoundException ex)
            {
                throw new KeyNotFoundException(ex.Message);
            }
            catch (ArgumentException ex)
            {
                throw new ArgumentException(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Error inesperado al actualizar los Inventarios.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Ocurrió un error interno al agregar el Producto.", ex);
            }
        }

        public async Task ActivarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del Inventario debe ser un número entero positivo mayor a cero.");

            try
            {
                bool existe = await _repository.ExistePorIdAsync(id);

                if (!existe)
                    throw new KeyNotFoundException($"El Inventario no existe.");

                await _repository.ActivarAsync(id);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Error al activar el Inventario", ex);
            }
        }

        public async Task DesactivarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del Inventario debe ser un número entero positivo mayor a cero.");

            try
            {
                bool existe = await _repository.ExistePorIdAsync(id);

                if (!existe)
                    throw new KeyNotFoundException($"El Inventario no existe.");

                await _repository.DesactivarAsync(id);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Error al desactivar el Inventario", ex);
            }
        }

        public async Task<IEnumerable<InventarioDTO>> ObtenerInventariosPorProducto(int productoId)
        {
            try
            {
                var inventarios = await _repository.ObtenerInventariosPorProducto(productoId);

                var inventariosDto = inventarios.Select(i => new InventarioDTO
                {
                    InventarioID = i.InventarioID,
                    SucursalID = i.SucursalID,
                    SucursalNombre = i.Sucursal.Nombre,
                    Stock = i.Stock
                });

                return inventariosDto;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error al obtener los inventarios del Producto.", ex);
            }
        }

        public IEnumerable<InventarioSucursalDTO> ObtenerInventariosPorSucursal(
            int sucursalId)
        {
            try
            {
                var query = _repository.ObtenerInventariosPorSucursal(sucursalId)
                    .Where(i => i.Activo && i.SucursalID == sucursalId);

                var itemsDto = query.Select(i => new InventarioSucursalDTO
                {
                    InventarioID = i.InventarioID,
                    ProductoID = i.ProductoID,
                    ProductoNombre = i.Producto.Nombre,
                    Stock = i.Stock
                });

                return itemsDto;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error al obtener los inventarios de la Sucursal.", ex);
            }
        }

        public async Task<InventarioPutDTO?> ObtenerPorProductoYSucursalAsync(int productoId, int sucursalId)
        {
            if (productoId <= 0)
                throw new ArgumentException("El ID del Producto debe ser un número entero positivo mayor a cero.");
            
            if (sucursalId <= 0)
                throw new ArgumentException("El ID de la Sucursal debe ser un número entero positivo mayor a cero.");

            try
            {
                var inventario = await _repository.ObtenerPorProductoYSucursalAsync(productoId, sucursalId);

                if(inventario == null)
                {
                    return new InventarioPutDTO();
                }

                var inventarioDto =  new InventarioPutDTO
                {
                    InventarioID = inventario.InventarioID,
                    Stock = inventario.Stock
                };

                return inventarioDto;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al obtener el inventario.", ex);
            }
        }

        public async Task<IEnumerable<InventarioStockDTO>> ObtenerStockPorProductosYSucursalAsync(IEnumerable<int> productoIds, int sucursalId)
        {
            if (productoIds == null || !productoIds.Any())
                throw new ArgumentException("La lista de productos no puede estar vacía.");

            if (sucursalId <= 0)
                throw new ArgumentException("El ID de la Sucursal debe ser un número entero positivo.");

            try
            {
                var stocks = await _repository.ObtenerStockPorProductosYSucursalAsync(productoIds, sucursalId);

                var stockDtos = stocks.Select(s => new InventarioStockDTO
                {
                    ProductoID = s.ProductoID,
                    Stock = s.Stock
                });

                return stockDtos;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al obtener el stock de los productos en la Sucursal.", ex);
            }
        }


        public async Task ReducirStockAsync(int sucursalId, List<(int productoId, int cantidad)> productosVendidos)
        {
            foreach (var (productoId, cantidad) in productosVendidos)
            {
                var inventario = await _repository.ObtenerPorProductoYSucursalAsync(productoId, sucursalId);

                if (inventario is null)
                    throw new KeyNotFoundException($"No existe inventario para el producto {productoId} en la sucursal {sucursalId}.");

                if (inventario.Stock < cantidad)
                    throw new InvalidOperationException($"Stock insuficiente para el producto {productoId}. Stock actual: {inventario.Stock}, requerido: {cantidad}");

                inventario.Stock -= cantidad;
                await _repository.ActualizarAsync(inventario);
            }
        }
        
        public async Task AumentarStockAsync(int sucursalId, List<(int productoId, int cantidad)> productosVendidos)
        {
            foreach (var (productoId, cantidad) in productosVendidos)
            {
                var inventario = await _repository.ObtenerPorProductoYSucursalAsync(productoId, sucursalId);

                if (inventario is null)
                    throw new KeyNotFoundException($"No existe inventario para el producto {productoId} en la sucursal {sucursalId}.");

                inventario.Stock += cantidad;
                await _repository.ActualizarAsync(inventario);
            }
        }

    }
}
