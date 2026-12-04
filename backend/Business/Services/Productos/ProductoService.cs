using Data.Repositories.Interfaces.Queries;
using Common.Shared;
using Business.Services.Usuarios;
using Common.DTOs;
using Business.Interfaces.Productos;
using Data.Repositories.Interfaces.Productos;
using Entities.Productos;

namespace Business.Services.Productos
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoQueries _queries;
        private readonly IProductoRepository _repository;
        private readonly BranchAccess _access;
        private readonly Data.Repositories.Interfaces.ICommerceSession _store;
        private readonly IInventarioService _inventory;

        public ProductoService(IProductoRepository repository, BranchAccess access, IProductoQueries queries, Data.Repositories.Interfaces.ICommerceSession store, IInventarioService inventory)
        {
            _store = store;
            _inventory = inventory;
            _queries = queries;
            _access = access;
            _repository = repository;
        }

        public async Task AgregarAsync(ProductoPostDTO productoDTO)
        {
            ArgumentNullException.ThrowIfNull(productoDTO);

            if (productoDTO.Inventarios is null
                || productoDTO.Inventarios.Count == 0
                || productoDTO.Inventarios.Any(i => i is null
                || i.Stock < 0)
                || productoDTO.Inventarios.Select(i => i.SucursalID).Distinct().Count() != productoDTO.Inventarios.Count)
                throw new ArgumentException("Inventarios inválidos o repetidos.");

            foreach (var inventory in productoDTO.Inventarios)
                _access.Require(inventory.SucursalID);

            await ValidarProductoAsync(productoDTO);

            if (productoDTO.Inventarios.Count == 0)
                throw new ArgumentException("Al menos un Inventario inicial es requerido.");

            var producto = new Producto
            {
                Nombre = productoDTO.Nombre.Trim(),
                Descripcion = productoDTO.Descripcion.Trim(),
                Sku = productoDTO.Sku.Trim(),
                PrecioUnitario = productoDTO.PrecioUnitario,
                ImagenUrl = productoDTO.ImagenUrl.Trim(),
                MarcaID = productoDTO.MarcaID,
                CategoriaProductoID = productoDTO.CategoriaProductoID,
                Activo = true,
                CreadoEl = DateTime.UtcNow,
                Inventarios = productoDTO.Inventarios
                    .Select(i => new Inventario
                    {
                        SucursalID = i.SucursalID,
                        Stock = i.Stock,
                        Activo = true
                    })
                    .ToList()
            };

            await _repository.AgregarAsync(producto);

        }

        public async Task ActualizarAsync(int id, ProductoAlterDTO productoDTO)
        {
            await _store.ExecuteAsync(async () =>
            {
                if (id <= 0)
                    throw new ArgumentException("El ID del Producto debe ser un número entero positivo.");

                await ValidarProductoAsync(productoDTO, id);


                bool existe = await _repository.ExistePorIdAsync(id);

                if (!existe)
                    throw new KeyNotFoundException($"El Producto no existe.");

                var producto = new Producto
                {
                    ProductoID = id,
                    Nombre = productoDTO.Nombre.Trim(),
                    Descripcion = productoDTO.Descripcion.Trim(),
                    Sku = productoDTO.Sku.Trim(),
                    PrecioUnitario = productoDTO.PrecioUnitario,
                    ImagenUrl = productoDTO.ImagenUrl.Trim(),
                    MarcaID = productoDTO.MarcaID,
                    CategoriaProductoID = productoDTO.CategoriaProductoID,
                };

                await _repository.ActualizarAsync(producto);

                if (productoDTO.Inventario is not null)
                    await _inventory.AgregarAsync([new InventarioPostDTO {
                    ProductoID = id, SucursalID = productoDTO.Inventario.SucursalID, Stock = productoDTO.Inventario.Stock
                }]);
            });
        }

        public async Task ActivarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del Producto debe ser un número entero positivo.");

            bool existe = await _repository.ExistePorIdAsync(id);

            if (!existe)
                throw new KeyNotFoundException($"El Producto no existe.");

            await _repository.ActivarAsync(id);

        }

        public async Task DesactivarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del Producto debe ser un número entero positivo.");

            bool existe = await _repository.ExistePorIdAsync(id);

            if (!existe)
                throw new KeyNotFoundException($"El Producto no existe.");

            await _repository.DesactivarAsync(id);

        }

        public async Task<ProductoGetDTO?> ObtenerPorIdAsync(int id)
        {
            return await _queries.ObtenerPorIdAsync(id);
        }

        public async Task<ProductoClienteGetDTO?> ObtenerPorIdParaClienteAsync(int id)
        {
            return await _queries.ObtenerPorIdParaClienteAsync(id);
        }

        public IEnumerable<BuscarProductoDTO> BuscarProductos(string? busqueda = null)
        {
            return _queries.BuscarProductos(busqueda);
        }

        public IEnumerable<ProductoConPromocionDTO> BuscarProductosConPromocion(
            int sucursalID, string? busqueda = null)
        {
            _access.Require(sucursalID);
            return _queries.BuscarProductosConPromocion(sucursalID, busqueda);
        }

        public IEnumerable<ProductoConPromocionDTO> BuscarProductosConPromocionCotizacion(
            int sucursalID, string? busqueda = null)
        {
            _access.Require(sucursalID);
            return _queries.BuscarProductosConPromocionCotizacion(sucursalID, busqueda);
        }


        public IEnumerable<ProductoConInventarioDTO> BuscarProductosConInventario(
            int sucursalID, string? busqueda = null)
        {
            _access.Require(sucursalID);
            return _queries.BuscarProductosConInventario(sucursalID, busqueda);
        }

        public async Task<PagedResult<ProductoParaUsuarioDTO>> ObtenerRegistrosPaginadosParaUsuariosAsync(
            string filtro = "todos",
            int pageNumber = 1,
            int pageSize = 10,
            string orderBy = "nombre asc",
            string? busqueda = null,
            int? marca = null,
            int? categoria = null)
        {
            return await _queries.ObtenerRegistrosPaginadosParaUsuariosAsync(filtro, pageNumber, pageSize, orderBy, busqueda, marca, categoria);
        }

        public async Task<PagedResult<ProductoParaClienteDTO>> ObtenerRegistrosPaginadosParaClientesAsync(
            int precioMin = 0,
            int precioMax = 40000,
            int pageNumber = 1,
            int pageSize = 10,
            string orderBy = "nombre asc",
            string? busqueda = null,
            List<string>? categorias = null,
            List<string>? marcas = null
            )
        {
            return await _queries.ObtenerRegistrosPaginadosParaClientesAsync(precioMin, precioMax, pageNumber, pageSize, orderBy, busqueda, categorias, marcas);
        }

        public async Task<IEnumerable<MarcaDTO>> ObtenerMarcasFiltradasPorProductosAsync(
            List<string>? categorias = null,
            int precioMin = 0,
            int precioMax = 40000,
            string? busqueda = null)
        {
            return await _queries.ObtenerMarcasFiltradasPorProductosAsync(categorias, precioMin, precioMax, busqueda);
        }

        public async Task<IEnumerable<CategoriaDTO>> ObtenerCategoriasFiltradasPorProductosAsync(
            List<string>? categorias = null,
            int precioMin = 0,
            int precioMax = 40000,
            string? busqueda = null)
        {
            return await _queries.ObtenerCategoriasFiltradasPorProductosAsync(categorias, precioMin, precioMax, busqueda);
        }


        public async Task<List<ProductoMasVendidoDTO>> ObtenerTopProductosMasVendidosAsync(int? sucursalId = null, int top = 100)
        {
            if (!_access.IsAdministrator)
                sucursalId = _access.Resolve(sucursalId);
            else if (sucursalId.HasValue)
                _access.Require(sucursalId.Value);
            return await _queries.ObtenerTopProductosMasVendidosAsync(sucursalId, top);
        }

        public async Task<List<ProductoBajoStockDTO>> ObtenerProductosBajoStockAsync(int? sucursalId = null, int limite = 20)
        {
            if (!_access.IsAdministrator)
                sucursalId = _access.Resolve(sucursalId);
            else if (sucursalId.HasValue)
                _access.Require(sucursalId.Value);
            return await _queries.ObtenerProductosBajoStockAsync(sucursalId, limite);
        }

        public async Task<List<ProductoVentasMensualesDTO>> ObtenerProductosMasVendidosPorMesAsync(int? sucursalId = null, int? mes = null, int? anio = null)
        {
            if (!_access.IsAdministrator)
                sucursalId = _access.Resolve(sucursalId);
            else if (sucursalId.HasValue)
                _access.Require(sucursalId.Value);
            return await _queries.ObtenerProductosMasVendidosPorMesAsync(sucursalId, mes, anio);
        }



        private async Task ValidarProductoAsync(ProductoAlterDTO? producto, int? productoId = null)
        {
            ArgumentNullException.ThrowIfNull(producto);

            if (string.IsNullOrWhiteSpace(producto.Nombre))
                throw new ArgumentException("El nombre del Producto es obligatorio.");

            if (string.IsNullOrWhiteSpace(producto.Sku))
                throw new ArgumentException("El SKU del Producto es obligatorio.");

            if (string.IsNullOrWhiteSpace(producto.ImagenUrl))
                producto.ImagenUrl = "default_url";

            if (producto.PrecioUnitario <= 0)
                throw new ArgumentException("El precio unitario debe ser mayor a 0.");

            if (producto.MarcaID <= 0)
                throw new ArgumentException("Debe especificar una marca válida.");

            if (producto.CategoriaProductoID <= 0)
                throw new ArgumentException("Debe especificar una categoría válida.");

            bool skuDuplicado = await _repository.ExisteSkuAsync(producto.Sku, productoId);
            if (skuDuplicado)
                throw new ConflictException($"Ya existe un producto con el SKU '{producto.Sku}'.");
        }
    }
}