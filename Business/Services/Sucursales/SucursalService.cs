using Microsoft.EntityFrameworkCore;
using Business.DTOs;
using Business.Interfaces.Sucursales;
using Business.Shared;
using Data.Repositories.Interfaces.Sucursales;
using Entities.Sucursales;

namespace Business.Services.Sucursales
{
    public class SucursalService : ISucursalService
    {
        private readonly ISucursalRepository _repository;

        public SucursalService(ISucursalRepository repository)
        {
            _repository = repository;
        }

        public async Task AgregarAsync(SucursalDTO sucursalDto)
        {
            try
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
                throw new InvalidOperationException("Ocurrió un error interno al agregar la Sucursal.", ex);
            }
        }

        public async Task ActualizarAsync(int id, SucursalDTO sucursalDto)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Sucursal debe ser un número entero positivo.");
         
            try
            {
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
            catch (KeyNotFoundException ex)
            {
                throw new KeyNotFoundException(ex.Message);
            }
            catch (ArgumentException ex)
            {
                throw new ArgumentException(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Error inesperado al actualizar el Producto.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Ocurrió un error interno al agregar la Sucursal.", ex);
            }
        }

        public async Task ActivarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Sucursal debe ser un número entero positivo.");

            try
            {
                bool existe = await _repository.ExistePorIdAsync(id);

                if (!existe)
                    throw new KeyNotFoundException($"La Sucursal no existe.");

                await _repository.ActivarAsync(id);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Error al activar la Sucursal", ex);
            }
        }

        public async Task DesactivarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Sucursal debe ser un número entero positivo.");

            try
            {
                bool existe = await _repository.ExistePorIdAsync(id);

                if (!existe)
                    throw new KeyNotFoundException($"La Sucursal no existe.");

                await _repository.DesactivarAsync(id);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Error al desactivar la Sucursal", ex);
            }
        }

        public async Task<Sucursal?> ObtenerPorIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Sucursal debe ser un número entero positivo.");

            try
            {
                var sucursal = await _repository.ObtenerPorIdAsync(id);

                if (sucursal is null)
                    throw new KeyNotFoundException($"La Sucursal no existe.");

                return sucursal;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Ocurrió un error interno al obtener la Sucursal", ex);
            }
        }

        public async Task<PagedResult<SucursalListadoDTO>> ObtenerSucursalesAsync(
            string filtro = "todos",
            int pageNumber = 1,
            int pageSize = 10,
            string? busqueda = null, 
            string orderBy = "nombre asc")
        {
            try
            {
                var query = _repository.ObtenerTodos();

                query = filtro switch
                {
                    "activo" => query.Where(p => p.Activo == true),
                    "inactivo" => query.Where(p => p.Activo == false),
                    _ => query
                };

                if (!string.IsNullOrWhiteSpace(busqueda))
                    query = query.Where(p =>
                    EF.Functions.Like(p.Nombre.ToLower(), $"%{busqueda.ToLower()}%"));

                query = orderBy.ToLower() switch
                {
                    "nombre desc" => query.OrderByDescending(u => u.Nombre),
                    _ => query.OrderBy(u => u.Nombre)
                };

                var totalCount = await query.CountAsync();

                var sucursales = await query
                    .Select(s => new SucursalListadoDTO
                    {
                        SucursalID = s.SucursalID,
                        Nombre = s.Nombre,
                        ImagenUrl = s.ImagenUrl,
                    })
                    .ToListAsync();

                return new PagedResult<SucursalListadoDTO>
                {
                    Items = sucursales,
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

        public async Task<List<SucursalBusquedaDTO>> BuscarSucursal(string? busqueda = null)
        {
            var query = _repository.ObtenerTodos();

            if (!string.IsNullOrWhiteSpace(busqueda))
                query = query.Where(p =>
                EF.Functions.Like(p.Nombre.ToLower(), $"%{busqueda.ToLower()}%"));

            query = query.OrderBy(s => s.Nombre);

            return await query.Select(s => new SucursalBusquedaDTO
            {
                SucursalID = s.SucursalID,
                Nombre = s.Nombre,
            }).ToListAsync();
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
