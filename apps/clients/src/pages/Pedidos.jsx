import { useState } from "react";
import { Navigate, Link } from "react-router-dom";
import { getCustomerId } from "@store/auth";
import { useGetPedidosQuery, useAnularPedidoMutation } from "../api/pedidosApi";
import { formatearPrecio } from "../utils/productoUtil";
import "./Pedidos.css";

export default function Pedidos() {
  const customerId = getCustomerId();
  const [pageNumber, setPage] = useState(1);
  const [error, setError] = useState("");
  const query = useGetPedidosQuery({ pageNumber, customerId }, { skip: !customerId, refetchOnMountOrArgChange: true });
  const [anular, status] = useAnularPedidoMutation();
  if (!customerId || query.error?.status === 401) return <Navigate to="/login" replace />;
  const cancel = async id => {
    setError("");
    try { await anular(id).unwrap(); } catch { setError("No se pudo anular el pedido. Actualice su estado antes de reintentar."); }
  };
  return (
    <main className="pedidos-client-container">
      <div className="pedidos-client-header">
        <h1>Mis pedidos</h1>
        <Link className="pedidos-client-back" to="/shopping-cart">Volver al carrito</Link>
      </div>
      <p className="pedidos-client-subtitle">
        Los pedidos no reservan stock ni realizan cobros. Los importes son estimados hasta su procesamiento por la sucursal.
      </p>
      {query.isFetching && <p className="pedidos-client-status" role="status">Cargando pedidos…</p>}
      {(error || query.isError) && (
        <div className="pedidos-client-alert" role="alert">
          <span>{error || "No se pudieron cargar los pedidos."}</span>
          <button className="pedidos-client-btn" onClick={query.refetch}>Reintentar</button>
        </div>
      )}
      <div className="pedidos-client-list">
        {(query.currentData?.items ?? []).map(p => (
          <article key={p.pedidoID} className="pedidos-client-card">
            <div className="pedidos-client-card-top">
              <h2>Pedido #{p.pedidoID}</h2>
              <span className={`pedidos-client-badge pedidos-client-badge--${p.estado.toLowerCase()}`}>{p.estado}</span>
            </div>
            <p className="pedidos-client-meta">
              {p.nombreSucursal} · {new Date(p.fecha).toLocaleString("es-GT")} · <strong>{formatearPrecio(p.totalEstimado)}</strong>
            </p>
            <details className="pedidos-client-details">
              <summary>Ver productos</summary>
              <ul>{p.detalles.map(d => <li key={d.productoID}>{d.nombreProducto}: {d.cantidad} × {formatearPrecio(d.precioUnitario)}</li>)}</ul>
            </details>
            {p.ventaID && <p className="pedidos-client-processed">Procesado por la sucursal como venta #{p.ventaID}.</p>}
            {p.estado === "PENDIENTE" && (
              <button
                className="pedidos-client-btn pedidos-client-btn-danger"
                disabled={status.isLoading}
                onClick={() => cancel(p.pedidoID)}
              >
                Anular pedido
              </button>
            )}
          </article>
        ))}
        {query.currentData?.totalCount === 0 && (
          <p className="pedidos-client-empty">No tiene pedidos guardados.</p>
        )}
      </div>
      <nav className="pedidos-client-nav" aria-label="Páginas de pedidos">
        <button disabled={pageNumber <= 1 || query.isFetching} onClick={() => setPage(p => p - 1)}>Anterior</button>
        <span>Página {pageNumber}</span>
        <button disabled={!query.currentData || pageNumber >= query.currentData.totalPages || query.isFetching} onClick={() => setPage(p => p + 1)}>Siguiente</button>
      </nav>
    </main>
  );
}
