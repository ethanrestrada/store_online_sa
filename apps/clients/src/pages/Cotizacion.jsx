import { useState } from "react";
import { Link, useLocation, useNavigate, useParams } from "react-router-dom";
import { useSelector } from "react-redux";
import { CotizacionDocument } from "@store/ui";
import useCustomerId from "../hooks/useCustomerId";
import { useGetSucursalBusquedaQuery } from "../api/sucursalesApi";
import { useGetBuscarProductosCotizacionQuery } from "../api/productosApi";
import { useCreateCotizacionMutation, useGetCotizacionQuery, useGetCotizacionesQuery, useSetQuoteStateMutation, useUpdateCotizacionMutation } from "../api/cotizacionesApi";
import { formatearPrecio } from "../utils/productoUtil";
import "./Cotizacion.css";

function QuoteDetail({ id, customerId }) {
  const navigate = useNavigate();
  const selectedBranch = useSelector(state => state.sucursal?.sucursalID || 0);
  const [branch, setBranch] = useState(selectedBranch);
  const [search, setSearch] = useState("");
  const [message, setMessage] = useState("");
  const [error, setError] = useState("");
  const query = useGetCotizacionQuery({ id, customerId }, { skip: !id, refetchOnMountOrArgChange: true });
  const quote = query.currentData;
  const branches = useGetSucursalBusquedaQuery("");
  const products = useGetBuscarProductosCotizacionQuery({ busqueda: search, sucursalId: quote?.sucursalID || branch }, { skip: !search || !(quote?.sucursalID || branch) });
  const [create, creating] = useCreateCotizacionMutation();
  const [update, updating] = useUpdateCotizacionMutation();
  const [state, changing] = useSetQuoteStateMutation();
  const run = async operation => {
    setError(""); setMessage("");
    try {
      const result = await operation();
      if (!id) navigate(`/cotizaciones/${result.cotizacionID}`, { replace: true });
      else setMessage("Cotización guardada.");
    } catch (err) { setError(err.data?.mensaje || "No se pudo confirmar el guardado. Consulte sus cotizaciones antes de reintentar."); }
  };
  if ((id && query.isLoading) || branches.isLoading) {
    return (
      <main className="cotizacion-container">
        <p className="cotizacion-status" role="status">Cargando cotización…</p>
      </main>
    );
  }
  if ((id && (query.isError || !quote)) || branches.isError) {
    return (
      <main className="cotizacion-container">
        <div className="cotizacion-alert" role="alert">
          <span>No se pudo consultar la cotización.</span>
          <button className="cotizacion-btn-primary" onClick={() => { if (id) query.refetch(); branches.refetch(); }}>Reintentar</button>
        </div>
      </main>
    );
  }
  return (
    <main className="cotizacion-container">
      <Link className="cotizacion-back-link" to="/cotizaciones">← Mis cotizaciones</Link>
      {error && <p className="cotizacion-alert" role="alert">{error}</p>}
      {message && <p className="cotizacion-status" role="status">{message}</p>}
      <CotizacionDocument quote={quote} initialBranch={branch} branches={branches.data || []} products={products.currentData || []}
        onSearch={setSearch} onBranch={setBranch} formatPrice={formatearPrecio} searchLoading={products.isFetching}
        searchError={products.isError} onRetrySearch={products.refetch}
        busy={query.isFetching || creating.isLoading || updating.isLoading || changing.isLoading}
        onSave={body => run(() => id ? update({ id, ...body }).unwrap() : create(body).unwrap())}
        onState={estado => run(() => state({ id, estado }).unwrap())} />
    </main>
  );
}

export default function Cotizacion() {
  const { id } = useParams();
  const location = useLocation();
  const customerId = useCustomerId();
  const [pageNumber, setPage] = useState(1);
  const [estado, setEstado] = useState("");
  const detail = Boolean(id || location.pathname.endsWith("/new"));
  const query = useGetCotizacionesQuery({ customerId, pageNumber, estado }, { skip: !customerId || detail, refetchOnMountOrArgChange: true, refetchOnFocus: true });
  if (!customerId) {
    return (
      <main className="cotizacion-container">
        <section className="cotizacion-auth-card">
          <h1>Cotizaciones</h1>
          <p>Inicie sesión para guardar y consultar sus cotizaciones.</p>
          <Link className="cotizacion-btn-primary" to="/login">Iniciar sesión</Link>
        </section>
      </main>
    );
  }
  if (detail) return <QuoteDetail key={`${customerId}:${id || "new"}`} id={id} customerId={customerId} />;
  return (
    <main className="cotizacion-container">
      <div className="cotizacion-header">
        <h1>Mis cotizaciones</h1>
        <Link className="cotizacion-btn-primary" to="/cotizaciones/new">Nueva cotización</Link>
      </div>
      <div className="cotizacion-filter">
        <label>
          Estado
          <select value={estado} onChange={e => { setEstado(e.target.value); setPage(1); }}>
            <option value="">Todos</option>
            {["BORRADOR", "EMITIDA", "ACEPTADA", "RECHAZADA", "ANULADA"].map(s => <option key={s}>{s}</option>)}
          </select>
        </label>
      </div>
      {query.isFetching && <p className="cotizacion-status" role="status">Cargando cotizaciones…</p>}
      {query.isError && (
        <div className="cotizacion-alert" role="alert">
          <span>No se pudo cargar sus cotizaciones.</span>
          <button className="cotizacion-btn-primary" onClick={query.refetch}>Reintentar</button>
        </div>
      )}
      <div className="cotizacion-list">
        {(query.currentData?.items || []).map(q => (
          <article key={q.cotizacionID} className="cotizacion-card">
            <div className="cotizacion-card-info">
              <Link className="cotizacion-card-link" to={`/cotizaciones/${q.cotizacionID}`}>
                Cotización #{q.cotizacionID}
              </Link>
              <span className={`cotizacion-badge cotizacion-badge--${q.estado.toLowerCase()}`}>{q.estado}</span>
              <span><strong>{formatearPrecio(q.totalEstimado)}</strong></span>
            </div>
            <Link className="cotizacion-back-link" to={`/cotizaciones/${q.cotizacionID}`}>Ver detalle →</Link>
          </article>
        ))}
        {query.currentData?.totalCount === 0 && (
          <p className="cotizacion-empty">No tiene cotizaciones con este estado.</p>
        )}
      </div>
      <nav className="cotizacion-nav" aria-label="Páginas de cotizaciones">
        <button disabled={pageNumber <= 1 || query.isFetching} onClick={() => setPage(p => p - 1)}>Anterior</button>
        <span>Página {pageNumber}</span>
        <button disabled={!query.currentData || pageNumber >= query.currentData.totalPages || query.isFetching} onClick={() => setPage(p => p + 1)}>Siguiente</button>
      </nav>
    </main>
  );
}
