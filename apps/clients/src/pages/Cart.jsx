import { useDispatch, useSelector } from "react-redux";
import { Link, useNavigate } from "react-router-dom";
import { useState } from "react";
import "./Cart.css";
import { useGetSucursalBusquedaQuery } from "../api/sucursalesApi";
import { useGetInventariosParaCarritoQuery } from "../api/productosApi";
import { useCreatePedidoDesdeCarritoMutation } from "../api/pedidosApi";
import { setSucursal } from "../app/sucursalSlice";
import useCart from "../hooks/useCart";
import { carritosApi } from "../api/carritosApi";
import { useQuoteFromCartMutation } from "../api/cotizacionesApi";
import { formatearPrecio } from "../utils/productoUtil";
import { buildPedidoRequest } from "../utils/pedido";

function Cart() {
  const cartState = useCart();
  const { cart, customerId, busy } = cartState;
  const sucursal = useSelector(state => state.sucursal);
  const dispatch = useDispatch();
  const navigate = useNavigate();
  const branches = useGetSucursalBusquedaQuery("");
  const stock = useGetInventariosParaCarritoQuery({ id: sucursal?.sucursalID, productoIds: cart.map(p => p.productoID) }, {
    skip: !sucursal?.sucursalID || !cart.length, refetchOnMountOrArgChange: true,
  });
  const [createPedido, { isLoading: sending }] = useCreatePedidoDesdeCarritoMutation();
  const [quoteFromCart, quoteStatus] = useQuoteFromCartMutation();
  const [drafts, setDrafts] = useState({});
  const [error, setError] = useState("");
  const [order, setOrder] = useState(null);
  const availability = stock.currentData ?? [];
  const getAvailability = id => availability.find(p => p.productoID === id);
  const priceFor = p => customerId ? p.precio : (getAvailability(p.productoID)?.precioUnitario ?? p.precio);
  const hasDrafts = cart.some(p => drafts[p.productoID] !== undefined && Number(drafts[p.productoID]) !== p.cantidad);
  const canSend = cartState.ready && !busy && !hasDrafts && cart.length > 0 && sucursal?.sucursalID && !stock.isFetching && !stock.isError && cart.every(p => {
    const item = getAvailability(p.productoID);
    return p.productoActivo !== false && Number.isSafeInteger(p.cantidad) && p.cantidad > 0 && item && item.stock >= p.cantidad;
  });
  const total = cart.reduce((sum, p) => sum + priceFor(p) * p.cantidad, 0);
  const send = async () => {
    if (!customerId) { navigate("/login"); return; }
    setError("");
    try {
      const result = await createPedido(buildPedidoRequest(cart, sucursal?.sucursalID, customerId)).unwrap();
      setOrder(result);
      localStorage.removeItem(`pedidoSolicitud:${customerId}`);
      dispatch(carritosApi.util.invalidateTags(["Carrito"]));
    } catch (err) {
      if (err.status === 409) {
        dispatch(carritosApi.util.invalidateTags(["Carrito"]));
        stock.refetch();
      }
      setError(err.status === 401 ? "La sesión venció. Inicie sesión nuevamente." :
        typeof err.data === "string" ? err.data : err.data?.mensaje || err.data?.detail || err.message || "No se pudo confirmar el envío. Consulte Mis pedidos antes de reintentar.");
    }
  };
  const run = async action => {
    setError("");
    try { await action(); } catch (err) { setError(err.data?.mensaje || err.message || "No se pudo guardar el cambio del carrito."); }
  };
  const cotizar = () => run(async () => {
    const quote = await quoteFromCart(sucursal.sucursalID).unwrap();
    navigate(`/cotizaciones/${quote.cotizacionID}`);
  });
  return (
    <main className="carrito-container">
      <div className="carrito-header">
        <h1>Mi carrito</h1>
        <Link className="carrito-link-btn" to="/mis-pedidos">Mis pedidos</Link>
      </div>

      <div className="carrito-sucursal">
        <label className="carrito-sucursal-label">
          Sucursal
          <select value={sucursal?.sucursalID || 0} disabled={sending} onChange={e => {
            const branch = branches.data?.find(s => s.sucursalID === Number(e.target.value));
            if (branch) dispatch(setSucursal(branch));
          }}>
            <option value={0}>Seleccione una sucursal</option>
            {(branches.data ?? []).map(s => <option key={s.sucursalID} value={s.sucursalID}>{s.nombre}</option>)}
          </select>
        </label>
        <p className="carrito-note">Al cambiar de sucursal se revisa nuevamente la disponibilidad de los productos.</p>
        {branches.isLoading && <p className="carrito-status" role="status">Cargando sucursales…</p>}
        {branches.isError && (
          <div className="carrito-alert" role="alert">
            <span>No se pudieron cargar las sucursales.</span>
            <button className="carrito-btn carrito-btn-secondary carrito-btn-sm" onClick={branches.refetch}>Reintentar</button>
          </div>
        )}
      </div>

      {order && (
        <p className="carrito-status" role="status">
          <span>Pedido #{order.pedidoID}: {order.estado}. Total estimado: {formatearPrecio(order.totalEstimado)}.</span>
          <Link to="/mis-pedidos">Consultar estado</Link>
        </p>
      )}
      {error && <p className="carrito-alert" role="alert">{error}</p>}
      {customerId && cartState.query.isFetching && <p className="carrito-status" role="status">Cargando carrito de su cuenta…</p>}
      {customerId && cartState.query.isError && (
        <div className="carrito-alert" role="alert">
          <span>No se pudo cargar el carrito.</span>
          <button className="carrito-btn carrito-btn-secondary carrito-btn-sm" onClick={cartState.query.refetch}>Reintentar</button>
        </div>
      )}
      {stock.isFetching && <p className="carrito-status" role="status">Consultando disponibilidad…</p>}
      {cart.length > 0 && stock.isError && (
        <div className="carrito-alert" role="alert">
          <span>No se pudo consultar el stock.</span>
          <button className="carrito-btn carrito-btn-secondary carrito-btn-sm" onClick={stock.refetch}>Reintentar</button>
        </div>
      )}

      <div className="carrito-productos">
        <div className="carrito-main">
          {cart.length > 0 ? (
            <div className="collection-table">
              <table>
                <thead>
                  <tr>
                    <th>Producto</th>
                    <th>Cantidad</th>
                    <th>Subtotal estimado</th>
                    <th>Acciones</th>
                  </tr>
                </thead>
                <tbody>
                  {cart.map(p => {
                    const available = getAvailability(p.productoID);
                    return (
                      <tr key={p.productoID}>
                        <td>
                          <strong>{p.nombre}</strong>
                          {available && available.stock < p.cantidad && (
                            <p className="carrito-inline-alert" role="alert">Stock disponible: {available.stock}</p>
                          )}
                        </td>
                        <td>
                          <div className="carrito-qty-cell">
                            <input
                              className="number-input"
                              aria-label={`Cantidad de ${p.nombre}`}
                              type="number"
                              min={1}
                              step={1}
                              value={drafts[p.productoID] ?? p.cantidad}
                              disabled={sending || busy || p.productoActivo === false}
                              onChange={e => setDrafts(prev => ({ ...prev, [p.productoID]: e.target.value }))}
                            />
                            <button
                              className="carrito-btn carrito-btn-secondary carrito-btn-sm"
                              disabled={sending || busy || p.productoActivo === false}
                              onClick={() => run(() => cartState.setQuantity(p.productoID, Number(drafts[p.productoID] ?? p.cantidad)))}
                            >
                              Actualizar cantidad
                            </button>
                          </div>
                        </td>
                        <td>
                          <span>{formatearPrecio(priceFor(p) * p.cantidad)}</span>
                          {p.productoActivo === false && (
                            <p className="carrito-inline-alert">Producto inactivo: retírelo del carrito.</p>
                          )}
                        </td>
                        <td>
                          <button
                            className="carrito-btn carrito-btn-danger carrito-btn-sm"
                            disabled={sending || busy}
                            onClick={() => run(async () => {
                              await cartState.remove(p.productoID);
                              setDrafts(prev => { const next = { ...prev }; delete next[p.productoID]; return next; });
                            })}
                          >
                            Quitar
                          </button>
                        </td>
                      </tr>
                    );
                  })}
                </tbody>
              </table>
            </div>
          ) : (
            !busy && <p className="carrito-empty">No hay productos en el carrito.</p>
          )}

          <div className="carrito-main-footer">
            {cart.length > 0 && (
              <button
                className="carrito-btn carrito-btn-secondary"
                disabled={sending || busy}
                onClick={() => run(async () => { await cartState.clear(); setDrafts({}); })}
              >
                Vaciar carrito
              </button>
            )}
            {hasDrafts && <p className="carrito-inline-alert">Guarde las cantidades modificadas antes de enviar o cotizar.</p>}
          </div>
        </div>

        <div className="carrito-productos-total">
          <h2>Total estimado: {formatearPrecio(total)}</h2>
          <p className="carrito-note">
            El pedido no reserva existencias ni realiza un cobro. La sucursal revisará disponibilidad y precios al procesarlo.
          </p>
          <button
            className="btn-enviar-compra"
            disabled={!canSend || sending || quoteStatus.isLoading}
            onClick={send}
          >
            {sending ? "Enviando…" : "Enviar pedido a la tienda"}
          </button>
          {customerId && (
            <button
              className="carrito-btn carrito-btn-secondary"
              disabled={!cartState.ready || !cart.length || !sucursal?.sucursalID || busy || sending || quoteStatus.isLoading || hasDrafts}
              onClick={cotizar}
            >
              Crear cotización desde mi carrito
            </button>
          )}
        </div>
      </div>
    </main>
  );
}
export default Cart;
