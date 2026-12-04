import TopVendidos from "../components/reports/TopVendidos";
import ProductosBajoStock from "../components/reports/ProductosBajoStock";
import ReporteMensual from "../components/reports/ReporteMensual";
import CustomerReports from "../components/reports/CustomerReports";
import DashboardSummary from "../components/reports/DashboardSummary";
import { ReportBranchFilter } from "../components/reports/ReportControls";
import { getEmployeeSession } from "@store/auth";
import { reportBranch } from "../utils/reportWorkflow";
import { useRef, useState } from "react";
import { Link } from "react-router-dom";
import "./Dashboard.css";
const dashboardTabs = [
  { id: "rendimiento", label: "Rendimiento" },
  { id: "productos", label: "Productos" },
  { id: "clientes", label: "Clientes" },
];
export default function Dashboard() {
  const session = getEmployeeSession();
  const [selected, setSelected] = useState(null);
  const [year, setYear] = useState(new Date().getFullYear());
  const [draftYear, setDraftYear] = useState(String(year));
  const [activeTab, setActiveTab] = useState("rendimiento");
  const tabButtons = useRef([]);
  const navigateTabs = (event, index) => {
    let next;
    if (event.key === "ArrowRight") next = (index + 1) % dashboardTabs.length;
    else if (event.key === "ArrowLeft") next = (index + dashboardTabs.length - 1) % dashboardTabs.length;
    else if (event.key === "Home") next = 0;
    else if (event.key === "End") next = dashboardTabs.length - 1;
    else return;
    event.preventDefault();
    setActiveTab(dashboardTabs[next].id);
    tabButtons.current[next]?.focus();
  };
  const scope = { sucursalId: reportBranch(session, selected), year };
  return <main className="dashboard-container"><div className="dashboard-content">
    <header className="dashboard-header">
      <div><p className="dashboard-eyebrow">STORE ONLINE · ADMINISTRACIÓN</p><h1>Dashboard</h1>
        <p>Ventas, inventario y clientes en un solo lugar.</p></div>
      <div className="dashboard-shortcuts"><Link to="/pedidos">Ver pedidos</Link><Link to="/ventas">Ver ventas ↗</Link></div>
    </header>
    <div className="dashboard-toolbar">
      <ReportBranchFilter value={scope.sucursalId} onChange={setSelected} />
    </div>
    <div className="dashboard-tabs" role="tablist" aria-label="Secciones del dashboard">
      {dashboardTabs.map((tab, index) => <button key={tab.id} type="button" role="tab"
        id={`dashboard-tab-${tab.id}`} aria-controls={`dashboard-panel-${tab.id}`}
        aria-selected={activeTab === tab.id} tabIndex={activeTab === tab.id ? 0 : -1}
        ref={element => { tabButtons.current[index] = element; }}
        onClick={() => setActiveTab(tab.id)} onKeyDown={event => navigateTabs(event, index)}>{tab.label}</button>)}
    </div>
    <section className="dashboard-panel" role="tabpanel" id="dashboard-panel-rendimiento" aria-labelledby="dashboard-tab-rendimiento" hidden={activeTab !== "rendimiento"} tabIndex={0}>
      <div className="dashboard-toolbar dashboard-year-filter">
      <form onSubmit={event => { event.preventDefault(); const next = Number(draftYear); if (Number.isInteger(next) && next >= 1 && next <= 9999) setYear(next); }}>
        <label>Año del resumen de ventas<input type="number" min="1" max="9999" required value={draftYear} onChange={event => setDraftYear(event.target.value)} /></label>
        <button type="submit">Consultar año</button>
      </form>
    </div>
    <DashboardSummary scope={scope} />
    <div className="dashboard-section-heading"><div><p className="dashboard-eyebrow">RENDIMIENTO</p><h2>Evolución de ventas</h2></div><span>Unidades · {year}</span></div>
    <ReporteMensual scope={scope} />
    </section>
    <section className="dashboard-panel" role="tabpanel" id="dashboard-panel-productos" aria-labelledby="dashboard-tab-productos" hidden={activeTab !== "productos"} tabIndex={0}>
    <div className="dashboard-section-heading"><div><p className="dashboard-eyebrow">PRODUCTOS</p><h2>Demanda y disponibilidad</h2></div><span>Ventas históricas e inventario actual</span></div>
    <div className="dashboard-grid"><TopVendidos scope={scope} /><ProductosBajoStock scope={scope} /></div>
    </section>
    <section className="dashboard-panel" role="tabpanel" id="dashboard-panel-clientes" aria-labelledby="dashboard-tab-clientes" hidden={activeTab !== "clientes"} tabIndex={0}>
    <div className="dashboard-section-heading"><div><p className="dashboard-eyebrow">CLIENTES</p><h2>Actividad comercial</h2></div><span>Consulta por período</span></div>
    <CustomerReports key={`frequent-${scope.sucursalId}`} kind="frequent" scope={scope} />
    <CustomerReports key={`purchases-${scope.sucursalId}`} kind="purchases" scope={scope} />
    </section>
  </div></main>;
}
