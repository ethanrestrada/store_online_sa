import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import useForm from "../../hooks/useForm";
import { formatearPrecio } from "../../utils/productUtil";
import { getSaleStates, saleStateLabels, validateSaleForm } from "../../utils/ventaWorkflow";
import FormControl from "../form/FormControl";
import SearchForm from "../collection/SearchForm";
import { useGetBuscarClientesQuery } from "../../api/clientesApi";
import { useGetBuscarProductosVentaQuery } from "../../api/productosApi";
import "./FormDeVenta.css";

function FormDeVenta({ initialForm, sale, onSubmit, readOnly, isSaving, branchName, employeeName }) {
  const [clientSearch, setClientSearch] = useState("");
  const [productSearch, setProductSearch] = useState("");
  const [product, setProduct] = useState(null);
  const [quantity, setQuantity] = useState(1);
  const { form, setForm, errors, handleSubmit, handleChange } = useForm(initialForm, f => validateSaleForm(f, sale), onSubmit);
  useEffect(() => { setForm(initialForm); }, [initialForm, setForm]);
  const canEditLines = !readOnly && (!sale || sale.estado === "PENDIENTE") && form.estado !== "CANCELADO";
  const clientsQuery = useGetBuscarClientesQuery(clientSearch, { skip: !!sale || !clientSearch || readOnly });
  const productsQuery = useGetBuscarProductosVentaQuery({ busqueda: productSearch, sucursalId: form.sucursalID },
    { skip: !canEditLines || !productSearch || !form.sucursalID });
  const addProduct = () => {
    if (!product || !Number.isSafeInteger(quantity) || quantity <= 0 || quantity > product.stock ||
      form.detalles.some(d => d.elementoID === product.elementoID)) return;
    setForm(prev => ({ ...prev, detalles: [...prev.detalles, {
      elementoID: product.elementoID, nombre: product.nombre, valor: quantity,
      precioOriginal: product.precioOriginal, precioFinal: product.promocion?.precioFinal ?? product.precioOriginal,
    }] }));
    setProduct(null); setQuantity(1);
  };
  const selectState = state => setForm(prev => state === "CANCELADO" ? { ...initialForm, estado: state } : { ...prev, estado: state });
  const total = form.detalles.reduce((sum, d) => sum + Number(d.valor) * d.precioFinal, 0);
  const canSave = !readOnly && (!sale || sale.estado === "PENDIENTE" || (sale.estado === "PAGADO" && form.estado === "CANCELADO"));

  return <div className="venta-form">
    <div className="object-form-header"><Link to="/ventas">Regresar a la lista</Link>
      <h1>{readOnly ? "Detalle de la venta" : sale ? "Editar venta" : "Nueva venta"}</h1>
    </div>
    <form onSubmit={event => { if (!canSave) event.preventDefault(); else handleSubmit(event); }}>
      <fieldset disabled={isSaving} className="sale-fields">
        <legend>Información de la venta</legend>
        <div className="form-row">
          <FormControl label="Número de serie" value={sale?.serie || "Se asignará al guardar"} readOnly />
          <FormControl label="Usuario encargado" value={employeeName} readOnly />
        </div>
        <div className="form-row">
          <FormControl label="Sucursal de la venta" value={branchName} readOnly />
          <FormControl label="Fecha" name="fecha" type="date" value={form.fecha} onChange={handleChange} readOnly={Boolean(sale) || readOnly} errorMessage={errors.fecha} />
        </div>
        {!sale && !readOnly && <>
          <SearchForm title="Cliente" options={(clientsQuery.currentData ?? []).map(c => ({ elementoID: c.clienteID, nombre: c.nombre }))}
            usedOptions={[]} handleBusqueda={setClientSearch} handleAdd={c => setForm(prev => ({ ...prev, clienteID: c.elementoID, clienteNombre: c.nombre }))} />
          {clientsQuery.isFetching && <p role="status">Buscando clientes…</p>}
          {clientsQuery.isError && <p role="alert">No se pudo buscar clientes. <button type="button" onClick={clientsQuery.refetch}>Reintentar</button></p>}
        </>}
        <FormControl label="Cliente de la venta" value={form.clienteNombre} readOnly errorMessage={errors.clienteID} />
        {errors.sucursalID && <p role="alert">{errors.sucursalID}</p>}
        {!readOnly && sale?.estado !== "CANCELADO" ? <label>Estado de la venta
          <select value={form.estado} onChange={e => selectState(e.target.value)}>
            {getSaleStates(sale).map(state => <option key={state} value={state}>{saleStateLabels[state]}</option>)}
          </select>
        </label> : <p>Estado: <strong>{saleStateLabels[form.estado]}</strong></p>}
        {errors.estado && <p role="alert">{errors.estado}</p>}
        {form.estado === "CANCELADO" && <p>La cancelación conserva los detalles registrados. Si la venta estaba pagada, devuelve las existencias una sola vez.</p>}
        {sale?.estado === "PAGADO" && <p>Los productos y cantidades de una venta pagada son de solo lectura.</p>}
        {canEditLines && <>
          <SearchForm title="Productos de la sucursal de la venta" options={(productsQuery.currentData ?? []).map(p => ({
            elementoID: p.productoID, nombre: p.nombre, stock: p.stock, precioOriginal: p.precioOriginal, promocion: p.promocion,
          }))} usedOptions={form.detalles} handleBusqueda={setProductSearch} handleAdd={setProduct} />
          {productsQuery.isFetching && <p role="status">Buscando productos…</p>}
          {productsQuery.isError && <p role="alert">No se pudo buscar productos. <button type="button" onClick={productsQuery.refetch}>Reintentar</button></p>}
          <div className="form-row">
            <FormControl label="Producto seleccionado" value={product?.nombre || ""} readOnly />
            <FormControl label="Cantidad a agregar" name="cantidadNueva" type="number" min={1} step={1} max={product?.stock}
              value={quantity} onChange={e => setQuantity(Number(e.target.value))} />
            <FormControl label="Precio final previsto" value={formatearPrecio(product?.promocion?.precioFinal ?? product?.precioOriginal ?? 0)} readOnly />
          </div>
          <button type="button" onClick={addProduct} disabled={!product || productsQuery.isError || productsQuery.isFetching || !Number.isSafeInteger(quantity) || quantity <= 0 || quantity > product.stock}>Agregar producto</button>
        </>}
        <div className="form-table table-wrapper"><table>
          <thead><tr><th>Producto</th><th>Cantidad</th><th>Precio original</th><th>Precio final</th><th>Subtotal</th>{canEditLines && <th>Acciones</th>}</tr></thead>
          <tbody>{form.detalles.map(d => <tr key={d.elementoID}>
            <td>{d.nombre}</td><td>{canEditLines ? <input type="number" aria-label={`Cantidad de ${d.nombre}`} min={1} step={1} value={d.valor}
              onChange={e => setForm(prev => ({ ...prev, detalles: prev.detalles.map(item => item.elementoID === d.elementoID ? { ...item, valor: Number(e.target.value) } : item) }))} /> : d.valor}</td>
            <td>{formatearPrecio(d.precioOriginal)}</td><td>{formatearPrecio(d.precioFinal)}</td><td>{formatearPrecio(d.valor * d.precioFinal)}</td>
            {canEditLines && <td><button type="button" onClick={() => setForm(prev => ({ ...prev, detalles: prev.detalles.filter(item => item.elementoID !== d.elementoID) }))}>Quitar</button></td>}
          </tr>)}</tbody>
        </table></div>
        {!form.detalles.length && <p>No hay productos en la venta.</p>}
        {errors.detalles && <p role="alert">{errors.detalles}</p>}
        <p><strong>{sale && !canEditLines ? "Total registrado" : "Total previsto"}: {formatearPrecio(sale && !canEditLines ? sale.total : total)}</strong></p>
        {canSave && <div className="form-save"><button type="submit" disabled={isSaving}>{isSaving ? "Guardando…" : form.estado === "CANCELADO" ? "Cancelar venta" : form.estado === "PAGADO" ? "Guardar y marcar pagada" : "Guardar venta"}</button></div>}
      </fieldset>
    </form>
  </div>;
}
export default FormDeVenta;
