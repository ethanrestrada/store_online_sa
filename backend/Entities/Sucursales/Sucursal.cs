namespace Entities.Sucursales
{
    public class Sucursal
    {
        public int SucursalID
        {
            get; set;
        }
        public string Nombre { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string ImagenUrl { get; set; } = string.Empty;
        public bool Activo
        {
            get; set;
        }
    }
}