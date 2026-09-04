using Microsoft.EntityFrameworkCore;
using Business.DTOs;
using Business.Interfaces.Productos;
using Business.Shared;
using Data.Repositories.Interfaces.Productos;
using Entities.Productos;
using Data.Repositories.Interfaces.Ventas;

namespace Business.Services.Productos
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository _repository;
        private readonly IDetalleVentaRepository _detalleVentaRepository;
        private readonly IInventarioRepository _inventarioRepository;

        public ProductoService(IProductoRepository repository, 
            IDetalleVentaRepository detalleVentaRepository,
            IInventarioRepository inventarioRepository)
        {
            _repository = repository;
            _detalleVentaRepository = detalleVentaRepository;
            _inventarioRepository = inventarioRepository;
        }

        public async Task AgregarAsync(ProductoPostDTO productoDTO)
        {
            try
            {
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
            catch (ArgumentException ex)
            {
                throw new ArgumentException(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("fk_producto_categoria") == true)
            {
                throw new InvalidOperationException("La Categoría especificada no existe. Verifique el ID de la categoría.");
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("fk_producto_marca") == true)
            {
                throw new InvalidOperationException("La Marca especificada no existe. Verifique el ID de la marca.");
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("idx_producto_nombre") == true)
            {
                throw new InvalidOperationException("El nombre del producto ya existe.");
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Error inesperado al agregar el Producto. {ex}");
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Ocurrió un error interno al agregar el Producto. {ex}");
            }
        }

        public async Task ActualizarAsync(int id, ProductoAlterDTO productoDTO)
        { 
            if (id <= 0)
                throw new ArgumentException("El ID del Producto debe ser un número entero positivo.");

            try
            {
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
            }
            catch (KeyNotFoundException ex)
            {
                throw new KeyNotFoundException(ex.Message);
            }
            catch (ArgumentException ex)
            {
                throw new ArgumentException(ex.Message);
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("fk_producto_categoria") == true)
            {
                throw new InvalidOperationException("La Categoría especificada no existe. Verifique el ID de la categoría.");
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("fk_producto_marca") == true)
            {
                throw new InvalidOperationException("La Marca especificada no existe. Verifique el ID de la marca.");
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Error inesperado al actualizar el Producto.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Ocurrió un error interno al actualizar el Producto.", ex);
            }
        }

        public async Task ActivarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del Producto debe ser un número entero positivo.");

            try
            {
                bool existe = await _repository.ExistePorIdAsync(id);

                if (!existe)
                    throw new KeyNotFoundException($"El Producto no existe.");

                await _repository.ActivarAsync(id);
            }
            catch(DbUpdateException ex)
            {
                throw new InvalidOperationException($"Error al activar el Producto", ex);
            }
        }

        public async Task DesactivarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del Producto debe ser un número entero positivo.");

            try
            {
                bool existe = await _repository.ExistePorIdAsync(id);

                if (!existe)
                    throw new KeyNotFoundException($"El Producto no existe.");

                await _repository.DesactivarAsync(id);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Error al desactivar el Producto", ex);
            }
        }

        public async Task<ProductoGetDTO?> ObtenerPorIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del Producto debe ser un número entero positivo.");

            try
            {
                var producto = await _repository.ObtenerPorIdAsync(id);

                if (producto is null)
                    throw new KeyNotFoundException($"El Producto no existe.");

                return new ProductoGetDTO
                {
                    ProductoID = producto.ProductoID,
                    Nombre = producto.Nombre,
                    Descripcion = producto.Descripcion,
                    Sku = producto.Sku,
                    PrecioUnitario = producto.PrecioUnitario,
                    ImagenUrl = producto.ImagenUrl,
                    Activo = producto.Activo,
                    Marca = new MarcaDTO
                    {
                        MarcaID = producto.Marca.MarcaID,
                        Nombre = producto.Marca.Nombre
                    },
                    Categoria = new CategoriaDTO
                    {
                        CategoriaID = producto.Categoria.CategoriaProductoID,
                        Nombre = producto.Categoria.Nombre
                    },
                };
            }
            catch(ArgumentException) { throw;  }
            catch(KeyNotFoundException) { throw;  }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Ocurrió un error interno al obtener el Producto {ex}");
            }
        }

        public async Task<ProductoClienteGetDTO?> ObtenerPorIdParaClienteAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del Producto debe ser un número entero positivo.");

            var producto = await _repository.ObtenerPorIdConPromocionesAsync(id);

            if (producto is null)
                throw new KeyNotFoundException($"El Producto no existe.");

            var ultimaPromocion = producto.PromocionProductos
                .Where(pp => pp.Activo && pp.Promocion.Activo)
                .OrderByDescending(pp => pp.Promocion.PromocionID)
                .Select(pp => pp.Promocion)
                .FirstOrDefault();

            decimal precioFinal = producto.PrecioUnitario;

            string label = "";
            if (ultimaPromocion != null)
            {
                if (ultimaPromocion.TipoDescuento == "PORCENTAJE")
                {
                    precioFinal -= producto.PrecioUnitario * (ultimaPromocion.ValorDescuento / 100m);
                    label = $"{ultimaPromocion.ValorDescuento}%";
                }
                else if (ultimaPromocion.TipoDescuento == "FIJO")
                {
                    precioFinal -= ultimaPromocion.ValorDescuento;
                    label = ultimaPromocion.ValorDescuento.ToString();
                }
            }

            return new ProductoClienteGetDTO
            {
                ProductoID = producto.ProductoID,
                Nombre = producto.Nombre,
                Descripcion = producto.Descripcion,
                Sku = producto.Sku,
                PrecioUnitario = producto.PrecioUnitario,
                ImagenUrl = producto.ImagenUrl,
                Activo = producto.Activo,
                Marca = new MarcaDTO
                {
                    MarcaID = producto.Marca.MarcaID,
                    Nombre = producto.Marca.Nombre
                },
                Categoria = new CategoriaDTO
                {
                    CategoriaID = producto.Categoria.CategoriaProductoID,
                    Nombre = producto.Categoria.Nombre
                },
                Promocion = ultimaPromocion != null ? new ProductoConPromocionClienteDTO
                {
                    PromocionID = ultimaPromocion.PromocionID,
                    PrecioFinal = precioFinal,
                    Label = label
                } : null
            };
        }

        public IEnumerable<BuscarProductoDTO> BuscarProductos(string? busqueda = null)
        {
            var query = _repository.ObtenerTodos()
                .Include(p => p.Inventarios)
                .AsQueryable();

            if (!string.IsNullOrEmpty(busqueda))
            {
                var lowerBusqueda = busqueda.ToLower();
                query = query.Where(p =>
                    EF.Functions.Like(p.Nombre.ToLower(), $"%{lowerBusqueda}%")
                );
            }

            return query
                .OrderBy(p => p.ProductoID)
                .Select(p => new BuscarProductoDTO
                {
                    ProductoID = p.ProductoID,
                    Nombre = p.Nombre
                })
                .ToList();
        }

        public IEnumerable<ProductoConPromocionDTO> BuscarProductosConPromocion(
            int sucursalID, string? busqueda = null)
        {
            var query = _repository.ObtenerProductosPromocionBase()
                .Where(p => p.Inventarios.Any(i => i.SucursalID == sucursalID && i.Stock > 0));

            if (!string.IsNullOrEmpty(busqueda))
            {
                var lowerBusqueda = busqueda.ToLower();
                query = query.Where(p =>
                    EF.Functions.Like(p.Nombre.ToLower(), $"%{lowerBusqueda}%")
                );
            }

            var productos = query
                .OrderBy(p => p.ProductoID)
                .ToList();

            return productos.Select(p =>
            {
                var ultimaPromocion = p.PromocionProductos
                    .Where(pp => pp.Activo && pp.Promocion.Activo)
                    .OrderByDescending(pp => pp.Promocion.PromocionID)
                    .Select(pp => pp.Promocion)
                    .FirstOrDefault();

                decimal precioFinal = p.PrecioUnitario;

                if (ultimaPromocion != null)
                {
                    if (ultimaPromocion.TipoDescuento == "PORCENTAJE")
                        precioFinal -= p.PrecioUnitario * (ultimaPromocion.ValorDescuento / 100m);
                    else if (ultimaPromocion.TipoDescuento == "FIJO")
                        precioFinal -= ultimaPromocion.ValorDescuento;
                }

                var inventario = p.Inventarios.First(i => i.SucursalID == sucursalID);

                return new ProductoConPromocionDTO
                {
                    ProductoID = p.ProductoID,
                    Nombre = p.Nombre,
                    PrecioOriginal = p.PrecioUnitario,
                    Stock = inventario.Stock,
                    Promocion = ultimaPromocion != null ? new PromocionAplicadaDTO
                    {
                        PrecioFinal = precioFinal,
                        PromocionID = ultimaPromocion.PromocionID,
                        TipoDescuento = ultimaPromocion.TipoDescuento,
                        ValorDescuento = ultimaPromocion.ValorDescuento
                    } : null
                };
            });
        }

        public IEnumerable<ProductoConPromocionDTO> BuscarProductosConPromocionCotizacion(
            int sucursalID, string? busqueda = null)
        {
            var query = _repository.ObtenerProductosPromocionBase();

            if (!string.IsNullOrEmpty(busqueda))
            {
                var lowerBusqueda = busqueda.ToLower();
                query = query.Where(p =>
                    EF.Functions.Like(p.Nombre.ToLower(), $"%{lowerBusqueda}%")
                );
            }

            var productos = query
                .OrderBy(p => p.ProductoID)
                .ToList();

            return productos.Select(p =>
            {
                var ultimaPromocion = p.PromocionProductos
                    .Where(pp => pp.Activo && pp.Promocion.Activo)
                    .OrderByDescending(pp => pp.Promocion.PromocionID)
                    .Select(pp => pp.Promocion)
                    .FirstOrDefault();

                decimal precioFinal = p.PrecioUnitario;

                if (ultimaPromocion != null)
                {
                    if (ultimaPromocion.TipoDescuento == "PORCENTAJE")
                        precioFinal -= p.PrecioUnitario * (ultimaPromocion.ValorDescuento / 100m);
                    else if (ultimaPromocion.TipoDescuento == "FIJO")
                        precioFinal -= ultimaPromocion.ValorDescuento;
                }

                var inventario = p.Inventarios
                    .FirstOrDefault(i => i.SucursalID == sucursalID);

                return new ProductoConPromocionDTO
                {
                    ProductoID = p.ProductoID,
                    Nombre = p.Nombre,
                    PrecioOriginal = p.PrecioUnitario,
                    Stock = inventario?.Stock ?? 0,
                    Promocion = ultimaPromocion != null ? new PromocionAplicadaDTO
                    {
                        PrecioFinal = precioFinal,
                        PromocionID = ultimaPromocion.PromocionID,
                        TipoDescuento = ultimaPromocion.TipoDescuento,
                        ValorDescuento = ultimaPromocion.ValorDescuento
                    } : null
                };
            });
        }


        public IEnumerable<ProductoConInventarioDTO> BuscarProductosConInventario(
            int sucursalID, string? busqueda = null)
        {
            var query = _repository.ObtenerProductosConInventarioBase(sucursalID);

            if (!string.IsNullOrEmpty(busqueda))
            {
                var lowerBusqueda = busqueda.ToLower();
                query = query.Where(p =>
                    EF.Functions.Like(p.Nombre.ToLower(), $"%{lowerBusqueda}%")
                );
            }

            var productos = query
                .OrderBy(p => p.ProductoID)
                .ToList();

            return productos.Select(p =>
            {
                var inventario = p.Inventarios.FirstOrDefault(i => i.SucursalID == sucursalID);

                return new ProductoConInventarioDTO
                {
                    ProductoID = p.ProductoID,
                    Nombre = p.Nombre,
                    PrecioUnitario = p.PrecioUnitario,
                    Stock = inventario?.Stock ?? 0
                };
            });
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
            if (categoria.HasValue && categoria.Value <= 0)
                throw new ArgumentException("El ID de la Categoria del Producto debe ser un número entero positivo diferente a cero.");
            
            if (marca.HasValue && marca.Value <= 0)
                throw new ArgumentException("El ID de la Marca del Producto debe ser un número entero positivo diferente a cero.");

            try
            {
                var query = _repository.ObtenerTodos();

                query = filtro switch
                {
                    "activo" => query.Where(p => p.Activo == true),
                    "inactivo" => query.Where(p => p.Activo == false),
                    "reciente" => query.Where(p => p.CreadoEl >= DateTime.UtcNow.AddDays(-30)),
                    _ => query
                };

                if (categoria.HasValue)
                    query = query.Where(p => p.CategoriaProductoID == categoria);

                if (marca.HasValue)
                    query = query.Where(p => p.MarcaID == marca.Value);

                if (!string.IsNullOrEmpty(busqueda))
                {
                    query = query.Where(p =>
                        EF.Functions.Like(p.Nombre.ToLower(), $"%{busqueda.ToLower()}%") ||
                        EF.Functions.Like(p.Sku.ToLower(), $"%{busqueda.ToLower()}%")
                    );
                }

                query = orderBy switch
                {
                    "nombre desc" => query.OrderByDescending(p => p.Nombre),
                    "precio asc" => query.OrderBy(p => p.PrecioUnitario),
                    "precio desc" => query.OrderByDescending(p => p.PrecioUnitario),
                    "recientes asc" => query.OrderBy(p => p.CreadoEl),
                    "recientes desc" => query.OrderByDescending(p => p.CreadoEl),
                    _ => query.OrderBy(p => p.Nombre)
                };

                var totalCount = await query.CountAsync();
                //query = query.OrderBy(p => p.Activo == true).ThenBy(p => p.ProductoID);

                var items = await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var itemsDto = items.Select(p => new ProductoParaUsuarioDTO
                {
                    ProductoID = p.ProductoID,
                    Nombre = p.Nombre,
                    Sku = p.Sku,
                    PrecioUnitario = p.PrecioUnitario,
                    ImagenUrl = p.ImagenUrl,
                    Activo = p.Activo,
                    CategoriaNombre = p.Categoria.Nombre,
                    MarcaNombre = p.Marca.Nombre
                });

                return new PagedResult<ProductoParaUsuarioDTO>
                {
                    Items = itemsDto,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Error al obtener los Productos", ex);
            }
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

            if (precioMin < 0 || precioMax < 0)
                throw new ArgumentException("Los rangos de precios deben ser enteros positivos.");

            if (precioMin >= precioMax)
                throw new ArgumentException("El precio minímo debe ser menor y diferente al precio máximo.");

            try
            {
                var query = _repository.ObtenerProductosPromocionBase()
                    .Include(p => p.Marca)
                    .Include(p => p.Categoria)
                    .Where(p => p.PrecioUnitario >= precioMin && p.PrecioUnitario <= precioMax)
                    .Where(p => p.Activo);

                if (categorias != null && categorias.Any())
                {
                    var categoriasLower = categorias.Select(c => c.ToLower()).ToList();
                    query = query.Where(p => categoriasLower.Contains(p.Categoria.Nombre.ToLower()));
                }

                if (marcas != null && marcas.Any())
                {
                    var marcasLower = marcas.Select(m => m.ToLower()).ToList();
                    query = query.Where(p => marcasLower.Contains(p.Marca.Nombre.ToLower()));
                }

                if (!string.IsNullOrWhiteSpace(busqueda))
                    query = query.Where(p =>
                    EF.Functions.Like(p.Nombre.ToLower(), $"%{busqueda.ToLower()}%") 
                    || EF.Functions.Like(p.Marca.Nombre.ToLower(), $"%{busqueda.ToLower()}%")
                    || EF.Functions.Like(p.Categoria.Nombre.ToLower(), $"%{busqueda.ToLower()}%"));

                query = orderBy switch
                {
                    "nombre desc" => query.OrderByDescending(p => p.Nombre),
                    "precio asc" => query.OrderBy(p => p.PrecioUnitario),
                    "precio desc" => query.OrderByDescending(p => p.PrecioUnitario),
                    "recientes asc" => query.OrderBy(p => p.CreadoEl),
                    "recientes desc" => query.OrderByDescending(p => p.CreadoEl),
                    _ => query.OrderBy(p => p.Nombre)
                };

                var totalCount = await query.CountAsync();

                var items = await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                //var itemsDto = items.Select(p => new ProductoParaClienteDTO
                //{
                //    ProductoID = p.ProductoID,
                //    Nombre = p.Nombre,
                //    PrecioUnitario = p.PrecioUnitario,
                //    ImagenUrl = p.ImagenUrl,
                //    NombreMarca = p.Marca.Nombre,
                //});

                var itemsDto = items.Select(p =>
                {
                    var ultimaPromocion = p.PromocionProductos
                        .Where(pp => pp.Activo && pp.Promocion.Activo)
                        .OrderByDescending(pp => pp.Promocion.PromocionID)
                        .Select(pp => pp.Promocion)
                        .FirstOrDefault();

                    decimal precioFinal = p.PrecioUnitario;
                    string label = "";

                    if (ultimaPromocion != null)
                    {
                        if (ultimaPromocion.TipoDescuento == "PORCENTAJE")
                        {
                            precioFinal -= p.PrecioUnitario * (ultimaPromocion.ValorDescuento / 100m);
                            label = $"{ultimaPromocion.ValorDescuento}%";
                        }
                        else if (ultimaPromocion.TipoDescuento == "FIJO")
                        {
                            precioFinal -= ultimaPromocion.ValorDescuento;
                            label = ultimaPromocion.ValorDescuento.ToString();
                        }
                    }

                    return new ProductoParaClienteDTO
                    {
                        ProductoID = p.ProductoID,
                        Nombre = p.Nombre,
                        PrecioUnitario = p.PrecioUnitario,
                        ImagenUrl = p.ImagenUrl,
                        NombreMarca = p.Marca.Nombre,
                        Promocion = ultimaPromocion != null ? new ProductoConPromocionClienteDTO
                        {
                            PrecioFinal = precioFinal,
                           Label = label,
                        } : null
                    };
                });

                return new PagedResult<ProductoParaClienteDTO>
                {
                    Items = itemsDto,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Error al obtener los Productos", ex);
            }
        }

        public async Task<IEnumerable<MarcaDTO>> ObtenerMarcasFiltradasPorProductosAsync(
            List<string>? categorias = null,
            int precioMin = 0,
            int precioMax = 40000,
            string? busqueda = null)
        {
            try
            {
                var productosFiltrados = _repository.ObtenerTodos()
                    .Where(p => p.PrecioUnitario >= precioMin && p.PrecioUnitario <= precioMax)
                    .Where(p => p.Activo);

                if (categorias != null && categorias.Any())
                {
                    var categoriasLower = categorias.Select(c => c.ToLower()).ToList();
                    productosFiltrados = productosFiltrados.Where(p => categoriasLower.Contains(p.Categoria.Nombre.ToLower()));
                }

                if (!string.IsNullOrEmpty(busqueda))
                    productosFiltrados = productosFiltrados.Where(p =>
                        EF.Functions.Like(p.Nombre.ToLower(), $"%{busqueda.ToLower()}%") ||
                        EF.Functions.Like(p.Marca.Nombre.ToLower(), $"%{busqueda.ToLower()}%") ||
                        EF.Functions.Like(p.Categoria.Nombre.ToLower(), $"%{busqueda.ToLower()}%"));


                var marcasFiltradas = await productosFiltrados
                    .Select(p => new { p.Marca.MarcaID, p.Marca.Nombre })
                    .Distinct()
                    .OrderBy(m => m.Nombre)
                    .Select(m => new MarcaDTO
                    {
                        MarcaID = m.MarcaID,
                        Nombre = m.Nombre
                    })
                    .ToListAsync();

                return marcasFiltradas;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al obtener las marcas filtradas por productos", ex);
            }
        }
        
        public async Task<IEnumerable<CategoriaDTO>> ObtenerCategoriasFiltradasPorProductosAsync(
            List<string>? categorias = null,
            int precioMin = 0,
            int precioMax = 40000,
            string? busqueda = null)
        {
            try
            {
                var productosFiltrados = _repository.ObtenerTodos()
                .Where(p => p.PrecioUnitario >= precioMin && p.PrecioUnitario <= precioMax)
                .Where(p => p.Activo);

                if (categorias != null && categorias.Any())
                {
                    var categoriasLower = categorias.Select(c => c.ToLower()).ToList();
                    productosFiltrados = productosFiltrados.Where(p => categoriasLower.Contains(p.Categoria.Nombre.ToLower()));
                }

                if (!string.IsNullOrEmpty(busqueda))
                    productosFiltrados = productosFiltrados.Where(p =>
                        EF.Functions.Like(p.Nombre.ToLower(), $"%{busqueda.ToLower()}%") ||
                        EF.Functions.Like(p.Marca.Nombre.ToLower(), $"%{busqueda.ToLower()}%") ||
                        EF.Functions.Like(p.Categoria.Nombre.ToLower(), $"%{busqueda.ToLower()}%"));


                var categoriasFiltradas = await productosFiltrados
                    .Select(p => new { p.Categoria.CategoriaProductoID, p.Categoria.Nombre })
                    .Distinct()
                    .OrderBy(c => c.Nombre)
                    .Select(c => new CategoriaDTO
                    {
                        CategoriaID = c.CategoriaProductoID,
                        Nombre = c.Nombre
                    })
                    .ToListAsync();


                return categoriasFiltradas;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al obtener las categorías filtradas por productos.", ex);
            }
        }


        public async Task<List<ProductoMasVendidoDTO>> ObtenerTopProductosMasVendidosAsync(int? sucursalId = null, int top = 100)
        {
            var query = _detalleVentaRepository.ObtenerQuery()
                .Include(dv => dv.Producto)
                    .ThenInclude(p => p.Marca)
                .Include(dv => dv.Producto)
                    .ThenInclude(p => p.Categoria)
                .Include(dv => dv.Venta)
                .AsQueryable();

            if (sucursalId.HasValue)
                query = query.Where(dv => dv.Venta.SucursalID == sucursalId.Value);

            var resultado = await query
                .GroupBy(dv => new
                {
                    dv.Producto.ProductoID,
                    dv.Producto.Nombre,
                    Categoria = dv.Producto.Categoria.Nombre,
                    Marca = dv.Producto.Marca.Nombre
                })
                .Select(g => new ProductoMasVendidoDTO
                {
                    ProductoID = g.Key.ProductoID,
                    Nombre = g.Key.Nombre,
                    Categoria = g.Key.Categoria,
                    Marca = g.Key.Marca,
                    CantidadVendida = g.Sum(x => x.Cantidad)
                })
                .OrderByDescending(x => x.CantidadVendida)
                .Take(top)
                .ToListAsync();

            return resultado;
        }

        public async Task<List<ProductoBajoStockDTO>> ObtenerProductosBajoStockAsync(int? sucursalId = null, int limite = 20)
        {
            var query = _inventarioRepository.ObtenerQuery()
                .Include(i => i.Producto)
                    .ThenInclude(p => p.Marca)
                .Include(i => i.Producto)
                    .ThenInclude(p => p.Categoria)
                .AsQueryable();

            if (sucursalId.HasValue)
                query = query.Where(i => i.SucursalID == sucursalId.Value);

            query = query.Where(i => i.Stock < 10 && i.Activo);

            var resultado = await query
                .OrderBy(i => i.Stock)
                .Take(limite)
                .Select(i => new ProductoBajoStockDTO
                {
                    ProductoID = i.ProductoID,
                    Nombre = i.Producto.Nombre,
                    Categoria = i.Producto.Categoria.Nombre,
                    Marca = i.Producto.Marca.Nombre,
                    Stock = i.Stock,
                    SucursalID = i.SucursalID
                })
                .ToListAsync();

            return resultado;
        }

        public async Task<List<ProductoVentasMensualesDTO>> ObtenerProductosMasVendidosPorMesAsync(int? sucursalId = null, int? mes = null)
        {
            var query = _detalleVentaRepository.ObtenerQuery()
                .Include(dv => dv.Producto)
                .Include(dv => dv.Venta)
                .AsQueryable();

            if (sucursalId.HasValue)
                query = query.Where(dv => dv.Venta.SucursalID == sucursalId.Value);

            if (mes.HasValue)
                query = query.Where(dv => dv.Venta.Fecha.Month == mes.Value);

            var resultados = await query
                .GroupBy(dv => new
                {
                    dv.Producto.ProductoID,
                    dv.Producto.Nombre,
                    Mes = dv.Venta.Fecha.Month
                })
                .Select(g => new ProductoVentasMensualesDTO
                {
                    ProductoID = g.Key.ProductoID,
                    Nombre = g.Key.Nombre,
                    Mes = new DateTime(1, g.Key.Mes, 1)
                        .ToString("MMMM", new System.Globalization.CultureInfo("es-ES")),
                    CantidadVendida = g.Sum(x => x.Cantidad)
                })
                .OrderByDescending(r => r.CantidadVendida)
                .ToListAsync();

            return resultados;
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
                throw new InvalidOperationException($"Ya existe un producto con el SKU '{producto.Sku}'.");
        }
    }
}
