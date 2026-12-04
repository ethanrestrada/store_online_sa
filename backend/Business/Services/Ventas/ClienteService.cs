using Data.Repositories.Interfaces.Queries;
using Common.Shared;
using Common.DTOs;
using Business.Interfaces.Ventas;
using Business.Utils;
using Data.Repositories.Interfaces.Ventas;
using Entities.Ventas;

namespace Business.Services.Ventas
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteQueries _queries;
        private readonly IClienteRepository _repository;


        public ClienteService(IClienteRepository repository, IClienteQueries queries)
        {
            _queries = queries;
            _repository = repository;
        }

        public async Task<ClienteLoginDTO?> Autenticar(LoginDTO login)
        {
            if (string.IsNullOrWhiteSpace(login.NombreUsuario))
                throw new ArgumentException("El nombre de usuario es obligatorio.");

            if (string.IsNullOrWhiteSpace(login.Contrasena))
                throw new ArgumentException("La contraseña es obligatoria.");

            var usuario = await _repository.ObtenerPorNombreDeUsuarioAsync(login.NombreUsuario);

            if (usuario is null || !usuario.Activo)
                throw new UnauthorizedAccessException("Credenciales inválidas.");

            if (!PasswordHasher.VerifyPassword(login.Contrasena, usuario.Contrasena))
                throw new UnauthorizedAccessException("Credenciales inválidas.");

            return new ClienteLoginDTO
            {
                ClienteID = usuario.ClienteID,
                NombreUsuario = usuario.NombreUsuario,
                Nombre = usuario.Nombre,
                Direccion = usuario.Direccion,
                Email = usuario.Email,
                Telefono = usuario.Telefono,
            };

        }

        public async Task AgregarAsync(ClienteDTO clienteDto)
        {
            await RegistrarAsync(clienteDto);
        }

        public async Task<int> RegistrarAsync(ClienteDTO clienteDto)
        {
            ValidarCliente(clienteDto);

            if (string.IsNullOrWhiteSpace(clienteDto.Contrasena))
                throw new ArgumentException("La contraseña es obligatoria.");

            if (string.IsNullOrWhiteSpace(clienteDto.NombreUsuario))
                throw new ArgumentException("El nombre de usuario es obligatorio.");

            clienteDto.Contrasena = PasswordHasher.HashPassword(PasswordRules.Normalize(clienteDto.Contrasena, required: true));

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

            return cliente.ClienteID;

        }


        public async Task ActualizarAsync(int id, ClienteDTO clienteDto)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del Cliente debe ser un número entero positivo.");

            if (!string.IsNullOrWhiteSpace(clienteDto.Contrasena))
                clienteDto.Contrasena = PasswordHasher.HashPassword(PasswordRules.Normalize(clienteDto.Contrasena, required: false));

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

        public async Task ActivarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del Cliente debe ser un número entero positivo.");

            bool existe = await _repository.ExistePorIdAsync(id);

            if (!existe)
                throw new KeyNotFoundException($"El Cliente no existe.");

            await _repository.ActivarAsync(id);

        }

        public async Task DesactivarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del Cliente debe ser un número entero positivo.");

            bool existe = await _repository.ExistePorIdAsync(id);

            if (!existe)
                throw new KeyNotFoundException($"El Cliente no existe.");

            await _repository.DesactivarAsync(id);

        }

        public IEnumerable<ClienteListadoDTO> BuscarClientes(string? busqueda = null)
        {
            return _queries.BuscarClientes(busqueda);
        }

        public async Task<ClienteGetDTO?> ObtenerPorIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del Cliente debe ser un número entero positivo.");

            var cliente = await _repository.ObtenerPorIdAsync(id);

            if (cliente is null)
                throw new KeyNotFoundException($"El Cliente no existe.");

            return new ClienteGetDTO
            {
                ClienteID = cliente.ClienteID,
                Nombre = cliente.Nombre,
                Email = cliente.Email,
                Telefono = cliente.Telefono,
                Direccion = cliente.Direccion,
                NombreUsuario = cliente.NombreUsuario,
                ImagenUrl = cliente.ImagenUrl,
                FechaRegistro = cliente.FechaRegistro,
                Activo = cliente.Activo
            };

        }

        public async Task<PagedResult<ClienteListadoDTO>> ObtenerTodos(
            string filtro = "todos",
            int pageNumber = 1,
            int pageSize = 10,
            string orderBy = "nombre asc",
            string? busqueda = "")
        {
            return await _queries.ObtenerTodos(filtro, pageNumber, pageSize, orderBy, busqueda);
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
