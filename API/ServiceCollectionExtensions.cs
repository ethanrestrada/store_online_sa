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
