using Entities.Sucursales;

namespace Data.Repositories.Interfaces.Sucursales
{
    public interface ISucursalRepository
    {
        Task AgregarAsync(Sucursal sucursal);
        Task ActualizarAsync(Sucursal sucursal);
        Task ActivarAsync(int id);
        Task DesactivarAsync(int id);
        Task<bool> ExistePorIdAsync(int id);
        Task<bool> ExisteNombreAsync(string nombre, int? excluirId);
        Task<Sucursal?> ObtenerPorIdAsync(int id);
        IQueryable<Sucursal> ObtenerTodos();
    }
}
