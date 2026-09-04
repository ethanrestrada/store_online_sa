using Microsoft.EntityFrameworkCore;
using Entities.Productos;
using Entities.Ventas;
using Entities.Usuarios;
using Entities.Sucursales;
using Entities.Carrito;
using Entities.Cotizaciones;

namespace Data
{
    public class AppDbContext : DbContext
    {
        // Productos
        public DbSet<Producto> Productos { get; set; } = null!;
        public DbSet<Marca> Marcas { get; set; } = null!;
        public DbSet<CategoriaProducto> Categorias { get; set; } = null!;
        public DbSet<Inventario> Inventarios { get; set; } = null!;
        public DbSet<Promocion> Promociones { get; set; } = null!;
        public DbSet<PromocionProducto> ProductosPromocion { get; set; } = null!;
        // Ventas
        public DbSet<Cliente> Clientes { get; set; } = null!;
        public DbSet<Venta> Ventas { get; set; } = null!;
        public DbSet<DetalleVenta> DetallesVenta { get; set; } = null!;
        // Usuarios
        public DbSet<Usuario> Usuarios { get; set; } = null!;
        public DbSet<Log> Logs { get; set; } = null!;
        public DbSet<Rol> Roles { get; set; } = null!;
        // Sucursales
        public DbSet<Sucursal> Sucursales { get; set; } = null!;
        public DbSet<Traslado> Traslados { get; set; } = null!;
        public DbSet<DetalleTraslado> DetalleTraslados { get; set; } = null!;
        //Carrito
        public DbSet<Carrito> Carritos { get; set; } = null!;
        // Cotizaciones
        public DbSet<Cotizacion> Cotizaciones { get; set; } = null!;

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //
            modelBuilder.Entity<Producto>().ToTable("producto");
            modelBuilder.Entity<Marca>().ToTable("marca");
            modelBuilder.Entity<CategoriaProducto>().ToTable("categoria_producto");
            modelBuilder.Entity<Inventario>().ToTable("inventario");
            modelBuilder.Entity<Promocion>().ToTable("promocion");
            modelBuilder.Entity<PromocionProducto>().ToTable("promocion_producto");
            // Sucursales
            modelBuilder.Entity<Sucursal>().ToTable("sucursal");
            modelBuilder.Entity<Traslado>().ToTable("traslado");
            modelBuilder.Entity<DetalleTraslado>().ToTable("detalle_traslado");
            //
            modelBuilder.Entity<Usuario>().ToTable("usuario");
            modelBuilder.Entity<Rol>().ToTable("rol");
            modelBuilder.Entity<Log>().ToTable("log");
            //
            modelBuilder.Entity<Cliente>().ToTable("cliente");
            modelBuilder.Entity<Venta>().ToTable("venta");
            modelBuilder.Entity<DetalleVenta>().ToTable("detalle_venta");
            //
            modelBuilder.Entity<Carrito>().ToTable("carrito");
            //
            modelBuilder.Entity<Cotizacion>().ToTable("cotizacion");
        }
    }
}
