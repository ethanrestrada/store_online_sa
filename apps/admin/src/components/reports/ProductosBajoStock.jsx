import { useState } from "react";
import { getEmployeeSession } from "@store/auth";
import { useGetBajoStockQuery } from "../../api/productosApi";
import { reportBranch } from "../../utils/reportWorkflow";
import { ReportBranchFilter, ReportResult } from "./ReportControls";
import "./Reports.css";
import RankingChart from "./RankingChart";
export default function ProductosBajoStock({ scope } = {}) {
  const session = getEmployeeSession();
  const [selected, setSelected] = useState(null);
  const sucursalId = scope ? scope.sucursalId : reportBranch(session, selected);
  const query = useGetBajoStockQuery(sucursalId, { skip: !session, refetchOnMountOrArgChange: true });
  const rows = query.currentData ?? [];
  const critical = [...rows].sort((a, b) => a.stock - b.stock).slice(0, 10);
  return <section className="reportes-container"><header className="report-card-heading"><div><h3>Inventario por reponer</h3><p>Hasta 10 productos con menor existencia, por sucursal.</p></div><span className="report-pill report-pill--warning">Bajo stock</span></header>
    {!scope && <ReportBranchFilter value={sucursalId} onChange={setSelected} />}
    <ReportResult query={query} empty={!rows.length}>
      <RankingChart title="Existencias actuales · escala de 0 a 10" tone="amber" maximum={10} items={critical.map(p => ({ id: `${p.productoID}-${p.sucursalID}`, label: p.nombre, detail: `Sucursal #${p.sucursalID}`, value: Number(p.stock) }))} />
      <p className="report-note">Alerta: menos de 10 unidades. Los productos con 0 unidades están agotados.</p>
      <details className="report-details report-details--products"><summary>Ver tabla de inventario · {rows.length} resultados (máximo 20)</summary><div className="report-table-wrap">
      <table className="table"><thead><tr><th>Producto</th><th>Marca</th><th>Categoría</th><th>Stock</th><th>Sucursal ID</th></tr></thead><tbody>
        {rows.map(p => <tr key={`${p.productoID}-${p.sucursalID ?? "all"}`}><td>{p.nombre}</td><td>{p.marca}</td><td>{p.categoria}</td><td>{p.stock}</td><td>{p.sucursalID}</td></tr>)}
      </tbody></table></div></details>
    </ReportResult>
  </section>;
}
