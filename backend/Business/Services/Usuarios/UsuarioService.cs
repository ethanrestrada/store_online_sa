using Data.Repositories.Interfaces.Queries;
using Common.Shared;
using Common.DTOs;
using Business.Utils;
using Business.Interfaces.Usuarios;
using Entities.Usuarios;
using Data.Repositories.Interfaces.Usuarios;

namespace Business.Services.Usuarios
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioQueries _queries;
        private readonly IUsuarioRepository _repository;

        public UsuarioService(IUsuarioRepository repository, IUsuarioQueries queries)
        {
            _queries = queries;
            _repository = repository;
        }

        public async Task<UsuarioGetDTO?> Autenticar(LoginDTO usuarioDto)
        {
            if (string.IsNullOrWhiteSpace(usuarioDto.NombreUsuario))
                throw new ArgumentException("El nombre de usuario es obligatorio.");

            if (string.IsNullOrWhiteSpace(usuarioDto.Contrasena))
                throw new ArgumentException("La contraseña es obligatoria.");

            var usuario = await _repository.ObtenerPorNombreDeUsuarioAsync(usuarioDto.NombreUsuario);

            if (usuario is null || !usuario.Activo)
                throw new UnauthorizedAccessException("Credenciales inválidas.");

            if (!PasswordHasher.VerifyPassword(usuarioDto.Contrasena, usuario.Contrasena))
                throw new UnauthorizedAccessException("Credenciales inválidas.");

            await _repository.RegistrarInicioSesion(usuario.UsuarioID, usuario.Sucursal.SucursalID, usuario.Nombre);

            return new UsuarioGetDTO
            {
                UsuarioID = usuario.UsuarioID,
                Nombre = usuario.Nombre,
                NombreUsuario = usuario.NombreUsuario,
                Email = usuario.Email,
                ImagenUrl = usuario.ImagenUrl,
                Activo = usuario.Activo,
                Sucursal = new SucursalUsuarioLogin
                {
                    SucursalID = usuario.Sucursal.SucursalID,
                    Nombre = usuario.Sucursal.Nombre
                },
                Rol = new Rol
                {
                    RolID = usuario.RolID,
                    Nombre = usuario.Rol.Nombre
                }
            };

        }

        public async Task AgregarAsync(UsuarioPostDTO usuarioDto)
        {
            await ValidarUsuario(usuarioDto);

            if (usuarioDto.SucursalID <= 0)
                throw new ArgumentException("El ID de la Sucursal debe ser un número entero positivo.");

            if (string.IsNullOrWhiteSpace(usuarioDto.Contrasena))
                throw new ArgumentException("La contraseña es obligatoria.");

            usuarioDto.Contrasena = PasswordHasher.HashPassword(PasswordRules.Normalize(usuarioDto.Contrasena, required: true));

            var usuario = new Usuario
            {
                Nombre = usuarioDto.Nombre.Trim(),
                NombreUsuario = usuarioDto.NombreUsuario.Trim(),
                Contrasena = usuarioDto.Contrasena,
                Email = usuarioDto.Email.Trim(),
                ImagenUrl = usuarioDto.ImagenUrl.Trim(),
                RolID = usuarioDto.RolID,
                SucursalID = usuarioDto.SucursalID,
                Activo = true,
                CreadoEl = DateTime.UtcNow,
            };

            await _repository.AgregarAsync(usuario);

        }

        public async Task ActualizarAsync(int id, UsuarioAlterDTO usuarioDto)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del Usuario debe ser un número entero positivo.");

            if (!string.IsNullOrWhiteSpace(usuarioDto.Contrasena))
                usuarioDto.Contrasena = PasswordHasher.HashPassword(PasswordRules.Normalize(usuarioDto.Contrasena, required: false));

            await ValidarUsuario(usuarioDto, id);

            bool existe = await _repository.ExistePorIdAsync(id);

            if (!existe)
                throw new KeyNotFoundException($"El Usuario no existe.");

            var usuario = new Usuario
            {
                UsuarioID = id,
                Nombre = usuarioDto.Nombre.Trim(),
                NombreUsuario = usuarioDto.NombreUsuario.Trim(),
                Contrasena = usuarioDto.Contrasena ?? "",
                Email = usuarioDto.Email.Trim(),
                ImagenUrl = usuarioDto.ImagenUrl.Trim(),
                RolID = usuarioDto.RolID,
            };

            await _repository.ActualizarAsync(usuario);

        }

        public async Task ActivarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del Usuario debe ser un número entero positivo.");

            bool existe = await _repository.ExistePorIdAsync(id);

            if (!existe)
                throw new KeyNotFoundException($"El Usuario  no existe.");

            await _repository.ActivarAsync(id);

        }

        public async Task DesactivarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del Usuario debe ser un número entero positivo.");

            bool existe = await _repository.ExistePorIdAsync(id);

            if (!existe)
                throw new KeyNotFoundException($"El Usuario  no existe.");

            await _repository.DesactivarAsync(id);

        }

        public async Task<UsuarioGetDTO?> ObtenerPorIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del Usuario debe ser un número entero positivo.");

            var usuario = await _repository.ObtenerPorIdAsync(id);

            if (usuario is null)
                throw new KeyNotFoundException($"El Usuario no existe.");

            return new UsuarioGetDTO
            {
                UsuarioID = usuario.UsuarioID,
                Nombre = usuario.Nombre,
                NombreUsuario = usuario.NombreUsuario,
                Email = usuario.Email,
                ImagenUrl = usuario.ImagenUrl,
                Activo = usuario.Activo,
                Rol = new Rol
                {
                    RolID = usuario.RolID,
                    Nombre = usuario.Rol.Nombre
                },
                Sucursal = new SucursalUsuarioLogin
                {
                    SucursalID = usuario.Sucursal.SucursalID,
                    Nombre = usuario.Sucursal.Nombre
                }
            };

        }

        public async Task<List<Rol>> ObtenerRolesAsync()
        {
            return await _repository.ObtenerRolesAsync();

        }

        public async Task<PagedResult<UsuarioPaginadoDTO>> ObtenerUsuariosPaginadosAsync(
            int sucursalId = 0,
            string filtro = "todos",
            int pageNumber = 1,
            int pageSize = 10,
            string orderBy = "nombre asc",
            string? busqueda = null)
        {
            return await _queries.ObtenerUsuariosPaginadosAsync(sucursalId, filtro, pageNumber, pageSize, orderBy, busqueda);
        }

        private async Task ValidarUsuario(UsuarioAlterDTO? usuario, int? usuarioId = null)
        {
            ArgumentNullException.ThrowIfNull(usuario);

            if (string.IsNullOrWhiteSpace(usuario.Nombre))
                throw new ArgumentException("El nombre del Usuario es obligatorio.");

            if (string.IsNullOrWhiteSpace(usuario.NombreUsuario))
                throw new ArgumentException("La dirección del Usuario es obligatorio.");

            if (string.IsNullOrWhiteSpace(usuario.Email))
                throw new ArgumentException("El teléfono del Usuario es obligatorio.");

            if (string.IsNullOrWhiteSpace(usuario.ImagenUrl))
                usuario.ImagenUrl = "default_url";

            try
            {
                var email = new System.Net.Mail.MailAddress(usuario.Email);
                if (email.Address != usuario.Email)
                    throw new ArgumentException("El email no tiene un formato válido.");
            }
            catch
            {
                throw new ArgumentException("El email no tiene un formato válido.");
            }

            bool existeNombre = await _repository.ExisteNombreUsuarioAsync(usuario.NombreUsuario.Trim(), usuarioId);

            if (existeNombre)
                throw new Common.Shared.ConflictException($"Ya existe el nombre de usuario '{usuario.NombreUsuario}'.");
        }
    }
}
