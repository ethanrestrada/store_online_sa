using Common.DTOs;
using Common.Shared;
using Common.Utils;
using Entities.Productos;
using Data.Repositories.Interfaces.Productos;
using Data.Repositories.Interfaces.Ventas;
using Data.Repositories.Interfaces.Queries;
using Microsoft.EntityFrameworkCore;

namespace Data.Queries;

public sealed class ProductoQueries(IProductoRepository repository, IDetalleVentaRepository detalleVentaRepository, IInventarioRepository inventarioRepository) : IProductoQueries
{
    private readonly IProductoRepository _repository = repository;
    private readonly IDetalleVentaRepository _detalleVentaRepository = detalleVentaRepository;
    private readonly IInventarioRepository _inventarioRepository = inventarioRepository;
    public async Task<ProductoGetDTO?> ObtenerPorIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID del Producto debe ser un número entero positivo.");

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

    public async Task<ProductoClienteGetDTO?> ObtenerPorIdParaClienteAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID del Producto debe ser un número entero positivo.");

        var producto = await _repository.ObtenerPorIdConPromocionesAsync(id);

        if (producto is null || !producto.Activo)
            throw new KeyNotFoundException($"El Producto no existe.");

        var ultimaPromocion = PromotionPricing.Select(producto, DateTime.UtcNow);

        decimal precioFinal = producto.PrecioUnitario;

        string label = "";

        if (ultimaPromocion != null)
        {
            if (ultimaPromocion.TipoDescuento == "PORCENTAJE")
            {
                precioFinal = PromotionPricing.Price(producto.PrecioUnitario, ultimaPromocion);
                label = $"{ultimaPromocion.ValorDescuento}%";
            }
            else if (ultimaPromocion.TipoDescuento == "FIJO")
            {
                precioFinal = PromotionPricing.Price(producto.PrecioUnitario, ultimaPromocion);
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
            .Where(p => p.Inventarios.Any(i => i.SucursalID == sucursalID && i.Activo && i.Stock > 0));

        if (!string.IsNullOrEmpty(busqueda))
        {
            var lowerBusqueda = busqueda.ToLower();
            query = query.Where(p =>
                EF.Functions.Like(p.Nombre.ToLower(), $"%{lowerBusqueda}%")
            );
        }

        query = query.Where(p => p.Activo);
        var productos = query
            .OrderBy(p => p.ProductoID)
            .ToList();

        return productos.Select(p =>
        {
            var ultimaPromocion = PromotionPricing.Select(p, DateTime.UtcNow);

            decimal precioFinal = p.PrecioUnitario;

            if (ultimaPromocion != null)
            {
                if (ultimaPromocion.TipoDescuento == "PORCENTAJE")
                    precioFinal = PromotionPricing.Price(p.PrecioUnitario, ultimaPromocion);
                else if (ultimaPromocion.TipoDescuento == "FIJO")
                    precioFinal = PromotionPricing.Price(p.PrecioUnitario, ultimaPromocion);
            }

            var inventario = p.Inventarios.First(i => i.SucursalID == sucursalID && i.Activo);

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
        }).ToArray();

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

        query = query.Where(p => p.Activo);
        var productos = query
            .OrderBy(p => p.ProductoID)
            .ToList();

        return productos.Select(p =>
        {
            var ultimaPromocion = PromotionPricing.Select(p, DateTime.UtcNow);

            decimal precioFinal = p.PrecioUnitario;

            if (ultimaPromocion != null)
            {
                if (ultimaPromocion.TipoDescuento == "PORCENTAJE")
                    precioFinal = PromotionPricing.Price(p.PrecioUnitario, ultimaPromocion);
                else if (ultimaPromocion.TipoDescuento == "FIJO")
                    precioFinal = PromotionPricing.Price(p.PrecioUnitario, ultimaPromocion);
            }

            var inventario = p.Inventarios
                .FirstOrDefault(i => i.SucursalID == sucursalID && i.Activo);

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
        }).ToArray();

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

        query = query.Where(p => p.Activo);
        var productos = query
            .OrderBy(p => p.ProductoID)
            .ToList();

        return productos.Select(p =>
        {
            var inventario = p.Inventarios.FirstOrDefault(i => i.SucursalID == sucursalID && i.Activo);

            return new ProductoConInventarioDTO
            {
                ProductoID = p.ProductoID,
                Nombre = p.Nombre,
                PrecioUnitario = p.PrecioUnitario,
                Stock = inventario?.Stock ?? 0
            };
        }).ToArray();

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
        Pagination.Validate(pageNumber, pageSize);
        if (categoria.HasValue && categoria.Value <= 0)
            throw new ArgumentException("El ID de la Categoria del Producto debe ser un número entero positivo diferente a cero.");

        if (marca.HasValue && marca.Value <= 0)
            throw new ArgumentException("El ID de la Marca del Producto debe ser un número entero positivo diferente a cero.");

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

        query = ((IOrderedQueryable<Producto>)query).ThenBy(item => item.ProductoID);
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
        Pagination.Validate(pageNumber, pageSize);

        if (precioMin < 0 || precioMax < 0)
            throw new ArgumentException("Los rangos de precios deben ser enteros positivos.");

        if (precioMin >= precioMax)
            throw new ArgumentException("El precio minímo debe ser menor y diferente al precio máximo.");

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

        query = ((IOrderedQueryable<Producto>)query).ThenBy(item => item.ProductoID);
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
            var ultimaPromocion = PromotionPricing.Select(p, DateTime.UtcNow);

            decimal precioFinal = p.PrecioUnitario;
            string label = "";

            if (ultimaPromocion != null)
            {
                if (ultimaPromocion.TipoDescuento == "PORCENTAJE")
                {
                    precioFinal = PromotionPricing.Price(p.PrecioUnitario, ultimaPromocion);
                    label = $"{ultimaPromocion.ValorDescuento}%";
                }
                else if (ultimaPromocion.TipoDescuento == "FIJO")
                {
                    precioFinal = PromotionPricing.Price(p.PrecioUnitario, ultimaPromocion);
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

    public async Task<IEnumerable<MarcaDTO>> ObtenerMarcasFiltradasPorProductosAsync(
        List<string>? categorias = null,
        int precioMin = 0,
        int precioMax = 40000,
        string? busqueda = null)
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

    public async Task<IEnumerable<CategoriaDTO>> ObtenerCategoriasFiltradasPorProductosAsync(
        List<string>? categorias = null,
        int precioMin = 0,
        int precioMax = 40000,
        string? busqueda = null)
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

    public async Task<List<ProductoMasVendidoDTO>> ObtenerTopProductosMasVendidosAsync(int? sucursalId = null, int top = 100)
    {
        if (top < 1 || top > 1000)
            throw new ArgumentException("El límite debe estar entre 1 y 1000.");
        var query = _detalleVentaRepository.ObtenerQuery().Where(d => d.Activo && d.Venta.Estado == "PAGADO")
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
            .OrderByDescending(x => x.CantidadVendida).ThenBy(x => x.ProductoID)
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
            .OrderBy(i => i.Stock).ThenBy(i => i.SucursalID).ThenBy(i => i.ProductoID)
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

    public async Task<List<ProductoVentasMensualesDTO>> ObtenerProductosMasVendidosPorMesAsync(int? sucursalId = null, int? mes = null, int? anio = null)
    {
        var year = anio ?? DateTime.UtcNow.Year;
        if (year < 1 || year > 9999 || mes is < 1 or > 12)
            throw new ArgumentException("Período inválido.");
        var query = _detalleVentaRepository.ObtenerQuery().Where(d => d.Activo && d.Venta.Estado == "PAGADO")
            .Include(dv => dv.Producto)
            .Include(dv => dv.Venta)
            .AsQueryable();

        query = query.Where(d => d.Venta.Fecha.Year == year);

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
                NumeroMes = g.Key.Mes,
                Anio = year,
                Mes = new DateTime(1, g.Key.Mes, 1)
                    .ToString("MMMM", new System.Globalization.CultureInfo("es-ES")),
                CantidadVendida = g.Sum(x => x.Cantidad)
            })
            .OrderByDescending(r => r.CantidadVendida)
            .ToListAsync();

        return resultados;

    }
}