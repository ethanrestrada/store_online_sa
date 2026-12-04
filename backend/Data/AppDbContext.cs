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
            try
            {
                return await base.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (ex.InnerException is Npgsql.PostgresException { SqlState: "23505" })
            {
                throw new Common.Shared.ConflictException("Ya existe un registro con la misma clave única.");
            }
            catch (DbUpdateException ex) when (ex.InnerException is Npgsql.PostgresException { SqlState: "23503" })
            {
                throw new ArgumentException("Uno de los registros relacionados no existe o está en uso.", ex);
            }
            catch (DbUpdateException ex)
            {
                throw new Common.Shared.PersistenceException("No fue posible guardar los cambios.", ex);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Productos
            modelBuilder.Entity<Producto>(entity =>
            {
                entity.ToTable("producto");

                entity.HasIndex(p => p.Sku)
                    .IsUnique();
            });

            modelBuilder.Entity<Marca>(entity =>
            {
                entity.ToTable("marca");

                entity.HasIndex(m => m.Nombre)
                    .IsUnique();
            });

            modelBuilder.Entity<CategoriaProducto>(entity =>
            {
                entity.ToTable("categoria_producto");

                entity.HasIndex(c => c.Nombre)
                    .IsUnique();
            });

            modelBuilder.Entity<Inventario>(entity =>
            {
                entity.ToTable("inventario", table =>
                {
                    table.HasCheckConstraint("ck_inventario_stock_nonnegative", "stock >= 0");
                });

                entity.HasIndex(i => new { i.ProductoID, i.SucursalID })
                    .IsUnique();
            });

            modelBuilder.Entity<Promocion>(entity =>
            {
                entity.ToTable("promocion");

                entity.HasIndex(p => p.Nombre)
                    .IsUnique();
            });

            modelBuilder.Entity<PromocionProducto>(entity =>
            {
                entity.ToTable("promocion_producto");

                entity.HasIndex(p => new { p.ProductoID, p.PromocionID })
                    .IsUnique();
            });

            // Ventas
            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.ToTable("cliente");

                entity.HasIndex(c => c.NombreUsuario)
                    .IsUnique();
            });

            modelBuilder.Entity<Venta>(entity =>
            {
                entity.ToTable("venta");

                entity.HasIndex(v => v.Serie)
                    .IsUnique();
            });

            modelBuilder.Entity<DetalleVenta>().ToTable("detalle_venta");

            // Usuarios
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("usuario");

                entity.HasIndex(u => u.NombreUsuario)
                    .IsUnique();
            });

            modelBuilder.Entity<Rol>().ToTable("rol");
            modelBuilder.Entity<Log>().ToTable("log");

            // Sucursales
            modelBuilder.Entity<Sucursal>().ToTable("sucursal");

            modelBuilder.Entity<Traslado>(entity =>
            {
                entity.ToTable("traslado");

                entity.HasIndex(t => t.Serie)
                    .IsUnique();
            });

            modelBuilder.Entity<DetalleTraslado>().ToTable("detalle_traslado");

            // Carrito
            modelBuilder.Entity<Carrito>().ToTable("carrito");

            // Cotizaciones
            modelBuilder.Entity<Cotizacion>().ToTable("cotizacion");

            // Pedidos
            modelBuilder.Entity<Entities.Pedidos.Pedido>(entity =>
            {
                entity.ToTable("pedido", table =>
                {
                    table.HasCheckConstraint("ck_pedido_estado", "estado IN ('PENDIENTE', 'CONVERTIDO', 'ANULADO')");
                    table.HasCheckConstraint("ck_pedido_total", "total_estimado >= 0");
                });

                entity.HasIndex(p => new { p.ClienteID, p.SolicitudID })
                    .IsUnique();

                entity.HasIndex(p => p.VentaID)
                    .IsUnique();

                entity.HasOne(p => p.Cliente)
                    .WithMany()
                    .HasForeignKey(p => p.ClienteID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.Sucursal)
                    .WithMany()
                    .HasForeignKey(p => p.SucursalID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.Venta)
                    .WithMany()
                    .HasForeignKey(p => p.VentaID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(p => p.Detalles)
                    .WithOne()
                    .HasForeignKey(p => p.PedidoID);
            });

            modelBuilder.Entity<Entities.Pedidos.DetallePedido>(entity =>
            {
                entity.ToTable("detalle_pedido", table =>
                {
                    table.HasCheckConstraint("ck_detalle_pedido_cantidad", "cantidad > 0");
                });

                entity.HasIndex(d => new { d.PedidoID, d.ProductoID })
                    .IsUnique();

                entity.HasOne<Producto>()
                    .WithMany()
                    .HasForeignKey(d => d.ProductoID)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
