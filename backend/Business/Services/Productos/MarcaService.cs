using Data.Repositories.Interfaces.Queries;
using Common.Shared;
using Common.DTOs;
using Business.Interfaces.Productos;
using Data.Repositories.Interfaces.Productos;
using Entities.Productos;

namespace Business.Services.Productos
{
    public class MarcaService : IMarcaService
    {
        private readonly IMarcaQueries _queries;
        private readonly IMarcaRepository _repository;

        public MarcaService(IMarcaRepository repository, IMarcaQueries queries)
        {
            _queries = queries;
            _repository = repository;
        }

        public async Task AgregarAsync(MarcaAlterDTO marca)
        {
            if (string.IsNullOrWhiteSpace(marca.Nombre))
                throw new ArgumentException("El nombre de la Marca no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(marca.ImagenUrl))
                throw new ArgumentException("La imagen de la Marca no puede estar vacía.");

            marca.Nombre = marca.Nombre.Trim();

            var marcaExistente = await _repository.ObtenerPorNombreAsync(marca.Nombre);

            if (marcaExistente is not null)
            {
                if (!marcaExistente.Activo)
                {
                    await ActivarAsync(marcaExistente.MarcaID);
                    return;
                }

                throw new Common.Shared.ConflictException($"Ya existe una Marca activa con el nombre '{marca.Nombre}'.");
            }

            await _repository.AgregarAsync(new Marca
            {
                Nombre = marca.Nombre,
                ImagenUrl = marca.ImagenUrl,
                Activo = true
            });

        }

        public async Task ActualizarAsync(int id, MarcaAlterDTO marca)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Marca debe ser un número entero positivo.");

            if (string.IsNullOrWhiteSpace(marca.Nombre))
                throw new ArgumentException("El nuevo nombre de la Marca no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(marca.ImagenUrl))
                throw new ArgumentException("La nueva imagen de la Marca no puede estar vacío.");

            bool existe = await _repository.ExistePorIdAsync(id);

            if (!existe)
                throw new KeyNotFoundException($"La Marca no existe.");

            var marcaDuplicada = await _repository.ObtenerPorNombreAsync(marca.Nombre);
            if (marcaDuplicada is not null && marcaDuplicada.MarcaID != id)
                throw new Common.Shared.ConflictException($"Ya existe una Marca con el nombre '{marca.Nombre}', incluso si está inactiva.");

            await _repository.ActualizarAsync(new Marca
            {
                MarcaID = id,
                Nombre = marca.Nombre,
                ImagenUrl = marca.ImagenUrl
            });

        }

        public async Task ActivarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Marca debe ser un número entero positivo.");

            bool existe = await _repository.ExistePorIdAsync(id);

            if (!existe)
                throw new KeyNotFoundException($"La Marca no existe.");

            await _repository.ActivarAsync(id);

        }

        public async Task DesactivarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Marca debe ser un número entero positivo.");

            bool existe = await _repository.ExistePorIdAsync(id);

            if (!existe)
                throw new KeyNotFoundException($"La Marca no existe.");

            await _repository.DesactivarAsync(id);

        }

        public async Task<MarcaGetDTO?> ObtenerPorIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Marca debe ser un número entero positivo.");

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

        public IEnumerable<MarcaDTO> ObtenerTodosAsync()
        {
            return _queries.ObtenerTodosAsync();
        }

        public IEnumerable<MarcaConImagenDTO> ObtenerTodosConImagenAsync()
        {
            return _queries.ObtenerTodosConImagenAsync();
        }

        public async Task<PagedResult<MarcaPaginadaDTO>> ObtenerTodosPaginados(
            int pageNumber = 1,
            int pageSize = 10,
            string orderBy = "nombre asc",
            string filtro = "todos",
            string? busqueda = null)
        {
            return await _queries.ObtenerTodosPaginados(pageNumber, pageSize, orderBy, filtro, busqueda);
        }
    }
}
