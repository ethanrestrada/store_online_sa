import { useState } from "react";
import SelectMenu from "../form/SelectMenu";
import { useGetReporteMensualQuery } from "../../api/productosApi";
import { useGetSucursalBusquedaQuery } from "../../api/sucursalesApi";

const meses = [
  {
    order: 1,
    label: "Enero",
  },
  {
    order: 2,
    label: "Febrero",
  },
  {
    order: 3,
    label: "Marzo",
  },
  {
    order: 4,
    label: "Abril",
  },
  {
    order: 5,
    label: "Mayo",
  },
  {
    order: 6,
    label: "Junio",
  },
  {
    order: 7,
    label: "Julio",
  },
  {
    order: 8,
    label: "Agosto",
  },
  {
    order: 9,
    label: "Septiembre",
  },
  {
    order: 10,
    label: "Octubre",
  },
  {
    order: 11,
    label: "Noviembre",
  },
  {
    order: 12,
    label: "Diciembre",
  },
];

function ReporteMensual() {
  const [mes, setMes] = useState(1);
  const [sucursal, setSucursal] = useState(null);

  const { data: reporte = [], isLoading } = useGetReporteMensualQuery({
    mes: mes || null,
    sucursalId: sucursal || null,
  });

  const { data: sucursales = [], isLoading: isLoadingSucursal } =
    useGetSucursalBusquedaQuery("");

  return (
    <div className="reporte-container">
      {isLoading || isLoadingSucursal ? (
        <p className="cargando">Cargando...</p>
      ) : (
        <div className="reportes-container">
          <span>Sucursal</span>
          <SelectMenu
            options={sucursales.map((s) => ({
              label: s.nombre,
              order: s.sucursalID,
            }))}
            onChange={(item) => setSucursal(item)}
          />
          <span>Mes</span>
          <SelectMenu options={meses} onChange={(item) => setMes(item)} />
          <div className="reporte">
            <div className="reporte-head">
              <div>
                <h3 className="reporte-title">
                  Reporte de Productos Más Vendidos por Mes
                </h3>
                <p className="reporte-subtitle">Resumen mensual de ventas</p>
              </div>
            </div>

            <table className="table" role="table">
              <thead>
                <tr>
                  <th style={{ width: "60px" }}>#</th>
                  <th>Producto</th>
                  <th>Mes</th>
                  <th className="text-right" style={{ width: "150px" }}>
                    Cantidad Vendida
                  </th>
                </tr>
              </thead>
              <tbody>
                {reporte.length === 0 ? (
                  <tr>
                    <td colSpan="4" className="sin-datos">
                      No hay datos disponibles
                    </td>
                  </tr>
                ) : (
                  reporte.map((r, i) => (
                    <tr key={`${r.productoID}-${r.mes}`}>
                      <td>
                        <span className="index-badge">{i + 1}</span>
                      </td>
                      <td>{r.nombre}</td>
                      <td>{r.mes}</td>
                      <td className="text-right" data-label="Cantidad Vendida">
                        {r.cantidadVendida}
                      </td>
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </div>
  );
}

export default ReporteMensual;
