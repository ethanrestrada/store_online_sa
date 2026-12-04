namespace Entities.Cotizaciones
{
    public class DetalleCotizacion
    {
        public int DetalleCotizacionID
        {
            get; set;
        }
        public int Cantidad
        {
            get; set;
        }
        public decimal PrecioUnitario
        {
            get; set;
        }
        public decimal Subtotal
        {
            get; set;
        }
        public bool ExistenciaDisponible
        {
            get; set;
        }
        public int CotizacionID
        {
            get; set;
        }
        public int ProductoID
        {
            get; set;
        }
    }
}