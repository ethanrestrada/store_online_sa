import { useState } from "react";
import { useGetTopVendidosQuery } from "../../api/productosApi";
import "./Reports.css";
import { useGetSucursalBusquedaQuery } from "../../api/sucursalesApi";
import SelectMenu from "../form/SelectMenu";

function TopVendidos() {
  const [sucursal, setSucursal] = useState(null);

  const {
    data: productos = [],
    isLoading,
    isError,
  } = useGetTopVendidosQuery(sucursal);

  const { data: sucursales = [] } =
    useGetSucursalBusquedaQuery("");

  if (isLoading) return <div className="loading">Cargando top vendidos...</div>;
  if (isError)
    return <div className="error">Error al cargar top vendidos.</div>;

  return (
    <div className="reportes-container">
      <span>Sucursal</span>
      <SelectMenu
        options={sucursales.map((s) => ({
          label: s.nombre,
          order: s.sucursalID,
        }))}
        onChange={(item) => setSucursal(item)}
      />
      <div className="reporte">
        <div className="reporte-head">
          <div>
            <h3 className="reporte-title">Top 100 productos más vendidos</h3>
            <p className="reporte-subtitle">
              Ordenado por cantidad vendida (desc)
            </p>
          </div>
        </div>

        <table className="table" role="table">
          <thead>
            <tr>
              <th style={{ width: "60px" }}>#</th>
              <th>Producto</th>
              <th>Marca</th>
              <th>Categoría</th>
              <th className="text-right" style={{ width: "120px" }}>
                Vendidos
              </th>
            </tr>
          </thead>
          <tbody>
            {productos.map((p, i) => (
              <tr key={p.productoID}>
                <td>
                  <span className="index-badge">{i + 1}</span>
                </td>
                <td>{p.nombre}</td>
                <td>{p.marca}</td>
                <td>{p.categoria}</td>
                <td className="text-right">{p.cantidadVendida}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
}

export default TopVendidos;
