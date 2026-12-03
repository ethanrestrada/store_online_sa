import { useState } from "react";
import { useGetSucursalBusquedaQuery } from "../api/sucursalesApi";
import SelectMenu from "./form/SelectMenu";
import Modal from "./Modal";
import "./SucursalModal.css";
import { useDispatch, useSelector } from "react-redux";
import { setSucursal } from "../app/sucursalSlice";
import { addToCart } from "../app/cartSlice";

function SucursalModal({ setShow, producto, setMensajeCarrito, setIsAdded }) {
  const dispatch = useDispatch();
  const cart = useSelector((state) => state.cart);

  const { data: sucursales = [] } = useGetSucursalBusquedaQuery("");

  const [seleccion, setSeleccion] = useState({});

  const handleClose = () => setShow(false);

  const handleChange = (value) => {
    let item = sucursales.find((s) => s.sucursalID === value);
    setSeleccion(item);
  };

  const handleGuardar = () => {
    if (!seleccion.sucursalID) return;

    dispatch(setSucursal(seleccion));
    const yaEnCarrito = cart.some((p) => p.productoID === producto.productoID);

    if (yaEnCarrito) {
      setMensajeCarrito("El producto ya se encuentra en el carrito.");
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
        promocionID: producto.promocion ? producto.promocion.promocionID : null,
      })
    );
    setIsAdded(true);
    setShow(false);
  };

  return (
    <Modal title="Sucursal de compra" onClose={handleClose}>
      <div className="sucursal-modal-content">
        <span>Seleccione una sucursal antes de agregar al carrito</span>
        <SelectMenu
          options={sucursales.map((s) => ({
            order: s.sucursalID,
            label: s.nombre,
          }))}
          onChange={handleChange}
        />
        <button
          type="button"
          onClick={handleGuardar}
          className="btn-guardar-sucursal"
        >
          Guardar sucursal
        </button>
      </div>
    </Modal>
  );
}

export default SucursalModal;
