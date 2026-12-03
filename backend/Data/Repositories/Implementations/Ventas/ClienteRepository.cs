using Data.Repositories.Interfaces.Ventas;
using Entities.Usuarios;
using Entities.Ventas;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories.Implementations.Ventas
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly AppDbContext _context;

        public ClienteRepository(AppDbContext context)
        {
            _context = context;
        }


        public async Task AgregarAsync(Cliente cliente)
        {
            ArgumentNullException.ThrowIfNull(cliente);

            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Cliente cliente)
        {
            ArgumentNullException.ThrowIfNull(cliente);

            var clienteDb = await _context.Clientes.FirstOrDefaultAsync(c => c.ClienteID == cliente.ClienteID);

            if (clienteDb is null)
                throw new KeyNotFoundException("El cliente no existe.");

            if (!string.IsNullOrWhiteSpace(cliente.Contrasena))
                clienteDb.Contrasena = cliente.Contrasena;

            clienteDb.NombreUsuario = cliente.NombreUsuario;
            clienteDb.Nombre = cliente.Nombre;
            clienteDb.Direccion = cliente.Direccion;
            clienteDb.Email = cliente.Email;
            clienteDb.Telefono = cliente.Telefono;

            await _context.SaveChangesAsync();
        }

        public async Task ActivarAsync(int id)
        {
            await ActualizarEstadoAsync(id, true);
        }

        public async Task DesactivarAsync(int id)
        {
            await ActualizarEstadoAsync(id, false);
        }

        public async Task<bool> ExistePorIdAsync(int id)
        {
            return await _context.Clientes.AnyAsync(c => c.ClienteID == id);
        }

        public async Task<Cliente?> ObtenerPorIdAsync(int id)
        {
            return await _context.Clientes
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.ClienteID == id);
        }

        public async Task<Cliente?> ObtenerPorNombreDeUsuarioAsync(string nombreUsuario)
        {
            return await _context.Clientes
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.NombreUsuario == nombreUsuario);
        }

        public IQueryable<Cliente> ObtenerTodos()
        {
            return _context.Clientes.AsQueryable();
        }

        private async Task ActualizarEstadoAsync(int id, bool nuevoEstado)
        {
            var clienteParcial = new Cliente { ClienteID = id, Activo = nuevoEstado };

            _context.Clientes.Attach(clienteParcial);
            _context.Entry(clienteParcial).Property(c => c.Activo).IsModified = true;

            await _context.SaveChangesAsync();
        }
    }
}
