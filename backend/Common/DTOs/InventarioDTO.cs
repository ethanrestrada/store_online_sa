namespace Common.DTOs
{
    public class InventarioDTO
    {
        public int InventarioID
        {
            get; set;
        }
        public int SucursalID
        {
            get; set;
        }
        public string SucursalNombre { get; set; } = string.Empty;
        public int Stock
        {
            get; set;
        }
    }

    public class InventarioPostDTO
    {
        public int ProductoID
        {
            get; set;
        }
        public int SucursalID
        {
            get; set;
        }
        public int Stock
        {
            get; set;
        }
    }

    public class InventarioPutDTO
    {
        public int InventarioID
        {
            get; set;
        }
        public int Stock
        {
            get; set;
        }
    }

    public class InventarioSucursalDTO
    {
        public int InventarioID
        {
            get; set;
        }
        public int ProductoID
        {
            get; set;
        }
        public string ProductoNombre { get; set; } = string.Empty;
        public int Stock
        {
            get; set;
        }
    }

    public class InventarioStockDTO
    {
        public int ProductoID
        {
            get; set;
        }
        public int Stock
        {
            get; set;
        }
    }

}