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
        public DbSet<Entities.Pedidos.Pedido> Pedidos { get; set; } = null!;

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            try { return await base.SaveChangesAsync(cancellationToken); }
            catch (DbUpdateException ex) when (ex.InnerException is Npgsql.PostgresException { SqlState: "23505" })
            { throw new Common.Shared.ConflictException("Ya existe un registro con la misma clave única."); }
            catch (DbUpdateException ex) when (ex.InnerException is Npgsql.PostgresException { SqlState: "23503" })
            { throw new ArgumentException("Uno de los registros relacionados no existe o está en uso.", ex); }
            catch (DbUpdateException ex)
            { throw new Common.Shared.PersistenceException("No fue posible guardar los cambios.", ex); }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var pedido = modelBuilder.Entity<Entities.Pedidos.Pedido>();
            pedido.ToTable("pedido", t => {
                t.HasCheckConstraint("ck_pedido_estado", "estado IN ('PENDIENTE', 'CONVERTIDO', 'ANULADO')");
                t.HasCheckConstraint("ck_pedido_total", "total_estimado >= 0");
            });
            pedido.HasIndex(p => new { p.ClienteID, p.SolicitudID }).IsUnique();
            pedido.HasIndex(p => p.VentaID).IsUnique();
            pedido.HasOne(p => p.Cliente).WithMany().HasForeignKey(p => p.ClienteID).OnDelete(DeleteBehavior.Restrict);
            pedido.HasOne(p => p.Sucursal).WithMany().HasForeignKey(p => p.SucursalID).OnDelete(DeleteBehavior.Restrict);
            pedido.HasOne(p => p.Venta).WithMany().HasForeignKey(p => p.VentaID).OnDelete(DeleteBehavior.Restrict);
            pedido.HasMany(p => p.Detalles).WithOne().HasForeignKey(p => p.PedidoID);
            var detalle = modelBuilder.Entity<Entities.Pedidos.DetallePedido>();
            detalle.ToTable("detalle_pedido", t => t.HasCheckConstraint("ck_detalle_pedido_cantidad", "cantidad > 0"));
            detalle.HasIndex(d => new { d.PedidoID, d.ProductoID }).IsUnique();
            detalle.HasOne<Producto>().WithMany().HasForeignKey(d => d.ProductoID).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Inventario>().HasIndex(i => new { i.ProductoID, i.SucursalID }).IsUnique();
            modelBuilder.Entity<Venta>().HasIndex(v => v.Serie).IsUnique();
            modelBuilder.Entity<Traslado>().HasIndex(t => t.Serie).IsUnique();
            modelBuilder.Entity<PromocionProducto>().HasIndex(p => new { p.ProductoID, p.PromocionID }).IsUnique();
            modelBuilder.Entity<Usuario>().HasIndex(u => u.NombreUsuario).IsUnique();
            modelBuilder.Entity<Cliente>().HasIndex(c => c.NombreUsuario).IsUnique();
            modelBuilder.Entity<Producto>().HasIndex(p => p.Sku).IsUnique();
            modelBuilder.Entity<Marca>().HasIndex(m => m.Nombre).IsUnique();
            modelBuilder.Entity<CategoriaProducto>().HasIndex(c => c.Nombre).IsUnique();
            modelBuilder.Entity<Promocion>().HasIndex(p => p.Nombre).IsUnique();
            modelBuilder.Entity<Inventario>().ToTable("inventario", table =>
                table.HasCheckConstraint("ck_inventario_stock_nonnegative", "stock >= 0"));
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
