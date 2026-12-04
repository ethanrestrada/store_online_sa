using Entities.Ventas;

namespace Entities.Usuarios
{
    public class Log
    {
        public int LogID
        {
            get; set;
        }
        public DateTime Fecha
        {
            get; set;
        }
        public string Accion { get; set; } = string.Empty;
        public string Observacion { get; set; } = string.Empty;
        public int SucursalID
        {
            get; set;
        }
        public int? VentaID
        {
            get; set;
        }
        public int UsuarioID
        {
            get; set;
        }

        public Usuario Usuario { get; set; } = null!;
        public Venta Venta { get; set; } = null!;

    }
}