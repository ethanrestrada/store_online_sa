using Common.Shared;
using Entities.Pedidos;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories.Implementations;

public sealed class PedidoRepository(AppDbContext db)
{
    private IQueryable<Pedido> Query => db.Pedidos.Include(p => p.Detalles).Include(p => p.Cliente).Include(p => p.Sucursal);
    public Task<Pedido?> ObtenerAsync(int id) => Query.SingleOrDefaultAsync(p => p.PedidoID == id);
    public Task<Pedido?> PorSolicitudAsync(int clienteId, Guid solicitudId) => Query.SingleOrDefaultAsync(p => p.ClienteID == clienteId && p.SolicitudID == solicitudId);
    public async Task AgregarAsync(Pedido pedido)
    {
        db.Pedidos.Add(pedido);
        await db.SaveChangesAsync();
    }
    public async Task<PagedResult<Pedido>> ListarAsync(int? cliente, int? sucursal, string? estado, int page, int size,
        Common.DTOs.DocumentoFiltrosDTO? filtros = null)
    {
        var query = Query.AsNoTracking();
        if (cliente.HasValue)
            query = query.Where(p => p.ClienteID == cliente);
        if (sucursal.HasValue)
            query = query.Where(p => p.SucursalID == sucursal);
        if (estado is not null)
            query = query.Where(p => p.Estado == estado);
        if (!string.IsNullOrWhiteSpace(filtros?.Busqueda))
        {
            var term = filtros.Busqueda.Trim().ToLowerInvariant();
            var id = int.TryParse(term.TrimStart('#'), out var number) ? number : 0;
            query = query.Where(p => p.PedidoID == id || p.Cliente.Nombre.ToLower().Contains(term));
        }
        if (filtros?.DesdeUtc is { } desde)
            query = query.Where(p => p.Fecha >= desde);
        if (filtros?.HastaUtcExclusiva is { } hasta)
            query = query.Where(p => p.Fecha < hasta);
        return new PagedResult<Pedido>
        {
            TotalCount = await query.CountAsync(),
            PageNumber = page,
            PageSize = size,
            Items = await query.OrderByDescending(p => p.PedidoID).Skip((page - 1) * size).Take(size).ToArrayAsync()
        };
    }
}