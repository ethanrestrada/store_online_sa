using Business.Interfaces.Productos;
using Business.Interfaces.Sucursales;
using Business.Interfaces.Usuarios;
using Business.Interfaces.Ventas;
using Business.Services.Productos;
using Business.Services.Sucursales;
using Business.Services.Usuarios;
using Business.Services.Ventas;
using Data.Repositories.Implementations.Productos;
using Data.Repositories.Implementations.Sucursales;
using Data.Repositories.Implementations.Usuarios;
using Data.Repositories.Implementations.Ventas;
using Data.Repositories.Interfaces.Productos;
using Data.Repositories.Interfaces.Sucursales;
using Data.Repositories.Interfaces.Usuarios;
using Data.Repositories.Interfaces.Ventas;

namespace API
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<Data.Repositories.Interfaces.ICommerceSession, Data.Repositories.Implementations.CommerceSession>();
            services.AddScoped<Business.Services.Usuarios.BranchAccess>();
            services.AddScoped<CommerceOperations>();
            services.AddScoped<DocumentPricingService>();
            services.AddScoped<Data.Queries.CategoriaMantenimientoQueries>();
            services.AddScoped<Data.Queries.ReporteQueries>();
            services.AddScoped<Data.Queries.TiendaQueries>();
            services.AddScoped<Data.Repositories.Implementations.PedidoRepository>();
            services.AddScoped<Business.Services.Pedidos.PedidoService>();
            services.AddScoped<Business.Interfaces.Carritos.ICarritoService, Business.Services.Carritos.CarritoService>();
            services.AddScoped<Business.Interfaces.Cotizaciones.ICotizacionService, Business.Services.Cotizaciones.CotizacionService>();
            services.AddScoped<Data.Repositories.Interfaces.Carritos.ICarritoRepository, Data.Repositories.Implementations.Carritos.CarritoRepository>();
            services.AddScoped<Data.Repositories.Interfaces.Cotizaciones.ICotizacionRepository, Data.Repositories.Implementations.Cotizaciones.CotizacionRepository>();
            services.AddScoped<Data.Repositories.Interfaces.Queries.IProductoQueries, Data.Queries.ProductoQueries>();
            services.AddScoped<Data.Repositories.Interfaces.Queries.IMarcaQueries, Data.Queries.MarcaQueries>();
            services.AddScoped<Data.Repositories.Interfaces.Queries.IPromocionQueries, Data.Queries.PromocionQueries>();
            services.AddScoped<Data.Repositories.Interfaces.Queries.ISucursalQueries, Data.Queries.SucursalQueries>();
            services.AddScoped<Data.Repositories.Interfaces.Queries.IUsuarioQueries, Data.Queries.UsuarioQueries>();
            services.AddScoped<Data.Repositories.Interfaces.Queries.IClienteQueries, Data.Queries.ClienteQueries>();
            services.AddScoped<Data.Repositories.Interfaces.Queries.IVentaQueries, Data.Queries.VentaQueries>();
            services.AddScoped<Data.Repositories.Interfaces.Queries.ITrasladoQueries, Data.Queries.TrasladoQueries>();
            services.AddScoped<Data.Repositories.Interfaces.Queries.ILogQueries, Data.Queries.LogQueries>();
            services.AddScoped<Data.Repositories.Interfaces.Queries.IInventarioQueries, Data.Queries.InventarioQueries>();
            // Productos
            services.AddScoped<IProductoRepository, ProductoRepository>();
            services.AddScoped<IProductoService, ProductoService>();
            // Marcas
            services.AddScoped<IMarcaRepository, MarcaRepository>();
            services.AddScoped<IMarcaService, MarcaService>();
            // Categorías
            services.AddScoped<ICategoriaProductoRepository, CategoriaProductoRepository>();
            services.AddScoped<ICategoriaProductoService, CategoriaProductoService>();
            // Inventarios
            services.AddScoped<IInventarioRepository, InventarioRepository>();
            services.AddScoped<IInventarioService, InventarioService>();
            // Promociones
            services.AddScoped<IPromocionRepository, PromocionRepository>();
            services.AddScoped<IPromocionService, PromocionService>();
            services.AddScoped<IProductoPromocionRepository, ProductoPromocionRepository>();
            services.AddScoped<IProductoPromocionService, ProductoPromocionService>();
            // Sucursales
            services.AddScoped<ISucursalRepository, SucursalRepository>();
            services.AddScoped<ISucursalService, SucursalService>();
            // Usuarios
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<IAccountStatusService, AccountStatusService>();
            services.AddScoped<ILogRepository, LogRepository>();
            services.AddScoped<ILogService, LogService>();
            // Clientes
            services.AddScoped<IClienteRepository, ClienteRepository>();
            services.AddScoped<IClienteService, ClienteService>();
            // Ventas
            services.AddScoped<IVentaRepository, VentaRepository>();
            services.AddScoped<IVentaService, VentaService>();
            services.AddScoped<IDetalleVentaRepository, DetalleVentaRepository>();
            services.AddScoped<IDetalleVentaService, DetalleVentaService>();
            // Traslados
            services.AddScoped<ITrasladoRepository, TrasladoRepository>();
            services.AddScoped<ITrasladoService, TrasladoService>();
            // Detalles Traslados
            services.AddScoped<IDetalleTrasladoRepository, DetalleTrasladoRepository>();
            services.AddScoped<IDetalleTrasladoService, DetalleTrasladoService>();

            return services;
        }
    }
}
