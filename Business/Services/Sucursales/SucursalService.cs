using Data.Repositories.Interfaces.Queries;
using Common.Shared;
using Common.DTOs;
using Business.Interfaces.Sucursales;
using Data.Repositories.Interfaces.Sucursales;
using Entities.Sucursales;

namespace Business.Services.Sucursales
{
    public class SucursalService : ISucursalService
    {
        private readonly ISucursalQueries _queries;
        private readonly ISucursalRepository _repository;

        public SucursalService(ISucursalRepository repository, ISucursalQueries queries)
        {
            _queries = queries;
            _repository = repository;
        }

        public async Task AgregarAsync(SucursalDTO sucursalDto)
        {
            await ValidarSucursal(sucursalDto);

            var sucursal = new Sucursal
            {
                Nombre = sucursalDto.Nombre.Trim(),
                Direccion = sucursalDto.Direccion.Trim(),
                Telefono = sucursalDto.Telefono,
                Email = sucursalDto.Email.Trim(),
                ImagenUrl = sucursalDto.ImagenUrl.Trim(),
                Activo = true,
            };

            await _repository.AgregarAsync(sucursal);

        }

        public async Task ActualizarAsync(int id, SucursalDTO sucursalDto)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Sucursal debe ser un número entero positivo.");

            await ValidarSucursal(sucursalDto, id);

            bool existe = await _repository.ExistePorIdAsync(id);

            if (!existe)
                throw new KeyNotFoundException($"La Sucursal no existe.");

            var sucursal = new Sucursal
            {
                Nombre = sucursalDto.Nombre.Trim(),
                Direccion = sucursalDto.Direccion.Trim(),
                Telefono = sucursalDto.Telefono.Trim(),
                Email = sucursalDto.Email.Trim(),
                ImagenUrl = sucursalDto.ImagenUrl.Trim(),
            };

            await _repository.ActualizarAsync(sucursal);

        }

        public async Task ActivarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Sucursal debe ser un número entero positivo.");

            bool existe = await _repository.ExistePorIdAsync(id);

            if (!existe)
                throw new KeyNotFoundException($"La Sucursal no existe.");

            await _repository.ActivarAsync(id);

        }

        public async Task DesactivarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Sucursal debe ser un número entero positivo.");

            bool existe = await _repository.ExistePorIdAsync(id);

            if (!existe)
                throw new KeyNotFoundException($"La Sucursal no existe.");

            await _repository.DesactivarAsync(id);

        }

        public async Task<Sucursal?> ObtenerPorIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Sucursal debe ser un número entero positivo.");

            var sucursal = await _repository.ObtenerPorIdAsync(id);

            if (sucursal is null)
                throw new KeyNotFoundException($"La Sucursal no existe.");

            return sucursal;

        }

        public async Task<PagedResult<SucursalListadoDTO>> ObtenerSucursalesAsync(
            string filtro = "todos",
            int pageNumber = 1,
            int pageSize = 10,
            string? busqueda = null,
            string orderBy = "nombre asc")
        {
            return await _queries.ObtenerSucursalesAsync(filtro, pageNumber, pageSize, busqueda, orderBy);
        }

        public async Task<List<SucursalBusquedaDTO>> BuscarSucursal(string? busqueda = null)
        {
            return await _queries.BuscarSucursal(busqueda);
        }

        private async Task ValidarSucursal(SucursalDTO? sucursal, int? sucursalId = null)
        {
            ArgumentNullException.ThrowIfNull(sucursal);

            if (string.IsNullOrWhiteSpace(sucursal.Nombre))
                throw new ArgumentException("El nombre de la Sucursal es obligatorio.");

            if (string.IsNullOrWhiteSpace(sucursal.Direccion))
                throw new ArgumentException("La dirección de la Sucursal es obligatorio.");

            if (string.IsNullOrWhiteSpace(sucursal.Telefono))
                throw new ArgumentException("El teléfono de la Sucursal es obligatorio.");

            if (string.IsNullOrWhiteSpace(sucursal.ImagenUrl))
                sucursal.ImagenUrl = "default_url";

            if (!System.Text.RegularExpressions.Regex.IsMatch(sucursal.Telefono, @"^[\d\s\+\-]+$"))
                throw new ArgumentException("El teléfono contiene caracteres inválidos.");

            try
            {
                var email = new System.Net.Mail.MailAddress(sucursal.Email);
                if (email.Address != sucursal.Email)
                    throw new ArgumentException("El email no tiene un formato válido.");
            }
            catch
            {
                throw new ArgumentException("El email no tiene un formato válido.");
            }

            bool existeNombre = await _repository.ExisteNombreAsync(sucursal.Nombre, sucursalId);

            if (existeNombre)
                throw new ArgumentException($"Ya existe una Sucursal con el nombre '{sucursal.Nombre}'");
        }
    }
}
