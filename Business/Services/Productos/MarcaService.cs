using Business.DTOs;
using Business.Interfaces.Productos;
using Business.Shared;
using Data.Repositories.Interfaces.Productos;
using Entities.Productos;
using Microsoft.EntityFrameworkCore;

namespace Business.Services.Productos
{
    public class MarcaService : IMarcaService
    {
        private readonly IMarcaRepository _repository;

        public MarcaService(IMarcaRepository repository)
        {
            _repository = repository;
        }

        public async Task AgregarAsync(MarcaAlterDTO marca)
        {
            if (string.IsNullOrWhiteSpace(marca.Nombre))
                throw new ArgumentException("El nombre de la Marca no puede estar vacío.");
            
            if (string.IsNullOrWhiteSpace(marca.ImagenUrl))
                throw new ArgumentException("La imagen de la Marca no puede estar vacía.");

            marca.Nombre = marca.Nombre.Trim();

            try
            {
                var marcaExistente = await _repository.ObtenerPorNombreAsync(marca.Nombre);

                if (marcaExistente is not null)
                {
                    if (!marcaExistente.Activo)
                    {
                        await ActivarAsync(marcaExistente.MarcaID);
                        return;
                    }

                    throw new InvalidOperationException($"Ya existe una Marca activa con el nombre '{marca.Nombre}'.");
                }

                await _repository.AgregarAsync(new Marca { 
                    Nombre = marca.Nombre, 
                    ImagenUrl = marca.ImagenUrl, 
                    Activo = true 
                });
            }
            catch (ArgumentException ex)
            {
                throw new ArgumentException(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Error inesperado al agregar la Marca.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Ocurrió un error interno al agregar la Marca.", ex);
            }
        }

        public async Task ActualizarAsync(int id, MarcaAlterDTO marca)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Marca debe ser un número entero positivo.");

            if (string.IsNullOrWhiteSpace(marca.Nombre))
                throw new ArgumentException("El nuevo nombre de la Marca no puede estar vacío.");
            
            if (string.IsNullOrWhiteSpace(marca.ImagenUrl))
                throw new ArgumentException("La nueva imagen de la Marca no puede estar vacío.");

            try
            {
                bool existe= await _repository.ExistePorIdAsync(id);

                if (!existe)
                    throw new KeyNotFoundException($"La Marca no existe.");

                var marcaDuplicada = await _repository.ObtenerPorNombreAsync(marca.Nombre);
                if (marcaDuplicada is not null && marcaDuplicada.MarcaID != id)
                    throw new InvalidOperationException($"Ya existe una Marca con el nombre '{marca.Nombre}', incluso si está inactiva.");

                await _repository.ActualizarAsync(new Marca { 
                    MarcaID = id, 
                    Nombre = marca.Nombre, 
                    ImagenUrl = marca.ImagenUrl
                });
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
                throw new InvalidOperationException("Error inesperado al actualizar la Marca.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Ocurrió un error interno al actualizar la Marca.", ex);
            }
        }

        public async Task ActivarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Marca debe ser un número entero positivo.");

            try
            {
                bool existe = await _repository.ExistePorIdAsync(id);

                if (!existe)
                    throw new KeyNotFoundException($"La Marca no existe.");

                await _repository.ActivarAsync(id);
            }
            catch(DbUpdateException ex)
            {
                throw new InvalidOperationException($"Error al activar la Marca", ex);
            }
        }
        
        public async Task DesactivarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Marca debe ser un número entero positivo.");

            try
            {
                bool existe = await _repository.ExistePorIdAsync(id);

                if (!existe)
                    throw new KeyNotFoundException($"La Marca no existe.");

                await _repository.DesactivarAsync(id);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Error al desactivar la Marca", ex);
            }
        }

        public async Task<MarcaGetDTO?> ObtenerPorIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Marca debe ser un número entero positivo.");

            try
            {
                var marca = await _repository.ObtenerPorIdAsync(id);

                if (marca is null)
                    throw new KeyNotFoundException($"El Marca no existe.");

                return new MarcaGetDTO
                {
                    MarcaID = marca.MarcaID,
                    Nombre = marca.Nombre,
                    ImagenUrl = marca.ImagenUrl,
                    
                };
            }
            catch (ArgumentException) { throw; }
            catch (KeyNotFoundException) { throw; }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Ocurrió un error interno al obtener la Marca {ex}");
            }
        }

        public IEnumerable<MarcaDTO> ObtenerTodosAsync()
        {
            try
            {
                return _repository.ObtenerTodos()
                    .Where(m => m.Activo == true)
                    .Select(m => new MarcaDTO
                    {
                        MarcaID = m.MarcaID,
                        Nombre = m.Nombre,
                    });
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al obtener las categorias.", ex);
            }
        }

        public IEnumerable<MarcaConImagenDTO> ObtenerTodosConImagenAsync()
        {
            try
            {
                return _repository.ObtenerTodos()
                    .Where(m => m.Activo == true)
                    .Select(m => new MarcaConImagenDTO
                    {
                        ImagenUrl = m.ImagenUrl,
                        Nombre = m.Nombre,
                    });
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al obtener las categorias.", ex);
            }
        }

        public async Task<PagedResult<MarcaPaginadaDTO>> ObtenerTodosPaginados(
            int pageNumber = 1,
            int pageSize = 10,
            string orderBy = "nombre asc",
            string filtro = "todos",
            string? busqueda = null)
        {
            try
            {
                var query = _repository.ObtenerTodos();
                if (!string.IsNullOrWhiteSpace(busqueda))
                    query = query.Where(m =>
                    EF.Functions.Like(m.Nombre.ToLower(), $"%{busqueda.ToLower()}%"));

                query = filtro switch
                {
                    "activo" => query.Where(p => p.Activo == true),
                    "inactivo" => query.Where(p => p.Activo == false),
                    _ => query
                };

                query = orderBy switch
                {
                    "nombre desc" => query.OrderByDescending(p => p.Nombre),
                    _ => query.OrderBy(p => p.Nombre)
                };

                var totalCount = await query.CountAsync();

                var items = await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var itemsDto = items.Select(m => new MarcaPaginadaDTO
                {
                    MarcaID = m.MarcaID,
                    Nombre = m.Nombre,
                    ImagenUrl = m.ImagenUrl,
                });

                return new PagedResult<MarcaPaginadaDTO>
                {
                    Items = itemsDto,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al obtener las marcas.", ex);
            }
        }
    }
}
