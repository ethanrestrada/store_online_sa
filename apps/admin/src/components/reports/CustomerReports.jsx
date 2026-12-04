import { useState } from "react";
import { Link } from "react-router-dom";
import { getEmployeeSession } from "@store/auth";
import { useGetClientesFrecuentesQuery, useGetComprasReporteQuery } from "../../api/productosApi";
import { reportBranch, reportDateRange, validateReportRange } from "../../utils/reportWorkflow";
import { formatearPrecio } from "../../utils/productUtil";
import { ReportBranchFilter, ReportResult, ReportPagination } from "./ReportControls";
import "./Reports.css";
import RankingChart from "./RankingChart";
export default function CustomerReports({ kind, scope }) {
  const frequent = kind === "frequent";
  const session = getEmployeeSession();
  const [selected, setSelected] = useState(null);
  const [draft, setDraft] = useState(reportDateRange);
  const [applied, setApplied] = useState(draft);
  const [page, setPage] = useState(1);
  const [error, setError] = useState("");
  const sucursalId = scope ? scope.sucursalId : reportBranch(session, selected);
  const useReportQuery = frequent ? useGetClientesFrecuentesQuery : useGetComprasReporteQuery;
  const query = useReportQuery({ ...applied, sucursalId, pageNumber: page, pageSize: 10 }, { skip: !session, refetchOnMountOrArgChange: true });
  const rows = query.currentData?.items ?? [];
  const submit = event => {
    event.preventDefault();
    const message = validateReportRange(draft);
    if (message) { setError(message); return; }
    if (draft.clienteId && (!Number.isSafeInteger(Number(draft.clienteId)) || Number(draft.clienteId) <= 0)) { setError("El ID del cliente debe ser positivo."); return; }
    setError(""); setApplied({ ...draft }); setPage(1);
  };
  return <section className="reportes-container"><header className="report-card-heading"><div><h3>{frequent ? "Clientes frecuentes" : "Compras por rango de fechas"}</h3>
    <p>{frequent ? "Ordenados por número de compras, importe y cliente." : "Consulta las ventas pagadas y abre su detalle."}</p></div><span className="report-pill">{query.currentData?.totalCount ?? "—"} {frequent ? "clientes" : "compras"}</span></header>
    {!scope && <ReportBranchFilter value={sucursalId} onChange={value => { setSelected(value); setPage(1); }} />}
    <form className="report-controls" onSubmit={submit}>
      <label>Desde <input type="date" required value={draft.fechaDesde} onChange={event => setDraft({ ...draft, fechaDesde: event.target.value })} /></label>
      <label>Hasta <input type="date" required value={draft.fechaHasta} onChange={event => setDraft({ ...draft, fechaHasta: event.target.value })} /></label>
      {!frequent && <label>ID del cliente (opcional) <input type="number" min="1" step="1" value={draft.clienteId ?? ""} onChange={event => setDraft({ ...draft, clienteId: event.target.value })} /></label>}
      <button>Consultar período</button>
    </form>
    {error && <p role="alert">{error}</p>}
    <p className="report-note">Período consultado: {applied.fechaDesde} al {applied.fechaHasta}</p>
    <ReportResult query={query} empty={!rows.length}>
      <div className={frequent ? "customer-report-comparison" : ""}>
      {frequent && <RankingChart title={`Compras por cliente · página ${page}`} unit="compras" tone="teal" items={rows.map(row => ({ id: row.clienteID, label: row.nombre, value: Number(row.compras) }))} />}
      <div className="report-table-wrap">{frequent ? <table className="table"><thead><tr><th>Cliente</th><th>Compras</th><th>Total comprado</th><th>Última compra</th></tr></thead><tbody>
        {rows.map(row => <tr key={row.clienteID}><td>{row.nombre}</td><td>{row.compras}</td><td>{formatearPrecio(row.totalComprado)}</td><td>{row.ultimaCompra.slice(0, 10)}</td></tr>)}
      </tbody></table> : <table className="table"><thead><tr><th>Venta</th><th>Fecha</th><th>Cliente</th><th>Sucursal</th><th>Total</th></tr></thead><tbody>
        {rows.map(row => <tr key={row.ventaID}><td><Link to={`/ventas/${row.ventaID}`}>{row.serie}</Link></td><td>{row.fecha.slice(0, 10)}</td><td>{row.cliente}</td><td>{row.sucursal}</td><td>{formatearPrecio(row.total)}</td></tr>)}
      </tbody></table>}</div>
      </div>
    </ReportResult>
    <ReportPagination page={page} result={query.currentData} disabled={query.isFetching || query.isError} onChange={setPage} />
  </section>;
}
