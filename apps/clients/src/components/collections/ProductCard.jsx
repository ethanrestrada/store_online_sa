import { useNavigate } from "react-router-dom";
import "./ProductCard.css";
import { formatearPrecio, limpiarString } from "../../utils/productoUtil";

function ProductCard({ producto }) {
  let { promocion } = producto;
  const navigate = useNavigate();

  const precio = formatearPrecio(producto.precioUnitario);

  const handleClick = () => {
    navigate(`/collections/view/${producto.productoID}`);
  };

  return (
    <>
      <div className="card" onClick={handleClick}>
        {promocion && (
          <span className="card-promo-label">
            {limpiarString(promocion.label)}
          </span>
        )}
        <div className="card-image">
          <img src={producto.imagenUrl} alt="Producto" />
        </div>
        <div className="card-info">
          <span className="card-brand">{producto.nombreMarca}</span>
          <h3 className="card-title">{producto.nombre}</h3>
          <div className="card-price">
            <span
              className={`card-normal-price ${promocion ? "ofertado" : ""}`}
            >
              {precio}
            </span>
            {promocion && (
              <span className="card-offer-price">
                {formatearPrecio(promocion.precioFinal)}
              </span>
            )}
          </div>
        </div>
        <div className="card-button" onClick={handleClick}>
          <button type="button">Ver detalle</button>
        </div>
      </div>
    </>
  );
}

export default ProductCard;
