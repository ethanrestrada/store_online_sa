using Common.DTOs;

namespace Business.Interfaces.Carritos;

public interface ICarritoService
{
    Task<CarritoGetDTO> ObtenerActualAsync();
    Task<CarritoGetDTO> GuardarAsync(CarritoGuardarDTO request);
    Task<CarritoGetDTO> ImportarAsync(CarritoGuardarDTO request);
    Task<CarritoGetDTO> GuardarProductoAsync(int productoId, int cantidad);
    Task EliminarProductoAsync(int productoId);
    Task VaciarAsync();
}
