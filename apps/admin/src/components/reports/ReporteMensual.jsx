import { useState } from "react";
import { getEmployeeSession } from "@store/auth";
import { useGetReporteMensualQuery } from "../../api/productosApi";
import { reportBranch, reportMonths } from "../../utils/reportWorkflow";
import { ReportBranchFilter, ReportResult } from "./ReportControls";
import MonthlyChart from "./MonthlyChart";
import "./Reports.css";
export default function ReporteMensual({ scope } = {}) {
  const session = getEmployeeSession();
  const [selected, setSelected] = useState(null);
  const [year, setYear] = useState(new Date().getFullYear());
  const [yearInput, setYearInput] = useState(String(year));
  const [month, setMonth] = useState("");
  const sucursalId = scope ? scope.sucursalId : reportBranch(session, selected);
  const reportYear = scope?.year ?? year;
  const query = useGetReporteMensualQuery({ anio: reportYear, sucursalId }, { skip: !session, refetchOnMountOrArgChange: true });
  const rows = query.currentData ?? [];
  const visible = month ? rows.filter(row => row.numeroMes === Number(month)) : rows;
  return <section className="reportes-container report-monthly"><header className="report-card-heading"><div><h3>Ventas mensuales por producto</h3><p>Unidades de ventas pagadas durante el año.</p></div><span className="report-pill">{reportYear}</span></header>
    {!scope && <><ReportBranchFilter value={sucursalId} onChange={setSelected} />
    <form className="report-controls" onSubmit={event => { event.preventDefault(); const value = Number(yearInput); if (Number.isInteger(value) && value >= 1 && value <= 9999) setYear(value); }}>
      <label>Año <input type="number" min="1" max="9999" required value={yearInput} onChange={event => setYearInput(event.target.value)} /></label><button>Consultar año</button>
    </form></>}
    <ReportResult query={query} empty={!rows.length}>
      <MonthlyChart rows={rows} year={reportYear} />
      <details className="report-details"><summary>Ver detalle de ventas por producto</summary>
      <label className="report-month-filter">Mes del detalle <select value={month} onChange={event => setMonth(event.target.value)}><option value="">Todos los meses</option>{reportMonths.map((name, index) => <option key={name} value={index + 1}>{name}</option>)}</select></label>
      {!visible.length ? <p role="status">No hay datos para este mes.</p> : <div className="report-table-wrap"><table className="table"><thead><tr><th>Producto</th><th>Año</th><th>Mes</th><th>Cantidad vendida</th></tr></thead><tbody>
        {visible.map(row => <tr key={`${row.productoID}-${row.numeroMes}`}><td>{row.nombre}</td><td>{row.anio}</td><td>{row.mes}</td><td>{row.cantidadVendida}</td></tr>)}
      </tbody></table></div>}</details>
    </ReportResult>
  </section>;
}
