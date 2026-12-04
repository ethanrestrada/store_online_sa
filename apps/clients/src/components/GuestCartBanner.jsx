import { useState } from "react";
import { useDispatch, useSelector } from "react-redux";
import { clearCart } from "../app/cartSlice";
import { useImportCartMutation } from "../api/carritosApi";
import useCustomerId from "../hooks/useCustomerId";
import "./GuestCartBanner.css";

export default function GuestCartBanner() {
  const customerId = useCustomerId();
  const guest = useSelector(state => state.cart);
  const dispatch = useDispatch();
  const [importCart, status] = useImportCartMutation();
  const [error, setError] = useState("");
  if (!customerId || !guest.length) return null;
  const merge = async () => {
    setError("");
    try {
      await importCart(guest.map(p => ({ productoID: p.productoID, cantidad: p.cantidad }))).unwrap();
      dispatch(clearCart());
    } catch (err) { setError(err.data?.mensaje || "No se pudo incorporar el carrito. El carrito de invitado se conserva para reintentar."); }
  };
  return (
    <aside className="guest-cart-banner" aria-label="Carrito de invitado">
      <p className="guest-cart-banner-text">
        Tiene {guest.length} productos en el carrito de invitado. Puede incorporarlos a esta cuenta conservando la mayor cantidad de cada producto.
      </p>
      <div className="guest-cart-banner-actions">
        <button className="guest-cart-btn" disabled={status.isLoading} onClick={merge}>Incorporar a mi carrito</button>
        <button className="guest-cart-btn guest-cart-btn-secondary" disabled={status.isLoading} onClick={() => dispatch(clearCart())}>Descartar carrito de invitado</button>
      </div>
      {error && <p className="guest-cart-banner-error" role="alert">{error}</p>}
    </aside>
  );
}
