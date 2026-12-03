using Entities.Productos;
using Data.Repositories.Interfaces.Productos;
using Business.Interfaces.Productos;

namespace Business.Services.Productos
{
    public class CategoriaProductoService : ICategoriaProductoService
    {
        private readonly ICategoriaProductoRepository _repository;

        public CategoriaProductoService(ICategoriaProductoRepository repository)
        {
            _repository = repository;
        }

        public async Task AgregarAsync(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre de la Categoria no puede estar vacío.");

            nombre = nombre.Trim();

            var categoriaExistente = await _repository.ObtenerPorNombreAsync(nombre);

            if (categoriaExistente is not null)
            {
                if (!categoriaExistente.Activo)
                {
                    await ActivarAsync(categoriaExistente.CategoriaProductoID);
                    return;
                }

                throw new Common.Shared.ConflictException($"Ya existe una Categoria activa con el nombre '{nombre}'.");
            }

            await _repository.AgregarAsync(new CategoriaProducto { Nombre = nombre, Activo = true });

        }

        public async Task ActualizarAsync(int id, string nuevoNombre)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Categoria debe ser un número entero positivo.");

            if (string.IsNullOrWhiteSpace(nuevoNombre))
                throw new ArgumentException("El nuevo nombre de la Categoria no puede estar vacío.");

            nuevoNombre = nuevoNombre.Trim();

            bool existe = await _repository.ExistePorIdAsync(id);

            if (!existe)
                throw new KeyNotFoundException($"La Categoria no existe.");

            var categoriaDuplicada = await _repository.ObtenerPorNombreAsync(nuevoNombre);
            
            if (categoriaDuplicada is not null && categoriaDuplicada.CategoriaProductoID != id)
                throw new Common.Shared.ConflictException($"Ya existe una Marca con el nombre '{nuevoNombre}', incluso si está inactiva.");

            await _repository.ActualizarAsync(new CategoriaProducto { CategoriaProductoID = id, Nombre = nuevoNombre });

        }

        public async Task ActivarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Categoria debe ser un número entero positivo.");

            bool existe = await _repository.ExistePorIdAsync(id);

            if (!existe)
                throw new KeyNotFoundException($"La Categoria no existe.");

            await _repository.ActivarAsync(id);

        }

        public async Task DesactivarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Categoria debe ser un número entero positivo.");

            bool existe = await _repository.ExistePorIdAsync(id);

            if (!existe)
                throw new KeyNotFoundException($"La Categoria no existe.");

            await _repository.DesactivarAsync(id);

        }

        public async Task<IEnumerable<CategoriaProducto>> ObtenerTodosAsync()
        {
            return await _repository.ObtenerTodosAsync();

        }
    }
}
