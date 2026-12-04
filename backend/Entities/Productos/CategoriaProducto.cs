namespace Entities.Productos
{
    public class CategoriaProducto
    {
        public int CategoriaProductoID
        {
            get; set;
        }
        public string Nombre { get; set; } = string.Empty;
        public bool Activo
        {
            get; set;
        }
    }
}