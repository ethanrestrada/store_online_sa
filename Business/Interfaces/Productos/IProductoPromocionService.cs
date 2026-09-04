using Business.DTOs;

namespace Business.Interfaces.Productos
{
    public interface IProductoPromocionService
    {
        Task AgregarAsync(List<ProductoPromocionPostDTO> productoPromocionesDTO);
        Task ActivarAsync(IEnumerable<int> ids);
        Task DesactivarAsync(IEnumerable<int> ids);
        Task<IEnumerable<ProductoPromocionDTO>> ObtenerProductosPorPromocion(int promocionId);
    }
}
