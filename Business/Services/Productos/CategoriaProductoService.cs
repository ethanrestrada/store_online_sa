using Microsoft.EntityFrameworkCore;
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

                throw new InvalidOperationException($"Ya existe una Categoria activa con el nombre '{nombre}'.");
            }

            try
            {
                await _repository.AgregarAsync(new CategoriaProducto { Nombre = nombre, Activo = true });
            }
            catch (ArgumentException ex)
            {
                throw new ArgumentException(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Error inesperado al agregar la Categoria.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Ocurrió un error interno al agregar la Categoria.", ex);
            }
        }

        public async Task ActualizarAsync(int id, string nuevoNombre)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Categoria debe ser un número entero positivo.");

            if (string.IsNullOrWhiteSpace(nuevoNombre))
                throw new ArgumentException("El nuevo nombre de la Categoria no puede estar vacío.");

            nuevoNombre = nuevoNombre.Trim();

            try
            {
                bool existe = await _repository.ExistePorIdAsync(id);

                if (!existe)
                    throw new KeyNotFoundException($"La Categoria no existe.");

                var categoriaDuplicada = await _repository.ObtenerPorIdAsync(id);
                if (categoriaDuplicada is not null && categoriaDuplicada.CategoriaProductoID != id)
                    throw new InvalidOperationException($"Ya existe una Marca con el nombre '{nuevoNombre}', incluso si está inactiva.");

                await _repository.ActualizarAsync(new CategoriaProducto { CategoriaProductoID = id, Nombre = nuevoNombre });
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
                throw new ArgumentException("El ID de la Categoria debe ser un número entero positivo.");

            try
            {
                bool existe = await _repository.ExistePorIdAsync(id);

                if (!existe)
                    throw new KeyNotFoundException($"La Categoria no existe.");

                await _repository.ActivarAsync(id);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Error al activar la Categoria", ex);
            }
        }

        public async Task DesactivarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la Categoria debe ser un número entero positivo.");

            try
            {
                bool existe = await _repository.ExistePorIdAsync(id);

                if (!existe)
                    throw new KeyNotFoundException($"La Categoria no existe.");

                await _repository.DesactivarAsync(id);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Error al desactivar la Categoria", ex);
            }
        }

        public async Task<IEnumerable<CategoriaProducto>> ObtenerTodosAsync()
        {
            try
            {
                return await _repository.ObtenerTodosAsync();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al obtener las categorias.", ex);
            }
        }
    }
}
