import { useState } from "react";
import { useGetBajoStockQuery } from "../../api/productosApi";
import { useGetSucursalBusquedaQuery } from "../../api/sucursalesApi";
import "./Reports.css";
import SelectMenu from "../form/SelectMenu";

function ProductosBajoStock() {
  const [sucursal, setSucursal] = useState(null);

  const {
    data: productos = [],
    isLoading,
    isError,
  } = useGetBajoStockQuery(sucursal);

  const { data: sucursales = [], isLoading: isLoadingSucursal } =
    useGetSucursalBusquedaQuery("");

  if (isLoading || isLoadingSucursal)
    return <div className="loading">Cargando productos con bajo stock...</div>;
  if (isError)
    return (
      <div className="error">Error al cargar productos con bajo stock.</div>
    );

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
            <h3 className="reporte-title">
              Productos con existencia menor a 10
            </h3>
            <p className="reporte-subtitle">Top 20 por stock más bajo</p>
          </div>
        </div>

        <table className="table" role="table">
          <thead>
            <tr>
              <th style={{ width: "60px" }}>#</th>
              <th>Producto</th>
              <th>Marca</th>
              <th>Categoría</th>
              <th className="text-right" style={{ width: "90px" }}>
                Stock
              </th>
              {/* <th className="text-right" style={{ width: "90px" }}>
                Sucursal
              </th> */}
            </tr>
          </thead>
          <tbody>
            {productos.map((p, i) => (
              <tr key={`${p.productoID}-${p.sucursalID}`}>
                <td>
                  <span className="index-badge">{i + 1}</span>
                </td>
                <td>{p.nombre}</td>
                <td>{p.marca}</td>
                <td>{p.categoria}</td>
                <td className="text-right" data-label="Stock">
                  {p.stock}
                </td>
                {/* <td className="text-right" data-label="Sucursal">
                  {sucursales.find((s) => s.sucursalID === sucursal).nombre}
                </td> */}
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
}

export default ProductosBajoStock;
