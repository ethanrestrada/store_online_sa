import { useDispatch, useSelector } from "react-redux";
import "./Cart.css";
import { useGetSucursalBusquedaQuery } from "../api/sucursalesApi";
import SelectMenu from "../components/form/SelectMenu";
import FormControl from "../components/form/FormControl";
import { useEffect, useState } from "react";
import { setSucursal } from "../app/sucursalSlice";
import { formatearPrecio } from "../utils/productoUtil";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faTrash } from "@fortawesome/free-solid-svg-icons";
import {
  removeFromCart,
  updateQuantity,
  // resetQuantities,
  clearCart,
} from "../app/cartSlice";
import { useNavigate } from "react-router-dom";
import { useGetInventariosParaCarritoMutation } from "../api/productosApi";
import Loader from "../components/Loader";
import IconModal from "../components/IconModal";
import { useCreateVentaMutation } from "../api/ventaApi";
import SuccessMessage from "../components/SuccessMessage";
import FormLoader from "../components/FormLoader";
import { getCustomerId } from "@store/auth";

function Cart() {
  const cart = useSelector((state) => state.cart);
  const sucursal = useSelector((state) => state.sucursal);
  const dispatch = useDispatch();
  const navigate = useNavigate();

  let productoIds = cart.map((p) => p.productoID);
  // console.log(productosIds);

  const [loadingManual, setLoadingManual] = useState(false);

  const { data: sucursales = [] } = useGetSucursalBusquedaQuery("");
  const [getInventarios, { data, isLoading }] =
    useGetInventariosParaCarritoMutation();
  const [createVenta] = useCreateVentaMutation();

  useEffect(() => {
    if (!sucursal?.sucursalID || !productoIds?.length) return;

    setLoadingManual(true);

    getInventarios({
      id: sucursal.sucursalID,
      productoIds,
    }).finally(() => setLoadingManual(false));
  }, [sucursal]);

  const [seleccionSucursal, setSeleccionSucursal] = useState({});
  const [showModal, setShowModal] = useState(false);
  const [modalMessage, setModalMessage] = useState("");
  const [isSuccess, setIsSuccess] = useState(false);
  const [isLoadingAction, setIsLoadingAction] = useState(false);

  const handleChangeSucursal = (value) => {
    let item = sucursales.find((s) => s.sucursalID === value);
    setSeleccionSucursal(item);
  };

  const handleGuardarSucursal = () => {
    if (Object.keys(seleccionSucursal).length > 0) {
      dispatch(setSucursal(seleccionSucursal));
      dispatch(clearCart());
    }
  };

  const handleEnviarVenta = async () => {
    if (cart?.length === 0) {
      setModalMessage("Añade productos al carrito primero");
      setShowModal(true);
      return;
    }

    const clienteID = getCustomerId();

    if (!clienteID) {
      navigate("/login");
      return;
    }

    let venta = {
      clienteID,
      sucursalID: sucursal.sucursalID,
      usuarioID: null,
      fecha: new Date().toISOString(),
      total: cart.reduce((acc, p) => acc + p.precio * p.cantidad, 0),
      detalles: cart.map((p) => ({
        cantidad: p.cantidad,
        precioUnitario: p.precioUnitario,
        precioOriginal: p.precioOriginal,
        subtotal: p.cantidad * p.precioUnitario,
        promocionID: p.promocionID,
        productoID: p.productoID,
      })),
    };

    try {
      setIsLoadingAction(true);
      await createVenta(venta).unwrap();
      dispatch(clearCart());
      setIsSuccess(true);
    } catch (e) {
      console.log(e);
      setModalMessage("Ocurrió un error al enviar los datos.");
      setShowModal(true);
    } finally {
      setIsLoadingAction(false);
    }
  };

  if (isLoading || loadingManual || (cart.length !== 0 && !data))
    return <Loader />;

  return (
    <>
      <div className="carrito-container">
        <div className="carrito-sucursal">
          <h1>Mi carrito</h1>
          <span className="span-title">Sucursal actual</span>
          <FormControl value={sucursal.nombre} iconName="sucursal" readOnly />
          <span className="span-title dos">
            Cambiar de sucursal{"  "}
            <span> (Se perderan los productos)</span>
          </span>
          <SelectMenu
            options={sucursales
              .filter((s) => s.sucursalID !== sucursal.sucursalID)
              .map((s) => ({
                order: s.sucursalID,
                label: s.nombre,
              }))}
            onChange={handleChangeSucursal}
          />
          <button
            type="button"
            onClick={handleGuardarSucursal}
            className="btn-sucursal"
          >
            Confirmar cambio de sucursal
          </button>
        </div>
        <div className="carrito-productos">
          <div className="collection-table">
            <table>
              <thead>
                <tr>
                  <td>Producto</td>
                  <td>Cantidad</td>
                  <td>Total</td>
                  <td></td>
                </tr>
              </thead>
              <tbody>
                {cart.length > 0 ? (
                  cart.map((p, index) => (
                    <tr key={index}>
                      <td className="">
                        <div className="collection-object-info">
                          <img
                            src={p.imagenUrl}
                            alt={p.nombre}
                            className="collection-object-img"
                          />
                          <div>
                            <span className="collection-object-subtitle">
                              {p.marca}
                            </span>
                            <span className="collection-object-name">
                              {p.nombre}
                            </span>
                            <span className="collection-object-subtitle">
                              {formatearPrecio(p.precio)}
                            </span>
                          </div>
                        </div>
                      </td>
                      <td>
                        <input
                          type="number"
                          value={p.cantidad}
                          onChange={(e) => {
                            const stockMax =
                              data.find(
                                (item) => item.productoID === p.productoID
                              )?.stock ?? 1;
                            const valor = Number(e.target.value);
                            const cantidadFinal =
                              valor > stockMax ? stockMax : valor;

                            dispatch(
                              updateQuantity({
                                productoID: p.productoID,
                                cantidad: cantidadFinal,
                              })
                            );
                          }}
                          max={
                            // 1
                            data.find(
                              (item) => item.productoID === p.productoID
                            )?.stock ?? 1
                          }
                          min={1}
                          className="number-input"
                        />
                      </td>
                      <td>{formatearPrecio(p.precio * p.cantidad)}</td>
                      <td>
                        <button
                          type="button"
                          className="btn-quitar-producto"
                          onClick={() => dispatch(removeFromCart(p.productoID))}
                        >
                          <FontAwesomeIcon icon={faTrash} />
                        </button>
                      </td>
                    </tr>
                  ))
                ) : (
                  <tr>
                    <td className="p-3 text-center">No hay productos</td>
                  </tr>
                )}
              </tbody>
            </table>
          </div>
          <div className="carrito-productos-total">
            <h2>Total</h2>
            <div className="productos-total-subtotal">
              <h3>Subtotal</h3>
              <span>
                {formatearPrecio(
                  cart.reduce((acc, p) => acc + p.precio * p.cantidad, 0)
                )}
              </span>
            </div>
            <button
              type="button"
              className="btn-enviar-compra"
              onClick={handleEnviarVenta}
            >
              Enviar a la tienda
            </button>
          </div>
        </div>
      </div>
      {showModal && (
        <IconModal
          title="Error al guardar"
          variant="error"
          onClose={() => setShowModal(false)}
          message={modalMessage}
        />
      )}
      {isLoadingAction && <FormLoader />}
      {isSuccess && (
        <SuccessMessage
          onClose={() => setIsSuccess(false)}
          title="Enviado con éxito."
        />
      )}
    </>
  );
}

export default Cart;
