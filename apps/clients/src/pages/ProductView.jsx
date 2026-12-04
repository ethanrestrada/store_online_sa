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
import { useSelector } from "react-redux";
import useCart from "../hooks/useCart";
import { useEffect, useState } from "react";
import ProductCarousel from "../components/ProductCarousel";
import SuccessMessage from "../components/SuccessMessage";

function ProductView() {
  const { id } = useParams();
  const navigate = useNavigate();
  const sucursal = useSelector((state) => state.sucursal);
  const { cart, add, busy, query: cartQuery } = useCart();

  const [showModal, setShowModal] = useState(false);
  const [isAdded, setIsAdded] = useState(false);
  const [mensajeCarrito, setMensajeCarrito] = useState("");

  useEffect(() => {
    setMensajeCarrito("");
  }, [id]);

  const { currentData: producto, isFetching: isLoading, isError: productError, error: productResponseError, refetch: refetchProduct } = useGetProductoByIdQuery(id);
  const { currentData: inventarios = [], isFetching: isLoadingInventarios, isError: inventoryError, refetch: refetchInventory } =
    useGetInventarioProductoQuery(id);

  const handleClick = async () => {
    if (busy) return;
    const yaEnCarrito = cart.some((p) => p.productoID === producto.productoID);

    if (yaEnCarrito) {
      setMensajeCarrito("El producto ya se encuentra en el carrito.");
      return;
    }

    if (!sucursal) {
      setShowModal(true);
    } else {
      let hayEnSucursal = inventarios.some(
        (i) => i.sucursalID === sucursal.sucursalID && i.stock > 0
      );

      if (!hayEnSucursal) {
        setMensajeCarrito(
          "El producto no se encuentra disponible en tu tienda."
        );
        return;
      }

      try {
        await add({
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
        });
      } catch (err) {
        setMensajeCarrito(err.data?.mensaje || err.message || "No se pudo guardar el producto en el carrito.");
        return;
      }
      setMensajeCarrito("");
      setIsAdded(true);
    }
  };

  const { currentData: productos, isFetching: recommendationsLoading, isError: recommendationsError, refetch: refetchRecommendations } = useGetProductosQuery(
    {
      categorias: [producto?.categoria?.nombre],
      pageSize: 5,
    },
    { skip: !producto }
  );

  if (isLoading || isLoadingInventarios) return <Loader />;
  if (productError || inventoryError || !producto) return <div role="alert">
    <p>{productResponseError?.status === 404 ? "No se encontró el producto solicitado." : "No se pudo consultar el producto o su disponibilidad."}</p>
    <button onClick={() => { refetchProduct(); refetchInventory(); }}>Reintentar</button>
  </div>;

  return (
    <>
      {cartQuery.isError && <p role="alert">No se pudo cargar el carrito de su cuenta. <button onClick={cartQuery.refetch}>Reintentar</button></p>}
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
              <button className="btn-add-cart" onClick={handleClick} disabled={busy || cartQuery.isError}>
                Añadir al carrito
              </button>
              <span style={{ color: "red" }}>{mensajeCarrito}</span>
            </div>
          </div>
        </div>
        <div className="view-recomendados">
          {recommendationsError ? <p role="alert">No se pudieron cargar las recomendaciones. <button onClick={refetchRecommendations}>Reintentar recomendaciones</button></p>
          : recommendationsLoading ? <p role="status">Cargando recomendaciones…</p>
          : <ProductCarousel
            productos={(productos?.items ?? []).filter(
              (p) => p.productoID !== producto.productoID
            )}
          />}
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
