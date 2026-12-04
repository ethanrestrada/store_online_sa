namespace Entities.Productos
{
    public class Marca
    {
        public int MarcaID
        {
            get; set;
        }
        public string Nombre { get; set; } = string.Empty;
        public bool Activo
        {
            get; set;
        }
        public string ImagenUrl { get; set; } = string.Empty;
    }
}