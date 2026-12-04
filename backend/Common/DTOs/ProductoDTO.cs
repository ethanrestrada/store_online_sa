namespace Common.DTOs
{
    public class ProductoDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public decimal PrecioUnitario
        {
            get; set;
        }
        public string ImagenUrl { get; set; } = string.Empty;
    }

    public class ProductoAlterDTO : ProductoDTO
    {
        public ProductoInventarioDTO? Inventario
        {
            get; set;
        }
        public string Descripcion { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public int MarcaID
        {
            get; set;
        }
        public int CategoriaProductoID
        {
            get; set;
        }
    }

    public class ProductoPostDTO : ProductoAlterDTO
    {
        public List<ProductoInventarioDTO> Inventarios { get; set; } = [];
    }

    public class ProductoGetDTO : ProductoDTO
    {
        public int ProductoID
        {
            get; set;
        }
        public string Descripcion { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public bool Activo
        {
            get; set;
        }
        public CategoriaDTO Categoria { get; set; } = null!;
        public MarcaDTO Marca { get; set; } = null!;
    }

    public class ProductoClienteGetDTO : ProductoGetDTO
    {
        public ProductoConPromocionClienteDTO? Promocion { get; set; } = null!;

    }

    public class ProductoParaClienteDTO : ProductoDTO
    {
        public int ProductoID
        {
            get; set;
        }
        public string NombreMarca { get; set; } = string.Empty;
        public ProductoConPromocionClienteDTO? Promocion { get; set; } = null!;
    }

    public class ProductoConPromocionClienteDTO
    {
        public int PromocionID
        {
            get; set;
        }
        public decimal PrecioFinal
        {
            get; set;
        }
        public string Label { get; set; } = string.Empty;

    }

    public class ProductoParaUsuarioDTO : ProductoDTO
    {
        public int ProductoID
        {
            get; set;
        }
        public string Descripcion { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public bool Activo
        {
            get; set;
        }
        public string CategoriaNombre { get; set; } = string.Empty;
        public string MarcaNombre { get; set; } = string.Empty;
    }

    public class CategoriaDTO
    {
        public int CategoriaID
        {
            get; set;
        }
        public string Nombre { get; set; } = string.Empty;
    }

    public class MarcaDTO
    {
        public int MarcaID
        {
            get; set;
        }
        public string Nombre { get; set; } = string.Empty;
    }

    public class MarcaGetDTO : MarcaDTO
    {
        public string ImagenUrl { get; set; } = string.Empty;
    }

    public class MarcaAlterDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public string ImagenUrl { get; set; } = string.Empty;

    }

    public class ProductoInventarioDTO
    {
        public int SucursalID
        {
            get; set;
        }
        public int Stock
        {
            get; set;
        }
    }

    public class MarcaPaginadaDTO : MarcaDTO
    {
        public bool Activo
        {
            get; set;
        }
        public string ImagenUrl { get; set; } = string.Empty;
    }

    public class BuscarProductoDTO
    {
        public int ProductoID
        {
            get; set;
        }
        public string Nombre { get; set; } = string.Empty;
    }

    public class ProductoPromocionDTO : BuscarProductoDTO
    {
        public int PromocionProductoID
        {
            get; set;
        }
    }

    public class ProductoPromocionPostDTO
    {
        public int PromocionID
        {
            get; set;
        }
        public int ProductoID
        {
            get; set;
        }

    }

    public class ProductoConPromocionDTO
    {
        public int ProductoID
        {
            get; set;
        }
        public int Stock
        {
            get; set;
        }
        public string Nombre { get; set; } = string.Empty;
        public decimal PrecioOriginal
        {
            get; set;
        }
        public PromocionAplicadaDTO? Promocion
        {
            get; set;
        }
    }

    public class PromocionAplicadaDTO
    {
        public decimal PrecioFinal
        {
            get; set;
        }
        public int? PromocionID
        {
            get; set;
        }
        public string? TipoDescuento
        {
            get; set;
        }
        public decimal? ValorDescuento
        {
            get; set;
        }
    }

    public class ProductoConInventarioDTO
    {
        public int ProductoID
        {
            get; set;
        }
        public string Nombre { get; set; } = string.Empty;
        public decimal PrecioUnitario
        {
            get; set;
        }
        public decimal Stock
        {
            get; set;
        }
    }

    public class MarcaConImagenDTO : MarcaAlterDTO
    {
    }

    public class ProductoMasVendidoDTO
    {
        public int ProductoID
        {
            get; set;
        }
        public string Nombre { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public int CantidadVendida
        {
            get; set;
        }
    }

    public class ProductoBajoStockDTO
    {
        public int ProductoID
        {
            get; set;
        }
        public string Nombre { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public int Stock
        {
            get; set;
        }
        public int SucursalID
        {
            get; set;
        }
    }

    public class ProductoVentasMensualesDTO
    {
        public int ProductoID
        {
            get; set;
        }
        public string Nombre { get; set; } = string.Empty;
        public string Mes { get; set; } = string.Empty;
        public int NumeroMes
        {
            get; set;
        }
        public int Anio
        {
            get; set;
        }
        public int CantidadVendida
        {
            get; set;
        }
    }

}