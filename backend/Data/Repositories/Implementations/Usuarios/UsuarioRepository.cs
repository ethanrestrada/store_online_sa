using Microsoft.EntityFrameworkCore;
using Entities.Usuarios;
using Data.Repositories.Interfaces.Usuarios;

namespace Data.Repositories.Implementations.Usuarios
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly AppDbContext _context;

        public UsuarioRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AgregarAsync(Usuario usuario)
        {
            ArgumentNullException.ThrowIfNull(usuario);

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Usuario usuario)
        {
            ArgumentNullException.ThrowIfNull(usuario);

            var usuarioDb = await _context.Usuarios.FirstOrDefaultAsync(u => u.UsuarioID == usuario.UsuarioID);

            if (usuarioDb is null)
                throw new KeyNotFoundException($"El Usuario no existe.");

            if (!string.IsNullOrWhiteSpace(usuario.Contrasena))
                usuarioDb.Contrasena = usuario.Contrasena;

            usuarioDb.Nombre = usuario.Nombre;
            usuarioDb.NombreUsuario = usuario.NombreUsuario;
            usuarioDb.Email = usuario.Email;
            usuarioDb.RolID = usuario.RolID;
            usuarioDb.ImagenUrl = usuario.ImagenUrl;

            await _context.SaveChangesAsync();
        }

        public async Task ActivarAsync(int id)
        {
            await ActualizarEstado(id, true);
        }

        public async Task DesactivarAsync(int id)
        {
            await ActualizarEstado(id, false);
        }

        public async Task<bool> ExistePorIdAsync(int id)
        {
            return await _context.Usuarios.AnyAsync(u => u.UsuarioID == id);
        }

        public Task<bool> ExisteNombreUsuarioAsync(string nombreUsuario, int? excluirId)
        {
            var query = _context.Usuarios.AsQueryable();

            if (excluirId.HasValue)
                query = query.Where(u => u.UsuarioID != excluirId.Value);

            return query.AnyAsync(u => u.NombreUsuario == nombreUsuario);
        }

        public async Task<Usuario?> ObtenerPorNombreDeUsuarioAsync(string nombreUsuario)
        {
            return await _context.Usuarios
                .AsNoTracking()
                .Include(u => u.Rol)
                .Include(u => u.Sucursal)
                .FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario);
        }

        public async Task<Usuario?> ObtenerPorIdAsync(int id)
        {
            return await _context.Usuarios
                .AsNoTracking()
                .Include(u => u.Rol)
                .Include(u => u.Sucursal)
                .FirstOrDefaultAsync(u => u.UsuarioID == id);
        }

        public IQueryable<Usuario> ObtenerTodos()
        {
            return _context.Usuarios
                .AsNoTracking()
                .Include(u => u.Rol)
                .AsQueryable();
        }

        public async Task<List<Rol>> ObtenerRolesAsync()
        {
            return await _context.Roles.ToListAsync();
        }

        public async Task RegistrarInicioSesion(int usuarioId, int sucursalId, string nombreUsuario)
        {
            var log = new Log
            {
                Fecha = DateTime.UtcNow,
                Accion = "Inicio de sesión",
                Observacion = $"'{nombreUsuario}' accedió al sistema.",
                SucursalID = sucursalId,
                UsuarioID = usuarioId,
                VentaID = null,
            };

            _context.Logs.Add(log);
            await _context.SaveChangesAsync();
        }

        private async Task ActualizarEstado(int id, bool nuevoEstado)
        {
            var usuarioParcial = new Usuario { UsuarioID = id, Activo = nuevoEstado };

            _context.Usuarios.Attach(usuarioParcial);
            _context.Entry(usuarioParcial).Property(s => s.Activo).IsModified = true;

            await _context.SaveChangesAsync();
        }

    }
}
