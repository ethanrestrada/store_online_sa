import { useState } from "react";
import { useGetBuscarProductosCotizacionQuery } from "../api/productosApi";
import { useGetSucursalBusquedaQuery } from "../api/sucursalesApi";
import Loader from "../components/Loader";
import SearchForm from "../components/form/SearchForm";
import SelectMenu from "../components/form/SelectMenu";
import "./Cotizacion.css";
import FormTable from "../components/form/FormTable";
import { formatearPrecio } from "../utils/productoUtil";

function Cotizacion() {
  const [busquedaProducto, setBusquedaProducto] = useState(null);
  const [selectedSucursal, setSelectedSucursal] = useState(null);
  const [consultados, setConsultados] = useState([]);

  const { data: sucursales = [], isLoading: isLoadingSucursal } =
    useGetSucursalBusquedaQuery("");

  const { data: productos = [] } = useGetBuscarProductosCotizacionQuery(
    { busqueda: busquedaProducto, sucursalId: selectedSucursal },
    {
      skip: !busquedaProducto || !selectedSucursal,
    }
  );

  const handleTableAdd = (item) => {
    let producto = {
      elementoID: item.elementoID,
      nombre: item.nombre,
      precioOriginal: item.precioOriginal,
      precioDescuento: item.promocion?.precioFinal || "N/A",
      precioFinal: item.promocion?.precioFinal || item.precioOriginal,
      promo: item.promocion
        ? item.promocion.tipoDescuento === "PORCENTAJE"
          ? `${item.promocion.valorDescuento}%`
          : formatearPrecio(item.promocion.valorDescuento)
        : "N/A",
      stock: item.stock > 0 ? "Disponible" : "No disponible",
    };

    setConsultados((prev) => [...prev, producto]);
  };

  if (isLoadingSucursal) return <Loader />;

  return (
    <div className="cotizacion-container">
      <div className="cotizacion-content">
        <div className="cotizacion-sucursal">
          <div className="cotizacion-sucursal-content">
            <h1>Cotización</h1>
            <span>
              Seleccione una sucursal para empezar la cotización (cambiarla
              reiniciara todo)
            </span>
            <SelectMenu
              options={sucursales.map((s) => ({
                label: s.nombre,
                order: s.sucursalID,
              }))}
              onChange={(value) => {
                setSelectedSucursal(value);
                setConsultados([]);
              }}
            />
          </div>
        </div>
        <div className="cotizacion-productos">
          {selectedSucursal && (
            <>
              <SearchForm
                options={productos.map((p) => ({
                  elementoID: p.productoID,
                  nombre: p.nombre,
                  precioOriginal: p.precioOriginal,
                  promocion: p.promocion,
                  stock: p.stock,
                }))}
                usedOptions={consultados}
                handleBusqueda={(s) => setBusquedaProducto(s)}
                handleAdd={handleTableAdd}
              />
              <FormTable
                headers={[
                  "#",
                  "Producto",
                  "Precio Unitario",
                  "Precio Descuento",
                  "Promo",
                  "Disponible",
                ]}
                data={consultados}
                setForm={setConsultados}
              />
            </>
          )}
        </div>
      </div>
    </div>
  );
}

export default Cotizacion;
