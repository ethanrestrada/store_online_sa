import { useState } from "react";
import { getEmployeeSession } from "@store/auth";
import { useGetTopVendidosQuery } from "../../api/productosApi";
import { reportBranch } from "../../utils/reportWorkflow";
import { ReportBranchFilter, ReportResult } from "./ReportControls";
import "./Reports.css";
import RankingChart from "./RankingChart";
export default function TopVendidos({ scope } = {}) {
  const session = getEmployeeSession();
  const [selected, setSelected] = useState(null);
  const sucursalId = scope ? scope.sucursalId : reportBranch(session, selected);
  const query = useGetTopVendidosQuery(sucursalId, { skip: !session, refetchOnMountOrArgChange: true });
  const rows = query.currentData ?? [];
  const leaders = [...rows].sort((a, b) => b.cantidadVendida - a.cantidadVendida).slice(0, 10);
  return <section className="reportes-container"><header className="report-card-heading"><div><h3>Productos más vendidos</h3><p>Los 10 productos con mayor venta histórica.</p></div><span className="report-pill">Top 10</span></header>
    {!scope && <ReportBranchFilter value={sucursalId} onChange={setSelected} />}
    <ReportResult query={query} empty={!rows.length}>
      <RankingChart title="Unidades vendidas por producto" items={leaders.map(p => ({ id: `${p.productoID}-${p.sucursalID ?? "all"}`, label: p.nombre, detail: p.marca, value: Number(p.cantidadVendida) }))} />
      <details className="report-details report-details--products"><summary>Ver tabla de productos · {rows.length} resultados (máximo 100)</summary><div className="report-table-wrap">
      <table className="table"><thead><tr><th>Producto</th><th>Marca</th><th>Categoría</th><th>Vendidos</th></tr></thead><tbody>
        {rows.map(p => <tr key={`${p.productoID}-${p.sucursalID ?? "all"}`}><td>{p.nombre}</td><td>{p.marca}</td><td>{p.categoria}</td><td>{p.cantidadVendida}</td></tr>)}
      </tbody></table></div></details>
    </ReportResult>
  </section>;
}
