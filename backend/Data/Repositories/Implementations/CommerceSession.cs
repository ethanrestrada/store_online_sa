using System.Data;
using Data.Repositories.Interfaces;
using Entities.Productos;
using Entities.Sucursales;
using Entities.Ventas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Data.Repositories.Implementations;

public sealed class CommerceSession(AppDbContext db, ILogger<CommerceSession> logger) : ICommerceSession
{
    private const int MaxAttempts = 8;

    public async Task ExecuteAsync(Func<Task> operation)
    {
        ArgumentNullException.ThrowIfNull(operation);
        if (db.Database.CurrentTransaction is not null)
        {
            await operation();
            return;
        }
        for (var attempt = 0; ; attempt++)
        {
            var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            try
            {
                await operation();
                await db.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                var cleanedUp = await DisposeFailedTransactionAsync(transaction);
                db.ChangeTracker.Clear();
                if (!cleanedUp || attempt >= MaxAttempts - 1 || !IsRetryable(ex))
                    throw;

                logger.LogInformation("Reintentando transacción completa; intento {Attempt} de {MaxAttempts}.", attempt + 2, MaxAttempts);
                var delay = Math.Min(1000, 25 * (1 << attempt)) + Random.Shared.Next(25, 100);
                await Task.Delay(TimeSpan.FromMilliseconds(delay));
                continue;
            }

            // A failure after a successful commit must never replay the operation.
            await transaction.DisposeAsync();
            return;
        }
    }

    private async Task<bool> DisposeFailedTransactionAsync(IDbContextTransaction transaction)
    {
        try
        {
            // Npgsql disposal rolls back only pending transactions. A failed commit
            // may already have ended the transaction, making explicit rollback invalid.
            await transaction.DisposeAsync();
            return true;
        }
        catch (Exception cleanupError)
        {
            // Preserve the operation's exception and avoid retrying on an unsafe context.
            logger.LogWarning(cleanupError, "No fue posible liberar la transacción fallida; no se reintentará.");
            return false;
        }
    }
    private static bool IsRetryable(Exception ex) =>
        ex is PostgresException { SqlState: "40001" or "40P01" } ||
        ex.InnerException is not null && IsRetryable(ex.InnerException);
    public Task<Venta?> SaleAsync(int id) => db.Ventas.Include(v => v.Detalles).ThenInclude(d => d.Producto)
        .Include(v => v.Cliente).Include(v => v.Usuario).SingleOrDefaultAsync(v => v.VentaID == id);
    public Task<Traslado?> TransferAsync(int id) => db.Traslados.Include(t => t.Detalles)
        .SingleOrDefaultAsync(t => t.TrasladoID == id);
    public Task<Producto?> ProductAsync(int id) => db.Productos.Include(p => p.PromocionProductos)
        .ThenInclude(p => p.Promocion).SingleOrDefaultAsync(p => p.ProductoID == id);
    public Task<Inventario?> InventoryAsync(int productId, int branchId) => db.Inventarios
        .SingleOrDefaultAsync(i => i.ProductoID == productId && i.SucursalID == branchId);
    public Task<DetalleVenta?> SaleLineAsync(int id) => db.DetallesVenta.SingleOrDefaultAsync(d => d.DetalleVentaID == id);
    public Task<bool> ActiveBranchAsync(int id) => db.Sucursales.AnyAsync(s => s.SucursalID == id && s.Activo);
    public Task<bool> ActiveCustomerAsync(int id) => db.Clientes.AnyAsync(c => c.ClienteID == id && c.Activo);
    public async Task AddSaleAsync(Venta sale)
    {
        db.Ventas.Add(sale);
        await db.SaveChangesAsync();
    }
    public async Task AddTransferAsync(Traslado transfer)
    {
        db.Traslados.Add(transfer);
        await db.SaveChangesAsync();
    }
    public void AddInventory(Inventario inventory) => db.Inventarios.Add(inventory);
    public void AddLog(Entities.Usuarios.Log log) => db.Logs.Add(log);
    public async Task SaveAsync() => await db.SaveChangesAsync();
}