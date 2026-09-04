using Business.DTOs;
using Business.Interfaces.Ventas;
using Business.Shared;
using Business.Utils;
using Data.Repositories.Interfaces.Ventas;
using Entities.Ventas;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace Business.Services.Ventas
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _repository;
        private readonly IConfiguration _config;


        public ClienteService(IClienteRepository repository, IConfiguration config)
        {
            _repository = repository;
            _config = config;
        }

        public async Task<ClienteLoginDTO?> Autenticar(LoginDTO login)
        {
            if (string.IsNullOrWhiteSpace(login.NombreUsuario))
                throw new ArgumentException("El nombre de usuario es obligatorio.");

            if (string.IsNullOrWhiteSpace(login.Contrasena))
                throw new ArgumentException("La contraseña es obligatoria.");

            try
            {
                var usuario = await _repository.ObtenerPorNombreDeUsuarioAsync(login.NombreUsuario);

                if (usuario is null)
                    throw new UnauthorizedAccessException("Credenciales inválidas.");

                if (!PasswordHasher.VerifyPassword(login.Contrasena, usuario.Contrasena))
                    throw new UnauthorizedAccessException("Credenciales inválidas.");

                return new ClienteLoginDTO
                {
                    ClienteID = usuario.ClienteID,
                    Nombre = usuario.Nombre,
                    Direccion = usuario.Direccion,
                    Email = usuario.Email,
                    Telefono = usuario.Telefono,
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

        public async Task AgregarAsync(ClienteDTO clienteDto)
        {
            try
            {
                ValidarCliente(clienteDto);

                if (string.IsNullOrWhiteSpace(clienteDto.Contrasena))
                    throw new ArgumentException("La contraseña es obligatoria.");
                
                if (string.IsNullOrWhiteSpace(clienteDto.NombreUsuario))
                    throw new ArgumentException("El nombre de usuario es obligatorio.");

                clienteDto.Contrasena = PasswordHasher.HashPassword(clienteDto.Contrasena.Trim());

                var cliente = new Cliente
                {
                    Nombre = clienteDto.Nombre.Trim(),
                    Direccion = clienteDto.Direccion.Trim(),
                    Telefono = clienteDto.Telefono.Trim(),
                    Email = clienteDto.Email.Trim(),
                    ImagenUrl = "https://nwsuezrjwffiuaftiwhj.supabase.co/storage/v1/object/public/iamges/usuarios/user.svg",
                    FechaRegistro = DateTime.UtcNow,
                    NombreUsuario = clienteDto.NombreUsuario.Trim(),
                    Contrasena = clienteDto.Contrasena,
                    Activo = true
                };

                await _repository.AgregarAsync(cliente);
            }
            catch (ArgumentException ex)
            {
                throw new ArgumentException(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("fk_producto_categoria") == true)
            {
                throw new InvalidOperationException("La Categoría especificada no existe. Verifique el ID de la categoría.");
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("fk_producto_marca") == true)
            {
                throw new InvalidOperationException("La Marca especificada no existe. Verifique el ID de la marca.");
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Error inesperado al agregar el Producto.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Ocurrió un error interno al agregar el Producto.", ex);
            }
        }

        public async Task<(int ClienteID, string Token)> AgregarConTokenAsync(ClienteDTO clienteDto)
        {
            try
            {
                ValidarCliente(clienteDto);

                if (string.IsNullOrWhiteSpace(clienteDto.Contrasena))
                    throw new ArgumentException("La contraseña es obligatoria.");

                if (string.IsNullOrWhiteSpace(clienteDto.NombreUsuario))
                    throw new ArgumentException("El nombre de usuario es obligatorio.");

                clienteDto.Contrasena = PasswordHasher.HashPassword(clienteDto.Contrasena.Trim());

                var cliente = new Cliente
                {
                    Nombre = clienteDto.Nombre.Trim(),
                    Direccion = clienteDto.Direccion.Trim(),
                    Telefono = clienteDto.Telefono.Trim(),
                    Email = clienteDto.Email.Trim(),
                    ImagenUrl = "https://nwsuezrjwffiuaftiwhj.supabase.co/storage/v1/object/public/iamges/user.svg",
                    FechaRegistro = DateTime.UtcNow,
                    NombreUsuario = clienteDto.NombreUsuario.Trim(),
                    Contrasena = clienteDto.Contrasena,
                    Activo = true
                };

                await _repository.AgregarAsync(cliente);

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Secret"]!));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: _config["Jwt:Issuer"],
                    audience: _config["Jwt:Audience"],
                    expires: DateTime.Now.AddHours(12),
                    signingCredentials: creds
                );

                string tokenString = new JwtSecurityTokenHandler().WriteToken(token);

                return (cliente.ClienteID, tokenString);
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
                throw new InvalidOperationException("Error inesperado al agregar el Cliente.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Ocurrió un error interno al agregar el Cliente.", ex);
            }
        }


        public async Task ActualizarAsync(int id, ClienteDTO clienteDto)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del Cliente debe ser un número entero positivo.");

            if (!string.IsNullOrWhiteSpace(clienteDto.Contrasena))
                clienteDto.Contrasena = PasswordHasher.HashPassword(clienteDto.Contrasena.Trim());

            try
            {
                ValidarCliente(clienteDto);

                bool existe = await _repository.ExistePorIdAsync(id);

                if (!existe)
                    throw new KeyNotFoundException($"El Cliente no existe.");

                var cliente = new Cliente
                {
                    ClienteID = id,
                    Nombre = clienteDto.Nombre.Trim(),
                    Direccion = clienteDto.Direccion.Trim(),
                    Telefono = clienteDto.Telefono.Trim(),
                    Email = clienteDto.Email.Trim(),
                    NombreUsuario = clienteDto.NombreUsuario.Trim(),
                    Contrasena = clienteDto.Contrasena ?? "",

                };

                await _repository.ActualizarAsync(cliente);
            }
            catch (KeyNotFoundException ex)
            {
                throw new KeyNotFoundException(ex.Message);
            }
            catch (ArgumentException ex)
            {
                throw new ArgumentException(ex.Message);
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("fk_producto_categoria") == true)
            {
                throw new InvalidOperationException("La Categoría especificada no existe. Verifique el ID de la categoría.");
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("fk_producto_marca") == true)
            {
                throw new InvalidOperationException("La Marca especificada no existe. Verifique el ID de la marca.");
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Error inesperado al actualizar el Producto.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Ocurrió un error interno al actualizar el Producto.", ex);
            }
        }

        public async Task ActivarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del Cliente debe ser un número entero positivo.");

            try
            {
                bool existe = await _repository.ExistePorIdAsync(id);

                if (!existe)
                    throw new KeyNotFoundException($"El Cliente no existe.");

                await _repository.ActivarAsync(id);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Error al activar el Cliente", ex);
            }
        }

        public async Task DesactivarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del Cliente debe ser un número entero positivo.");

            try
            {
                bool existe = await _repository.ExistePorIdAsync(id);

                if (!existe)
                    throw new KeyNotFoundException($"El Cliente no existe.");

                await _repository.DesactivarAsync(id);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Error al desactivar el Cliente", ex);
            }
        }

        public IEnumerable<ClienteListadoDTO> BuscarClientes(string? busqueda = null)
        {
            var query = _repository.ObtenerTodos();

            if (!string.IsNullOrEmpty(busqueda))
            {
                var lowerBusqueda = busqueda.ToLower();
                query = query.Where(c =>
                    EF.Functions.Like(c.Nombre.ToLower(), $"%{lowerBusqueda}%")
                );
            }

            return query
                .OrderBy(c => c.ClienteID)
                .Select(c => new ClienteListadoDTO
                {
                    ClienteID = c.ClienteID,
                    Nombre = c.Nombre
                })
                .ToList();
        }

        public async Task<Cliente?> ObtenerPorIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del Cliente debe ser un número entero positivo.");

            try
            {
                var cliente = await _repository.ObtenerPorIdAsync(id);

                if (cliente is null)
                    throw new KeyNotFoundException($"El Cliente no existe.");

                return cliente;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Ocurrió un error interno al obtener el Cliente", ex);
            }
        }

        public async Task<PagedResult<ClienteListadoDTO>> ObtenerTodos(
            string filtro = "todos",
            int pageNumber = 1,
            int pageSize = 10,
            string orderBy = "nombre asc", 
            string? busqueda = "")
        {
            try
            {
                var query = _repository.ObtenerTodos();

                if (!string.IsNullOrEmpty(busqueda))
                    query = query.Where(p => EF.Functions.Like(p.Nombre, $"%{busqueda}%"));

                query = filtro switch
                {
                    "activo" => query.Where(p => p.Activo == true),
                    "inactivo" => query.Where(p => p.Activo == false),
                    _ => query
                };

                query = orderBy switch
                {
                    "nombre desc" => query.OrderByDescending(p => p.Nombre),
                    "recientes asc" => query.OrderBy(p => p.FechaRegistro),
                    "recientes desc" => query.OrderByDescending(p => p.FechaRegistro),
                    _ => query.OrderBy(p => p.Nombre)
                };

                var totalCount = await query.CountAsync();

                var items = await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var itemsDto = items.Select(p => new ClienteListadoDTO
                {
                    ClienteID = p.ClienteID,
                    Nombre = p.Nombre,
                });

                return new PagedResult<ClienteListadoDTO>
                {
                    Items = itemsDto,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Error al obtener los Productos", ex);
            }
        }

        private void ValidarCliente(ClienteDTO cliente)
        {
            ArgumentNullException.ThrowIfNull(cliente);

            if (string.IsNullOrWhiteSpace(cliente.Nombre))
                throw new ArgumentException("El nombre del Cliente es obligatorio.");
            
            if (string.IsNullOrWhiteSpace(cliente.Direccion))
                throw new ArgumentException("La dirección del Cliente es obligatorio.");

            if (string.IsNullOrWhiteSpace(cliente.Telefono))
                throw new ArgumentException("El teléfono del Cliente es obligatorio.");

            if (!System.Text.RegularExpressions.Regex.IsMatch(cliente.Telefono, @"^[\d\s\+\-]+$"))
                throw new ArgumentException("El teléfono contiene caracteres inválidos.");

            try
            {
                var email = new System.Net.Mail.MailAddress(cliente.Email);
                if (email.Address != cliente.Email)
                    throw new ArgumentException("El email no tiene un formato válido.");
            }
            catch
            {
                throw new ArgumentException("El email no tiene un formato válido.");
            }
        }
    }
}
