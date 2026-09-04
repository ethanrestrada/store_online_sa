using Microsoft.EntityFrameworkCore;
using Business.DTOs;
using Business.Shared;
using Business.Utils;
using Business.Interfaces.Usuarios;
using Entities.Usuarios;
using Data.Repositories.Interfaces.Usuarios;

namespace Business.Services.Usuarios
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repository;

        public UsuarioService(IUsuarioRepository repository)
        {
            _repository = repository;
        }

        public async Task<UsuarioGetDTO?> Autenticar(LoginDTO usuarioDto)
        {
            if (string.IsNullOrWhiteSpace(usuarioDto.NombreUsuario))
                throw new ArgumentException("El nombre de usuario es obligatorio.");

            if (string.IsNullOrWhiteSpace(usuarioDto.Contrasena))
                throw new ArgumentException("La contraseña es obligatoria.");

            try
            {
                var usuario = await _repository.ObtenerPorNombreDeUsuarioAsync(usuarioDto.NombreUsuario);

                if (usuario is null)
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
            catch (ArgumentException) { throw; }
            catch (KeyNotFoundException) { throw; }
            catch (UnauthorizedAccessException) { throw; }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error al autenticar: {ex.Message}");
            }
        }

        public async Task AgregarAsync(UsuarioPostDTO usuarioDto)
        {
            try
            {
                await ValidarUsuario(usuarioDto);

                if (usuarioDto.SucursalID <= 0)
                    throw new ArgumentException("El ID de la Sucursal debe ser un número entero positivo.");

                if (string.IsNullOrWhiteSpace(usuarioDto.Contrasena))
                    throw new ArgumentException("La contraseña es obligatoria.");

                usuarioDto.Contrasena = PasswordHasher.HashPassword(usuarioDto.Contrasena.Trim());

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
            catch (ArgumentException ex)
            {
                throw new ArgumentException(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Error inesperado al agregar el Producto.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Ocurrió un error interno al agregar el Usuario.", ex);
            }
        }

        public async Task ActualizarAsync(int id, UsuarioAlterDTO usuarioDto)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del Usuario debe ser un número entero positivo.");

            if (!string.IsNullOrWhiteSpace(usuarioDto.Contrasena))
                usuarioDto.Contrasena = PasswordHasher.HashPassword(usuarioDto.Contrasena.Trim());

            try
            {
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
            catch (KeyNotFoundException ex)
            {
                throw new KeyNotFoundException(ex.Message);
            }
            catch (ArgumentException ex)
            {
                throw new ArgumentException(ex.Message);
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("idx_usuario_nombre_usuario") == true)
            {
                throw new InvalidOperationException("El nombre de usuario ya existe.");
            }
            catch (DbUpdateException ex)
            {
                throw new DbUpdateException("Error al actualizar el Usuario", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Ocurrió un error interno", ex);
            }
        }

        public async Task ActivarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del Usuario debe ser un número entero positivo.");

            try
            {
                bool existe = await _repository.ExistePorIdAsync(id);

                if (!existe)
                    throw new KeyNotFoundException($"El Usuario  no existe.");

                await _repository.ActivarAsync(id);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Error al activar el Usuario.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error: {ex.Message}");
            }
        }

        public async Task DesactivarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del Usuario debe ser un número entero positivo.");

            try
            {
                bool existe = await _repository.ExistePorIdAsync(id);

                if (!existe)
                    throw new KeyNotFoundException($"El Usuario  no existe.");

                await _repository.DesactivarAsync(id);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Error al desactivar el Usuario.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error: {ex.Message}");
            }
        }

        public async Task<UsuarioGetDTO?> ObtenerPorIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del Usuario debe ser un número entero positivo.");

            try
            {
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
                    }
                };
            }
            catch (DbUpdateException ex)
            {
                throw new DbUpdateException($"Error al obtener el Usuario : {ex.Message}");
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error: {ex.Message}");
            }
        }

        public async Task<List<Rol>> ObtenerRolesAsync()
        {
            try
            {
                return await _repository.ObtenerRolesAsync();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error al obtener los roles: {ex.Message}");
            }
        }

        public async Task<PagedResult<UsuarioPaginadoDTO>> ObtenerUsuariosPaginadosAsync(
            int sucursalId = 0,
            string filtro = "todos",
            int pageNumber = 1,
            int pageSize = 10,
            string orderBy = "nombre asc",
            string? busqueda = null)
        {
            try
            {
                var query = _repository.ObtenerTodos().Where(u => u.SucursalID == sucursalId);

                query = filtro.ToLower() switch
                {   
                    "activo" => query = query.Where(u => u.Activo == true),
                    "inactivo" => query = query.Where(u => u.Activo == false),
                    "administrador" => query = query.Where(u => u.Rol.Nombre.ToLower() == "administrador"),
                    "gerente" => query = query.Where(u => u.Rol.Nombre.ToLower() == "gerente"),
                    "recientes" => query.OrderByDescending(u => u.CreadoEl),
                    _ => query.OrderBy(u => u.Nombre)
                };

                if (!string.IsNullOrWhiteSpace(busqueda))
                {
                    query = query.Where(u => EF.Functions.Like(u.Nombre, $"%{busqueda}%"));
                }

                query = orderBy.ToLower() switch
                {
                    "nombre desc" => query.OrderByDescending(u => u.Nombre),
                    "rol asc" => query.OrderBy(u => u.Rol.Nombre),
                    "rol desc" => query.OrderByDescending(u => u.Rol.Nombre),
                    "creacion asc" => query.OrderBy(u => u.CreadoEl),
                    "creacion desc" => query.OrderByDescending(u => u.CreadoEl),
                    _ => query.OrderBy(u => u.Nombre)
                };

                var totalCount = await query.CountAsync();

                var items = await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var itemsDto = items.Select(u => new UsuarioPaginadoDTO
                {
                    UsuarioID = u.UsuarioID,
                    Nombre = u.Nombre,
                    NombreRol = u.Rol.Nombre,
                    ImagenUrl = u.ImagenUrl
                });

                return new PagedResult<UsuarioPaginadoDTO>
                {
                    Items = itemsDto,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al obtener los Usuarios", ex);
            }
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

            bool existeNombre = await _repository.ExisteNombreUsuarioAsync(usuario.Nombre, usuarioId);

            if (existeNombre)
                throw new ArgumentException($"Ya existe el nombre de usuario '{usuario.Nombre}'.");
        }
    }
}
