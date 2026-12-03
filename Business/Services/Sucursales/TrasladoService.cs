using Business.Interfaces.Sucursales;
using Business.Services.Usuarios;
using Business.Services.Ventas;
using Common.DTOs;
using Common.Shared;
using Data.Repositories.Interfaces.Queries;

namespace Business.Services.Sucursales
{
    public class TrasladoService : ITrasladoService
    {
        private readonly ITrasladoQueries _queries;
        private readonly CommerceOperations _operations;
        private readonly BranchAccess _access;

        public TrasladoService(CommerceOperations operations, BranchAccess access, ITrasladoQueries queries)
        {
            _queries = queries;
            _operations = operations;
            _access = access;
        }

        public async Task AgregarAsync(TrasladoDTO trasladoDto)
        {
            await _operations.CreateTransferAsync(trasladoDto);
        }

        public async Task ActualizarAsync(int id, TrasladoPutDTO traslado)
        {
            ArgumentNullException.ThrowIfNull(traslado);
            await _operations.ChangeTransferStateAsync(id, traslado.Estado, traslado.FechaRecepcion, traslado.FechaEnvio);
        }

        public async Task ActualizarFechaRecepcionAsync(int id, DateTime fechaRecepcion)
        {
            await _operations.SetReceiptDateAsync(id, fechaRecepcion);
        }

        public async Task ActualizarEstadoAsync(int id, string estado)
        {
            await _operations.ChangeTransferStateAsync(id, estado);
        }

        public async Task<TrasladoGetDTO> ObtenerPorIdAsync(int id)
        {
            var t = await _operations.ReadTransferAsync(id);
            return new TrasladoGetDTO
            {
                TrasladoID = t.TrasladoID,
                Serie = t.Serie,
                FechaSolicitud = t.FechaSolicitud,
                FechaEnvio = t.FechaEnvio,
                FechaRecepcion = t.FechaRecepcion,
                Estado = t.Estado,
                SucursalOrigenID = t.SucursalOrigenID,
                SucursalDestinoID = t.SucursalDestinoID,
                UsuarioID = t.UsuarioID,
                Detalles = t.Detalles.Where(d => d.Activo).Select(d => new TrasladoDetalleDTO { ProductoID = d.ProductoID, Cantidad = d.Cantidad }).ToList()
            };
        }

        public async Task<string> GenerarSerieTrasladoAsync()
        {
            _ = _access.UserId;
            return await Task.FromResult($"TRSLD-{DateTime.UtcNow.Year}-AUTOMATICA");
        }

        public async Task<PagedResult<TrasladoListado>> ObtenerTodos(
            int sucursalIDSolicitante,
            string filtro = "todos",
            int pageNumber = 1,
            int pageSize = 10,
            string orderBy = "fechaSolicitud asc",
            string? busqueda = null)
        {
            sucursalIDSolicitante = _access.Resolve(sucursalIDSolicitante);
            return await _queries.ObtenerTodos(sucursalIDSolicitante, filtro, pageNumber, pageSize, orderBy, busqueda);
        }
    }
}
