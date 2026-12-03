import { useEffect, useState } from "react";
import "./FormDeTraslado.css";
import useForm from "../../hooks/useForm";
import { faArrowLeft, faFloppyDisk } from "@fortawesome/free-solid-svg-icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { Link } from "react-router-dom";
import FormControl from "../form/FormControl";
import SelectMenu from "../form/SelectMenu";
import SearchForm from "../collection/SearchForm";
import { useGetBuscarProductosTrasladoQuery } from "../../api/productosApi";
import FormTable from "../collection/FormTable";

function FormDeTraslado({
  initialForm,
  validateForm,
  onSubmit,
  isEditPage,
  user,
  serie,
  selectFieldEstado,
  sucursales,
  esSolicitante,
  formTableHeader,
}) {
  const basePath = "/" + location.pathname.split("/")[1];

  const [busquedaProducto, setBusquedaProducto] = useState(null);
  const [producto, setProducto] = useState({});
  const [cantidad, setCantidad] = useState(1);

  const {
    form,
    errors,
    handleSelectChange,
    handleChange,
    handleSubmit,
    setForm,
  } = useForm(initialForm, validateForm, onSubmit);

  useEffect(() => {
    setForm(initialForm);
  }, [initialForm, setForm]);

  const { data: productosBuscar = [] } = useGetBuscarProductosTrasladoQuery(
    { busqueda: busquedaProducto, sucursalId: form.sucursalDestinoID },
    {
      skip: !busquedaProducto,
    }
  );

  const handleTableAdd = () => {
    if (!producto || !producto.elementoID) return;

    if (cantidad > producto.stock) {
      return;
    }

    const detalle = {
      elementoID: producto.elementoID,
      nombre: producto.nombre,
      valor: cantidad,
      stock: producto.stock,
    };

    setForm((prev) => ({
      ...prev,
      detalles: [...prev.detalles, detalle],
    }));

    setProducto({});
    setCantidad(1);
  };

  const handleSave = (id) => {
    setForm((prev) => ({
      ...prev,
      detalles: prev.detalles.map((i) => {
        if (i.elementoID === id) {
          const cantidadValida = i.valor > i.stock ? i.stock : i.valor;
          return { ...i, valor: cantidadValida };
        }
        return i;
      }),
    }));
  };

  return (
    <div className="venta-form">
      <div className="object-form-header">
        <Link to={basePath}>
          <FontAwesomeIcon icon={faArrowLeft} /> Regresar a la lista
        </Link>
        <h1>Traslado</h1>
      </div>
      <div className="object-form-main">
        <div className="venta-main-form">
          <form onSubmit={handleSubmit}>
            <div className="form-title">
              <h2>Información principal</h2>
            </div>
            <div className="venta-controls">
              <div className="form-row">
                <FormControl
                  label="Número de serie"
                  value={serie}
                  iconName="serie"
                  readOnly
                />
                <FormControl
                  label="Sucursal solicitante"
                  value={user.sucursal.nombre}
                  iconName="sucursal"
                  readOnly
                />
              </div>
              <div className="form-row">
                <FormControl
                  label="Fecha de solicitud"
                  type="date"
                  value={form.fechaSolicitud}
                  iconName="date"
                  readOnly
                />
                {esSolicitante && isEditPage && (
                  <FormControl
                    label="Fecha de recepción"
                    value={
                      form.fechaRecepcion
                        ? form.fechaRecepcion
                        : new Date().toISOString().split("T")[0]
                    }
                    type="date"
                    iconName="date"
                    name="fechaRecepcion"
                    onChange={handleChange}
                  />
                )}
              </div>
              <div className="form-row alone">
                <div className="form-row-select">
                  <span className="select-label">Sucursal a solicitar</span>
                  {!isEditPage ? (
                    <>
                      <SelectMenu
                        options={sucursales}
                        // initialValue={sucursales.find(
                        //   (opt) => opt.order === form.sucursalDestinoID
                        // )}
                        onChange={(value) =>
                          handleSelectChange("sucursalDestinoID", value)
                        }
                      />
                      <span style={{ color: "red" }}>
                        {errors.sucursalDestinoID}
                      </span>
                    </>
                  ) : (
                    <FormControl
                      value={
                        sucursales.find(
                          (s) => s.order === form.sucursalDestinoID
                        )?.label ?? "Sucursal no encontrada"
                      }
                      iconName="sucursal"
                      readOnly
                    />
                  )}
                </div>
              </div>
              <div className="form-row alone">
                <div className="form-row-select">
                  <span className="select-label">Estado del traslado</span>
                  <SelectMenu
                    options={selectFieldEstado.options}
                    initialValue={selectFieldEstado.initialValue}
                    onChange={(value) => handleSelectChange("estado", value)}
                  />
                </div>
              </div>
            </div>
            {!isEditPage && form.sucursalDestinoID != 0 && (
              <div className="venta-buscar-item">
                <SearchForm
                  options={productosBuscar.map((c) => ({
                    elementoID: c.productoID,
                    nombre: c.nombre,
                    stock: c.stock,
                  }))}
                  usedOptions={form.detalles}
                  handleBusqueda={(s) => setBusquedaProducto(s)}
                  handleAdd={(item) => setProducto(item)}
                  title="Productos"
                />
                <div className="venta-controls">
                  <div className="form-row">
                    <FormControl
                      label="Producto"
                      value={producto.nombre || ""}
                      iconName="product"
                      readOnly
                    />
                    <FormControl
                      label="Cantidad"
                      type="number"
                      value={cantidad}
                      onChange={(e) => {
                        const valor = Number(e.target.value);
                        if (valor <= producto.stock) setCantidad(valor);
                      }}
                      max={producto.stock}
                      min={1}
                      iconName="category"
                    />
                  </div>
                  <div className="form-row alone">
                    <button
                      type="button"
                      onClick={handleTableAdd}
                      className="btn-agregar-producto"
                    >
                      Agregar
                    </button>
                  </div>
                </div>
              </div>
            )}
            <FormTable
              headers={formTableHeader}
              data={form.detalles}
              setForm={setForm}
              handleSave={handleSave}
            />
            <div
              className="form-save"
              style={{
                // order: isEditPage ? 1 : 2,
                marginBottom: isEditPage && "2rem",
              }}
            >
              <span>Cambios</span>
              <br />
              <button type="submit">
                <FontAwesomeIcon icon={faFloppyDisk} className="save-icon" />
                Guardar información
              </button>
            </div>
          </form>
        </div>
      </div>
    </div>
  );
}

export default FormDeTraslado;
