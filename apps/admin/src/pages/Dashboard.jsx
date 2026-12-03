import SelectMenu from "../components/form/SelectMenu";
import Loader from "../components/Loader";
import TopVendidos from "../components/reports/TopVendidos";
import "./Dashboard.css";
import ProductosBajoStock from "../components/reports/ProductosBajoStock";
import ReporteMensual from "../components/reports/ReporteMensual";

function Dashboard() {
  // const { data: sucursales = [], isLoading } = useGetSucursalBusquedaQuery("");

  // const [sucursal, setSucursal] = useState(null);

  return (
    <div className="dashboard-container">
      <div className="dashboard-content">
        <h1>Dashboard</h1>
        {/* <SelectMenu
          options={sucursales.map((s) => ({
            label: s.nombre,
            order: s.sucursalID,
          }))}
          onChange={(item) => setSucursal(item)}
        /> */}
        <TopVendidos />
        <ProductosBajoStock />
        <ReporteMensual />
      </div>
    </div>
  );
}

export default Dashboard;
