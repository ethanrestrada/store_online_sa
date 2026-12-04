import { useState } from "react";
import { Link, useParams } from "react-router-dom";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faArrowLeft, faCircleArrowLeft, faCircleArrowRight } from "@fortawesome/free-solid-svg-icons";
import { getEmployeeSession } from "@store/auth";
import { CotizacionDocument } from "@store/ui";
import { useGetCotizacionesQuery, useGetCotizacionQuery, useGetQuoteProductsQuery, useUpdateCotizacionMutation, useSetQuoteStateMutation } from "../api/cotizacionesApi";
import { useGetSucursalBusquedaQuery } from "../api/sucursalesApi";
import { formatearPrecio } from "../utils/productUtil";
import Loader from "../components/Loader";
import DocumentFilters from "../components/DocumentFilters";
import { emptyDocumentFilters } from "../utils/documentFilters";
import "../components/collection/Collection.css";
import "../components/collection/CollectionTable.css";
import "./Pedidos.css";
import "./Cotizaciones.css";

function QuoteDetail({ id, scope }) {
  const [search, setSearch] = useState("");
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  const query = useGetCotizacionQuery({ id, scope }, { refetchOnMountOrArgChange: true });
  const quote = query.currentData;
  const branches = useGetSucursalBusquedaQuery({});
  const products = useGetQuoteProductsQuery({ sucursalId: quote?.sucursalID, busqueda: search }, { skip: !quote || !search });
  const [update, updating] = useUpdateCotizacionMutation();
  const [state, changing] = useSetQuoteStateMutation();
  const run = async operation => {
    setError(""); setMessage("");
    try { await operation(); setMessage("Cotización actualizada."); }
    catch (err) { setError(err.data?.mensaje || "No se pudo confirmar la operación. Consulte el estado antes de reintentar."); }
  };
  if (query.isLoading || branches.isLoading) {
    return (
      <main className="collection">
        <Loader />
      </main>
    );
  }
  if (query.isError || !quote || branches.isError) {
    return (
      <main className="collection">
        <div className="admin-alert" role="alert">
          <span>No se pudo consultar la cotización o no tiene acceso.</span>
          <button className="admin-btn admin-btn-secondary" onClick={() => { query.refetch(); branches.refetch(); }}>Reintentar</button>
        </div>
      </main>
    );
  }
  return (
    <main className="collection">
      <Link className="admin-quote-back" to="/cotizaciones">
        <FontAwesomeIcon icon={faArrowLeft} /> Volver a cotizaciones
      </Link>
      {error && <p className="admin-alert" role="alert">{error}</p>}
      {message && <p className="admin-status-msg" role="status">{message}</p>}
      <CotizacionDocument quote={quote} employee branches={branches.data || []} products={products.currentData || []}
        formatPrice={formatearPrecio} onSearch={setSearch} onBranch={() => {}} searchLoading={products.isFetching}
        searchError={products.isError} onRetrySearch={products.refetch} busy={query.isFetching || updating.isLoading || changing.isLoading}
        onSave={body => run(() => update({ id, ...body }).unwrap())} onState={estado => run(() => state({ id, estado }).unwrap())} />
    </main>
  );
}

export default function Cotizaciones() {
  const { id } = useParams();
  const scope = getEmployeeSession()?.id;
  const [pageNumber, setPage] = useState(1);
  const [filters, setFilters] = useState(emptyDocumentFilters);
  const query = useGetCotizacionesQuery({ scope, pageNumber, ...filters }, { skip: !!id, refetchOnMountOrArgChange: true });
  if (id) return <QuoteDetail key={id} id={id} scope={scope} />;
  return (
    <main className="collection">
      <div className="collection-header">
        <div className="collection-header-title">
          <h2>Cotizaciones</h2>
          <span>{query.currentData?.totalCount ?? 0} cotizaciones registradas</span>
          <p className="admin-pedidos-subtitle">
            Abra un borrador con Revisar y emitir y pulse Emitir cotización en el detalle para que el cliente pueda aceptarlo o rechazarlo. La emisión no mueve existencias.
          </p>
        </div>
      </div>

      <DocumentFilters value={filters} states={["BORRADOR", "EMITIDA", "ACEPTADA", "RECHAZADA", "ANULADA"]}
        onApply={next => { setFilters(next); setPage(1); }} />

      {query.isError && (
        <div className="admin-alert" role="alert">
          <span>No se pudo consultar cotizaciones.</span>
          <button className="admin-btn admin-btn-secondary" onClick={query.refetch}>Reintentar</button>
        </div>
      )}

      <div className="collection-content">
        {query.isFetching ? (
          <Loader />
        ) : (
          <div className="collection-table">
            <table>
              <thead>
                <tr>
                  <th>Cotización</th>
                  <th>Cliente</th>
                  <th>Sucursal</th>
                  <th>Estado</th>
                  <th>Total estimado</th>
                  <th>Acciones</th>
                </tr>
              </thead>
              <tbody>
                {(query.currentData?.items || []).map(q => (
                  <tr key={q.cotizacionID}>
                    <td>
                      <Link className="admin-quote-link" to={`/cotizaciones/${q.cotizacionID}`}>
                        Cotización #{q.cotizacionID}
                      </Link>
                    </td>
                    <td>{q.nombreCliente || `Cliente #${q.clienteID}`}</td>
                    <td>{q.nombreSucursal || `Sucursal #${q.sucursalID}`}</td>
                    <td>
                      <span className={`admin-badge admin-badge--${q.estado.toLowerCase()}`}>{q.estado}</span>
                    </td>
                    <td>{formatearPrecio(q.totalEstimado)}</td>
                    <td>
                      <Link className="admin-btn admin-btn-secondary" to={`/cotizaciones/${q.cotizacionID}`}>
                        {q.estado === "BORRADOR" ? "Revisar y emitir" : "Ver detalle"}
                      </Link>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
            {query.currentData?.totalCount === 0 && (
              <p className="admin-empty-state">No hay cotizaciones que coincidan con los filtros.</p>
            )}
          </div>
        )}
      </div>

      <nav className="collection-nav" aria-label="Páginas de cotizaciones">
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
