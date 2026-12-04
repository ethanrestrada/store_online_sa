import { useEffect, useState } from "react";
import "./FormDeTraslado.css";
import useForm from "../../hooks/useForm";
import { Link } from "react-router-dom";
import FormControl from "../form/FormControl";
import SearchForm from "../collection/SearchForm";
import { useGetBuscarProductosTrasladoQuery } from "../../api/productosApi";
import { estadoLabels, getTransferActions, validateTransfer } from "../../utils/trasladoWorkflow";

function FormDeTraslado({ initialForm, transfer, session, sucursales, onSubmit, readOnly, isSaving }) {
  const isExisting = Boolean(transfer);
  const actions = getTransferActions(transfer, session);
  const [search, setSearch] = useState("");
  const [product, setProduct] = useState(null);
  const [quantity, setQuantity] = useState(1);
  const { form, errors, handleSubmit, setForm, handleSelectChange } = useForm(
    initialForm,
    isExisting ? value => actions.includes(value.estado) ? {} : { estado: "Seleccione una acción permitida." } : validateTransfer,
    onSubmit,
  );
  useEffect(() => { setForm(initialForm); }, [initialForm, setForm]);
  const productsQuery = useGetBuscarProductosTrasladoQuery(
    { busqueda: search, sucursalId: form.sucursalOrigenID },
    { skip: isExisting || !search || !form.sucursalOrigenID },
  );
  const branchName = id => sucursales.find(s => s.sucursalID === Number(id))?.nombre || `Sucursal ${id}`;
  const changeOrigin = value => {
    setForm(prev => ({ ...prev, sucursalOrigenID: Number(value), detalles: [],
      sucursalDestinoID: Number(value) === Number(prev.sucursalDestinoID) ? 0 : prev.sucursalDestinoID }));
    setProduct(null);
    setSearch("");
  };
  const addProduct = () => {
    if (!product || !Number.isSafeInteger(quantity) || quantity <= 0 || quantity > product.stock ||
      form.detalles.some(d => d.elementoID === product.elementoID)) return;
    setForm(prev => ({ ...prev, detalles: [...prev.detalles,
      { elementoID: product.elementoID, nombre: product.nombre, valor: quantity, stock: product.stock }] }));
    setProduct(null);
    setQuantity(1);
  };
  const displayDate = value => value ? new Date(value).toLocaleString("es-GT") : "Pendiente";

  return <div className="venta-form">
    <div className="object-form-header">
      <Link to="/traslados">Regresar a la lista</Link>
      <h1>{readOnly ? "Detalle del traslado" : isExisting ? "Actualizar traslado" : "Nuevo traslado"}</h1>
    </div>
    <form onSubmit={handleSubmit}>
      <fieldset disabled={isSaving} className="transfer-fields">
        <legend>Información del traslado</legend>
        <FormControl label="Número de serie" value={transfer?.serie || "Se asignará al guardar"} readOnly />
        <div className="form-row">
          {!isExisting && session?.isAdministrator ? <label>
            Sucursal de origen
            <select value={form.sucursalOrigenID} onChange={e => changeOrigin(e.target.value)}>
              {sucursales.map(s => <option key={s.sucursalID} value={s.sucursalID}>{s.nombre}</option>)}
            </select>
          </label> : <FormControl label="Sucursal de origen" value={branchName(form.sucursalOrigenID)} readOnly />}
          {!isExisting ? <label>
            Sucursal de destino
            <select value={form.sucursalDestinoID} onChange={e => handleSelectChange("sucursalDestinoID", Number(e.target.value))}>
              <option value={0}>Seleccione una sucursal</option>
              {sucursales.filter(s => s.sucursalID !== Number(form.sucursalOrigenID)).map(s =>
                <option key={s.sucursalID} value={s.sucursalID}>{s.nombre}</option>)}
            </select>
          </label> : <FormControl label="Sucursal de destino" value={branchName(form.sucursalDestinoID)} readOnly />}
        </div>
        {errors.sucursalOrigenID && <p role="alert">{errors.sucursalOrigenID}</p>}
        {errors.sucursalDestinoID && <p role="alert">{errors.sucursalDestinoID}</p>}
        <p>Estado actual: <strong>{estadoLabels[transfer?.estado || "SOLICITADO"]}</strong></p>
        {isExisting && <dl>
          <dt>Solicitud</dt><dd>{displayDate(transfer.fechaSolicitud)}</dd>
          <dt>Envío</dt><dd>{displayDate(transfer.fechaEnvio)}</dd>
          <dt>Recepción</dt><dd>{displayDate(transfer.fechaRecepcion)}</dd>
        </dl>}
        {!isExisting && <>
          <p>Seleccione productos disponibles en la sucursal de origen. Crear el traslado no mueve existencias.</p>
          <SearchForm key={form.sucursalOrigenID} title="Productos del origen" options={(productsQuery.currentData ?? []).map(p => ({
            elementoID: p.productoID, nombre: p.nombre, stock: p.stock,
          }))} usedOptions={form.detalles} handleBusqueda={setSearch} handleAdd={setProduct} />
          {productsQuery.isFetching && <p role="status">Buscando productos…</p>}
          {productsQuery.isError && <p role="alert">No se pudo consultar el inventario del origen. <button type="button" onClick={productsQuery.refetch}>Reintentar</button></p>}
          <div className="form-row">
            <FormControl label="Producto seleccionado" value={product?.nombre || ""} readOnly />
            <FormControl label="Cantidad" name="cantidad" type="number" value={quantity} min={1} max={product?.stock}
              onChange={e => setQuantity(Number(e.target.value))} />
          </div>
          <button type="button" onClick={addProduct} disabled={!product || productsQuery.isFetching || productsQuery.isError || !Number.isSafeInteger(quantity) || quantity <= 0 || quantity > product.stock}>Agregar producto</button>
        </>}
        <div className="form-table table-wrapper">
          <table>
            <thead><tr><th>#</th><th>Producto</th><th>Cantidad</th>{!isExisting && <th>Acciones</th>}</tr></thead>
            <tbody>{form.detalles.map((d, index) => <tr key={d.elementoID}>
              <td>{index + 1}</td><td>{d.nombre}</td>
              <td>{isExisting ? d.valor : <input aria-label={`Cantidad de ${d.nombre}`} type="number" min={1} max={d.stock} value={d.valor}
                onChange={e => setForm(prev => ({ ...prev, detalles: prev.detalles.map(item => item.elementoID === d.elementoID ? { ...item, valor: Number(e.target.value) } : item) }))} />}</td>
              {!isExisting && <td><button type="button" onClick={() => setForm(prev => ({ ...prev, detalles: prev.detalles.filter(item => item.elementoID !== d.elementoID) }))}>Quitar</button></td>}
            </tr>)}</tbody>
          </table>
          {!form.detalles.length && <p>No hay productos agregados.</p>}
        </div>
        {errors.detalles && <p role="alert">{errors.detalles}</p>}
        {isExisting && <p>Los productos y cantidades de un traslado guardado son de solo lectura.</p>}
        {!readOnly && isExisting && actions.length > 0 && <label>
          Acción
          <select value={form.estado === transfer.estado ? "" : form.estado} onChange={e => handleSelectChange("estado", e.target.value)}>
            <option value="">Seleccione una acción</option>
            {actions.map(state => <option key={state} value={state}>{estadoLabels[state]}</option>)}
          </select>
        </label>}
        {!readOnly && isExisting && actions.length === 0 && <p>No hay cambios de estado disponibles para su sucursal en este estado.</p>}
        {errors.estado && <p role="alert">{errors.estado}</p>}
        {!readOnly && (!isExisting || actions.length > 0) && <div className="form-save">
          <button type="submit" disabled={isSaving}>{isSaving ? "Guardando…" : isExisting ? "Guardar estado" : "Crear traslado"}</button>
        </div>}
      </fieldset>
    </form>
  </div>;
}
export default FormDeTraslado;
