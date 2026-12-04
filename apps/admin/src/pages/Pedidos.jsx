import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { useDispatch } from "react-redux";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faCircleArrowLeft, faCircleArrowRight } from "@fortawesome/free-solid-svg-icons";
import { useGetPedidosQuery, useConvertirPedidoMutation, useAnularPedidoMutation } from "../api/pedidosApi";
import { ventasApi } from "../api/ventasApi";
import { formatearPrecio } from "../utils/productUtil";
import Loader from "../components/Loader";
import DocumentFilters from "../components/DocumentFilters";
import { emptyDocumentFilters } from "../utils/documentFilters";
import { getEmployeeSession } from "@store/auth";
import "../components/collection/Collection.css";
import "./Pedidos.css";

export default function Pedidos() {
  const [pageNumber, setPage] = useState(1);
  const [filters, setFilters] = useState({ ...emptyDocumentFilters, estado: "PENDIENTE" });
  const [error, setError] = useState("");
  const query = useGetPedidosQuery({ pageNumber, ...filters, scope: getEmployeeSession()?.id }, { refetchOnMountOrArgChange: true });
  const [convertir, converting] = useConvertirPedidoMutation();
  const [anular, canceling] = useAnularPedidoMutation();
  const dispatch = useDispatch();
  const navigate = useNavigate();

  const act = async (id, convert) => {
    setError("");
    try {
      const result = await (convert ? convertir(id) : anular(id)).unwrap();
      if (convert) {
        dispatch(ventasApi.util.resetApiState());
        navigate(`/ventas/${result.ventaID}/edit`);
      }
    } catch (err) {
      setError(typeof err.data === "string" ? err.data : err.data?.mensaje || "No se pudo procesar el pedido. Actualice su estado antes de reintentar.");
    }
  };

  return (
    <main className="collection">
      <div className="collection-header">
        <div className="collection-header-title">
          <h2>Pedidos de clientes</h2>
          <span>{query.currentData?.totalCount ?? 0} pedidos encontrados</span>
          <p className="admin-pedidos-subtitle">
            Convertir crea una venta pendiente con precios y disponibilidad revisados. El stock se descuenta al marcar la venta como pagada.
          </p>
        </div>
      </div>

      <DocumentFilters value={filters} states={["PENDIENTE", "CONVERTIDO", "ANULADO"]}
        onApply={next => { setFilters(next); setPage(1); }} />

      {(error || query.isError) && (
        <div className="admin-alert" role="alert">
          <span>{error || "No se pudieron cargar los pedidos."}</span>
          <button className="admin-btn admin-btn-secondary" onClick={query.refetch}>Reintentar</button>
        </div>
      )}

      <div className="collection-content">
        {query.isFetching ? (
          <Loader />
        ) : (
          <div className="admin-pedidos-list">
            {(query.currentData?.items ?? []).map(p => (
              <article key={p.pedidoID} className="admin-pedido-card">
                <div className="admin-pedido-card-header">
                  <h3>Pedido #{p.pedidoID}</h3>
                  <span className={`admin-badge admin-badge--${p.estado.toLowerCase()}`}>{p.estado}</span>
                </div>
                <p className="admin-pedido-meta">
                  {p.nombreCliente} · {p.nombreSucursal} · <strong>{formatearPrecio(p.totalEstimado)} estimados</strong>
                </p>
                <ul className="admin-pedido-items">
                  {p.detalles.map(d => (
                    <li key={d.productoID}>{d.nombreProducto}: {d.cantidad} × {formatearPrecio(d.precioUnitario)}</li>
                  ))}
                </ul>
                <div className="admin-pedido-actions">
                  {p.ventaID && (
                    <Link className="admin-btn admin-btn-secondary" to={`/ventas/${p.ventaID}/edit`}>
                      Abrir venta #{p.ventaID}
                    </Link>
                  )}
                  {p.estado === "PENDIENTE" && (
                    <>
                      <button
                        className="admin-btn"
                        disabled={converting.isLoading || canceling.isLoading || query.isFetching}
                        onClick={() => act(p.pedidoID, true)}
                      >
                        Convertir en venta pendiente
                      </button>
                      <button
                        className="admin-btn admin-btn-danger"
                        disabled={converting.isLoading || canceling.isLoading || query.isFetching}
                        onClick={() => act(p.pedidoID, false)}
                      >
                        Anular pedido
                      </button>
                    </>
                  )}
                </div>
              </article>
            ))}
            {query.currentData?.totalCount === 0 && (
              <p className="admin-empty-state">No hay pedidos que coincidan con los filtros.</p>
            )}
          </div>
        )}
      </div>

      <nav className="collection-nav" aria-label="Páginas de pedidos">
        <button disabled={pageNumber <= 1 || query.isFetching} onClick={() => setPage(p => p - 1)}>
          <FontAwesomeIcon icon={faCircleArrowLeft} />
          <span>Anterior</span>
        </button>
        <span>Página {pageNumber}</span>
        <button disabled={!query.currentData || pageNumber >= query.currentData.totalPages || query.isFetching} onClick={() => setPage(p => p + 1)}>
          <span>Siguiente</span>
          <FontAwesomeIcon icon={faCircleArrowRight} />
        </button>
      </nav>
    </main>
  );
}
