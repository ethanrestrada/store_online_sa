using Entities.Carrito;

namespace Data.Repositories.Interfaces.Carritos
{
    public interface ICarritoRepository
    {
        Task AgregarAsync(Carrito carrito);
        Task ActualizarAsync(Carrito carrito);
        Task<bool> ExistePorCliente(int clienteId);
        Task<Carrito?> ObtenerPorCliente(int clienteId);
    }
}
