import { useNavigate, useParams } from "react-router-dom";
import "./ProductView.css";
import {
  useGetInventarioProductoQuery,
  useGetProductoByIdQuery,
  useGetProductosQuery,
} from "../api/productosApi";
import Loader from "../components/Loader";
import { formatearPrecio } from "../utils/productoUtil";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faArrowLeft, faStore } from "@fortawesome/free-solid-svg-icons";
import SucursalModal from "../components/SucursalModal";
import { useDispatch, useSelector } from "react-redux";
import { addToCart } from "../app/cartSlice";
import { useEffect, useState } from "react";
import ProductCarousel from "../components/ProductCarousel";
import SuccessMessage from "../components/SuccessMessage";

function ProductView() {
  const { id } = useParams();
  const navigate = useNavigate();
  const dispatch = useDispatch();
  const sucursal = useSelector((state) => state.sucursal);
  const cart = useSelector((state) => state.cart);

  const [showModal, setShowModal] = useState(false);
  const [isAdded, setIsAdded] = useState(false);
  const [mensajeCarrito, setMensajeCarrito] = useState("");

  useEffect(() => {
    setMensajeCarrito("");
  }, [id]);

  const { data: producto, isLoading } = useGetProductoByIdQuery(id);
  const { data: inventarios = [], isLoading: isLoadingInventarios } =
    useGetInventarioProductoQuery(id);

  const handleClick = () => {
    const yaEnCarrito = cart.some((p) => p.productoID === producto.productoID);

    if (yaEnCarrito) {
      setMensajeCarrito("El producto ya se encuentra en el carrito.");
      return;
    }

    if (!sucursal) {
      setShowModal(true);
    } else {
      let hayEnSucursal = inventarios.some(
        (i) => i.sucursalNombre === sucursal.nombre
      );

      if (!hayEnSucursal) {
        setMensajeCarrito(
          "El producto no se encuentra disponible en tu tienda."
        );
        return;
      }

      dispatch(
        addToCart({
          productoID: producto.productoID,
          nombre: producto.nombre,
          marca: producto.marca.nombre,
          precio: producto.promocion
            ? producto.promocion.precioFinal
            : producto.precioUnitario,
          imagenUrl: producto.imagenUrl,
          precioUnitario: producto.promocion
            ? producto.promocion.precioFinal
            : producto.precioUnitario,
          precioOriginal: producto.precioUnitario,
          promocionID: producto.promocion
            ? producto.promocion.promocionID
            : null,
        })
      );
      setMensajeCarrito("");
      setIsAdded(true);
    }
  };

  const { data: productos = {}, isLoading: isl } = useGetProductosQuery(
    {
      categorias: [producto?.categoria?.nombre],
      pageSize: 5,
    },
    { skip: !producto }
  );

  if (isLoading || isLoadingInventarios || isl) return <Loader />;

  return (
    <>
      <div className="producto-view">
        <div className="view-container">
          <div className="product-view-left">
            <img
              src={producto.imagenUrl}
              alt={`Imagen de ${producto.nombre}`}
              className="product-image"
            />
          </div>
          <div className="product-view-right">
            <button className="btn-back" onClick={() => navigate(-1)}>
              <FontAwesomeIcon icon={faArrowLeft} /> Regresar
            </button>
            <div className="product-view-title">
              <span className="product-brand">
                Por <strong>{producto.marca.nombre}</strong>
              </span>
              <h1 className="product-name">{producto.nombre}</h1>
            </div>

            <div className="producto-view-price">
              <div className="view-price-container">
                <span
                  className={`price ${producto.promocion ? "ofertado" : ""}`}
                >
                  {formatearPrecio(producto.precioUnitario)}
                </span>
                {producto.promocion && (
                  <span className="price-offer">
                    {formatearPrecio(producto.promocion.precioFinal)}
                  </span>
                )}
              </div>
              {producto.promocion && (
                <span className="price-offer-tag">Oferta</span>
              )}
            </div>

            <div className="product-view-stock">
              {inventarios.length > 0 ? (
                <p>
                  <FontAwesomeIcon icon={faStore} className="store-icon" />
                  <span className="stock">
                    Disponible en{" "}
                    {inventarios.map((i) => i.sucursalNombre).join(", ")}.
                  </span>
                </p>
              ) : (
                <span className="stock out-of-stock">
                  Producto no disponible en ninguna tienda
                </span>
              )}
            </div>

            <div className="product-view-cart">
              <p className="product-description">
                <span>Descripción</span> <br /> {producto.descripcion}
              </p>
              <button className="btn-add-cart" onClick={handleClick}>
                Añadir al carrito
              </button>
              <span style={{ color: "red" }}>{mensajeCarrito}</span>
            </div>
          </div>
        </div>
        <div className="view-recomendados">
          <ProductCarousel
            productos={productos.items.filter(
              (p) => p.productoID !== producto.productoID
            )}
          />
        </div>
      </div>
      {showModal && (
        <SucursalModal
          setShow={setShowModal}
          producto={producto}
          setMensajeCarrito={setMensajeCarrito}
          setIsAdded={setIsAdded}
        />
      )}
      {isAdded && <SuccessMessage onClose={() => setIsAdded(false)} />}
    </>
  );
}

export default ProductView;
