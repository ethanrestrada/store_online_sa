using Entities.Ventas;

namespace Data.Repositories.Interfaces.Ventas
{
    public interface IVentaRepository
    {
        Task AgregarAsync(Venta venta);
        Task ActualizarAsync(Venta venta);
        Task CambiarEstadoAsync(int id, string estado);
        Task<bool> ExistePorIdAsync(int id);
        Task<Venta?> ObtenerPorIdAsync(int id);
        Task<List<Venta>> ObtenerParaCliente(int clienteId);
        IQueryable<Venta> ObtenerTodos();
        Task<int> ContarVentasPorAnioAsync(int anio);
        Task RegistrarLogVenta(
            string accion,
            string observacion,
            int usuarioId,
            int sucursalId,
            int ventaId);
    }
}
