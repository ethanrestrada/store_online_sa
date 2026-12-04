import { useGetReporteMensualQuery, useGetBajoStockQuery } from "../../api/productosApi";
import { monthlyTotals, reportMonths } from "../../utils/reportWorkflow";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faChartColumn, faBoxOpen, faCalendarDays, faTriangleExclamation } from "@fortawesome/free-solid-svg-icons";

export default function DashboardSummary({ scope }) {
  const monthly = useGetReporteMensualQuery({ anio: scope.year, sucursalId: scope.sucursalId }, { refetchOnMountOrArgChange: true });
  const stock = useGetBajoStockQuery(scope.sucursalId, { refetchOnMountOrArgChange: true });
  const rows = monthly.currentData ?? [];
  const totals = monthlyTotals(rows);
  const total = totals.reduce((sum, value) => sum + value, 0);
  const best = total > 0 ? reportMonths[totals.indexOf(Math.max(...totals))] : "Sin ventas";
  const cards = [
    { label: "Unidades vendidas", value: total.toLocaleString("es-GT"), detail: `Ventas pagadas · ${scope.year}`, icon: faChartColumn, query: monthly },
    { label: "Productos vendidos", value: new Set(rows.map(row => row.productoID)).size, detail: `Productos distintos · ${scope.year}`, icon: faBoxOpen, query: monthly },
    { label: "Mes con más ventas", value: best, detail: `Por unidades · ${scope.year}`, icon: faCalendarDays, query: monthly },
    { label: "Alertas de inventario", value: (stock.currentData ?? []).length, detail: "Existencias menores a 10 · hasta 20 resultados", icon: faTriangleExclamation, query: stock, warning: true },
  ];
  return <div className="dashboard-summary" aria-label="Resumen del negocio">
    {cards.map(card => <article className={`dashboard-stat${card.warning ? " dashboard-stat--warning" : ""}`} key={card.label}>
      <span className="dashboard-stat-icon"><FontAwesomeIcon icon={card.icon} /></span>
      <p>{card.label}</p><strong>{card.query.isError ? "No disponible" : card.query.isFetching || !card.query.currentData ? "…" : card.value}</strong>
      <small>{card.detail}</small>
      {card.query.isError && <button type="button" onClick={card.query.refetch}>Reintentar</button>}
    </article>)}
  </div>;
}
