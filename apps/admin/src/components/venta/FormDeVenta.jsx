import { faArrowLeft, faFloppyDisk } from "@fortawesome/free-solid-svg-icons";
import { useEffect, useState } from "react";
import useForm from "../../hooks/useForm";
import { formatearPrecio } from "../../utils/productUtil";
import FormControl from "../../components/form/FormControl";
import SearchForm from "../../components/collection/SearchForm";
import FormTable from "../../components/collection/FormTable";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import SelectMenu from "../../components/form/SelectMenu";
import { Link } from "react-router-dom";
import "./FormDeVenta.css";

function FormDeVenta({
  initialForm,
  validateForm,
  onSubmit,
  isEditPage,
  user,
  selectField,
  productosBuscar,
  clientesBuscar,
  serie,
  cliente,
  setCliente,
  setBusqueda,
  setBusquedaProducto,
  formTableHeader,
  setDeletedProducts,
}) {
  const basePath = "/" + location.pathname.split("/")[1];

  const [producto, setProducto] = useState({});
  const [cantidad, setCantidad] = useState(1);
  const [subtotal, setSubtotal] = useState(0);

  const {
    form,
    errors,
    handleChange,
    handleSelectChange,
    handleSubmit,
    setForm,
  } = useForm(initialForm, validateForm, onSubmit);

  useEffect(() => {
    setForm(initialForm);
  }, [initialForm, setForm]);

  useEffect(() => {
    if (producto && Object.keys(producto).length > 0) {
      const precioFinal =
        producto.promocion?.precioFinal || producto.precioOriginal || 0;
      setSubtotal(precioFinal * cantidad);
    }
  }, [producto, cantidad]);

  const handleTableAdd = () => {
    if (!producto || !producto.elementoID) return;

    const detalle = {
      elementoID: producto.elementoID,
      nombre: producto.nombre,
      stock: producto.stock,
      precioOriginal: producto.precioOriginal,
      precioDescuento: producto.promocion?.precioFinal || "N/A",
      precioFinal: producto.promocion?.precioFinal || producto.precioOriginal,
      promo: producto.promocion
        ? producto.promocion.tipoDescuento === "PORCENTAJE"
          ? `${producto.promocion.valorDescuento}%`
          : formatearPrecio(producto.promocion.valorDescuento)
        : "N/A",
      promocionID: producto.promocion?.promocionID || null,
      valor: cantidad,
      subtotal1: cantidad * producto.precioOriginal,
      subtotal,
    };

    setForm((prev) => ({
      ...prev,
      detalles: [...prev.detalles, detalle],
    }));

    setProducto({});
    setCantidad(1);
    setSubtotal(0);
  };

  const handleDelete = (id) => {
    let item = form.detalles.find((i) => i.elementoID === id);
    if (item && item.id) {
      setDeletedProducts((prev) => [...prev, item.id]);
    }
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
        <h1>Venta</h1>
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
                  label="Usuario encargado"
                  value={form.usuario ? form.usuario : user.nombre}
                  iconName="user"
                  readOnly
                />
              </div>
              <div className="form-row">
                <FormControl
                  label="Sucursal de la venta"
                  value={user.sucursal.nombre}
                  iconName="location"
                  readOnly
                />
                <FormControl
                  label="Fecha"
                  type="date"
                  iconName="date"
                  name="fecha"
                  value={form.fecha}
                  onChange={handleChange}
                  readOnly={isEditPage}
                />
              </div>
              <div className="form-row alone">
                <div className="form-row-select">
                  <span className="select-label">Estado de la venta</span>
                  <SelectMenu
                    options={selectField.options}
                    initialValue={selectField.initialValue}
                    onChange={(value) => handleSelectChange("estado", value)}
                  />
                </div>
              </div>
            </div>
            <div className="venta-buscar-item">
              {!isEditPage && (
                <SearchForm
                  options={clientesBuscar.map((c) => ({
                    elementoID: c.clienteID,
                    nombre: c.nombre,
                  }))}
                  usedOptions={[{ elementoID: form.clienteID }]}
                  handleBusqueda={(s) => setBusqueda(s)}
                  handleAdd={(item) => {
                    handleChange({
                      target: {
                        name: "clienteID",
                        value: Number(item.elementoID),
                      },
                    });
                    setCliente(item.nombre);
                  }}
                  title="Cliente"
                />
              )}
              <FormControl
                label="Cliente de la venta"
                value={cliente}
                errorMessage={errors.clienteID}
                iconName="username"
                readOnly
              />
            </div>
            <div className="venta-buscar-item">
              {(!isEditPage ||
                (isEditPage &&
                  form.estado !== "CANCELADO" &&
                  form.estado !== "PAGADO")) && (
                <>
                  <SearchForm
                    options={productosBuscar.map((p) => ({
                      elementoID: p.productoID,
                      nombre: p.nombre,
                      precioOriginal: p.precioOriginal,
                      promocion: p.promocion,
                      stock: p.stock,
                    }))}
                    usedOptions={form.detalles}
                    title="Productos"
                    handleBusqueda={(s) => setBusquedaProducto(s)}
                    handleAdd={(item) => setProducto(item)}
                  />

                  <div className="venta-controls">
                    <div className="form-row">
                      <FormControl
                        label="Producto"
                        iconName="product"
                        value={producto.nombre || ""}
                        readOnly
                      />
                      <FormControl
                        label="Precio original"
                        value={formatearPrecio(producto.precioOriginal || "0")}
                        readOnly
                      />
                    </div>
                    <div className="form-row">
                      <FormControl
                        label="Precio final"
                        value={formatearPrecio(
                          producto.promocion?.precioFinal ||
                            producto.precioOriginal ||
                            "0"
                        )}
                        readOnly
                      />
                      <FormControl
                        label="Descuento"
                        value={
                          producto.promocion
                            ? producto.promocion.tipoDescuento === "PORCENTAJE"
                              ? `${producto.promocion.valorDescuento}%`
                              : formatearPrecio(
                                  producto.promocion.valorDescuento
                                )
                            : "-"
                        }
                        readOnly
                      />
                    </div>
                    <div className="form-row">
                      <FormControl
                        type="number"
                        label="Cantidad"
                        min={1}
                        value={cantidad}
                        onChange={(e) => {
                          const valor = Number(e.target.value);
                          if (valor <= producto.stock) setCantidad(valor);
                        }}
                      />
                      <FormControl
                        label="Subtotal"
                        value={formatearPrecio(subtotal)}
                        readOnly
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
                </>
              )}
            </div>
            <FormTable
              headers={formTableHeader}
              data={form.detalles.map((p) => ({
                elementoID: p.elementoID,
                nombre: p.nombre,
                valor: p.valor,
                stock: p.stock,
                precioOriginal: p.precioOriginal,
                precioDescuento: p.precioDescuento ?? null,
                precioFinal: p.precioFinal ?? null,
                promo: p.promo,
                subtotal1: p.valor * p.precioOriginal,
                subtotal2: p.precioFinal
                  ? p.valor * p.precioFinal
                  : p.valor * p.precioOriginal,
              }))}
              setForm={setForm}
              handleDelete={handleDelete}
              isEditable={Boolean(form.estado !== "PAGADO")}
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

export default FormDeVenta;
