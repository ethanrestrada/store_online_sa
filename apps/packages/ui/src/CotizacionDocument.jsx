import { useEffect, useMemo, useState } from "react";
import { quoteActionLabels, quoteActions, quoteForm, quotePayload, quoteSignature, quoteStateLabels } from "./quoteWorkflow.js";
import "./CotizacionDocument.css";

export default function CotizacionDocument({ quote, initialBranch = 0, branches = [], products = [], employee = false,
  onSearch, onBranch, onSave, onState, busy, searchLoading, searchError, onRetrySearch, formatPrice }) {
  const initial = useMemo(() => quoteForm(quote, initialBranch), [quote, initialBranch]);
  const [form, setForm] = useState(initial);
  const [search, setSearch] = useState("");
  const [error, setError] = useState("");
  useEffect(() => { setForm(initial); setError(""); }, [initial]);
  const editable = !quote || quote.estado === "BORRADOR";
  const dirty = !quote || quoteSignature(form) !== quoteSignature(initial);
  const add = product => {
    if (form.detalles.some(d => d.productoID === product.productoID)) return;
    setForm(prev => ({ ...prev, detalles: [...prev.detalles, { productoID: product.productoID,
      nombreProducto: product.nombre, cantidad: 1, precioUnitario: product.promocion?.precioFinal ?? product.precioOriginal,
      existenciaDisponible: product.stock > 0 }] }));
  };
  const save = event => {
    event.preventDefault(); setError("");
    try { const payload = quotePayload(form, Boolean(quote)); onSave(payload); }
    catch (err) { setError(err.message); }
  };
  return <form className="cotizacion-doc" onSubmit={save}>
    <fieldset className="cotizacion-doc-fieldset" disabled={busy}>
      <div className="cotizacion-doc-header">
        <legend className="cotizacion-doc-legend">{quote ? `Cotización #${quote.cotizacionID}` : "Nueva cotización"}</legend>
        <p className="cotizacion-doc-status">Estado: <strong>{quoteStateLabels[quote?.estado || "BORRADOR"]}</strong></p>
      </div>
      <div className="cotizacion-doc-meta">
        {quote ? <p>Sucursal: <strong>{branches.find(b => b.sucursalID === quote.sucursalID)?.nombre || `#${quote.sucursalID}`}</strong></p> : <label className="cotizacion-doc-field">Sucursal
          <select value={form.sucursalID} onChange={e => {
            const sucursalID = Number(e.target.value); setForm({ sucursalID, detalles: [] }); setSearch(""); onSearch(""); onBranch(sucursalID);
          }}><option value={0}>Seleccione una sucursal</option>{branches.map(b => <option key={b.sucursalID} value={b.sucursalID}>{b.nombre}</option>)}</select>
        </label>}
      </div>
      {editable && <>
        <div className="cotizacion-doc-search-row">
          <label className="cotizacion-doc-field">Buscar productos <input value={search} onChange={e => setSearch(e.target.value)} placeholder="Nombre o código del producto..." /></label>
          <button className="cotizacion-btn" type="button" disabled={!form.sucursalID || !search.trim()} onClick={() => onSearch(search)}>Buscar</button>
        </div>
        {searchLoading && <p className="cotizacion-doc-info" role="status">Buscando productos…</p>}
        {searchError && <p className="cotizacion-doc-alert" role="alert">No se pudo consultar los productos. <button className="cotizacion-btn cotizacion-btn-secondary cotizacion-btn-sm" type="button" onClick={onRetrySearch}>Reintentar</button></p>}
        <ul className="cotizacion-doc-search-results">{products.filter(p => !form.detalles.some(d => d.productoID === p.productoID)).map(p => <li key={p.productoID}>
          <span>{p.nombre} · <strong>{formatPrice(p.promocion?.precioFinal ?? p.precioOriginal)}</strong></span>
          <button className="cotizacion-btn cotizacion-btn-sm" type="button" disabled={searchLoading || searchError} onClick={() => add(p)}>Agregar {p.nombre}</button>
        </li>)}</ul>
      </>}
      <div className="cotizacion-doc-table-wrap"><table className="cotizacion-doc-table">
        <thead><tr><th>Producto</th><th>Cantidad</th><th>Precio</th><th>Subtotal</th><th>Disponibilidad calculada</th>{editable && <th>Acciones</th>}</tr></thead>
        <tbody>{form.detalles.map(d => <tr key={d.productoID}>
          <td>{d.nombreProducto}</td><td>{editable ? <input className="cotizacion-doc-qty" aria-label={`Cantidad de ${d.nombreProducto}`} type="number" min={1} step={1} value={d.cantidad}
            onChange={e => setForm(prev => ({ ...prev, detalles: prev.detalles.map(item => item.productoID === d.productoID ? { ...item, cantidad: Number(e.target.value) } : item) }))} /> : d.cantidad}</td>
          <td>{formatPrice(d.precioUnitario)}</td><td>{formatPrice(d.cantidad * d.precioUnitario)}</td>
          <td>{dirty ? "Se revisará al guardar" : d.existenciaDisponible ? "Disponible al calcular" : "Sin stock suficiente al calcular"}</td>
          {editable && <td><button className="cotizacion-btn cotizacion-btn-danger cotizacion-btn-sm" type="button" onClick={() => setForm(prev => ({ ...prev, detalles: prev.detalles.filter(item => item.productoID !== d.productoID) }))}>Quitar {d.nombreProducto}</button></td>}
        </tr>)}</tbody>
      </table></div>
      <div className="cotizacion-doc-summary">
        <p className="cotizacion-doc-total">Total {editable ? "previsto" : "emitido"}: {formatPrice(form.detalles.reduce((sum, d) => sum + d.cantidad * d.precioUnitario, 0))}</p>
        <p className="cotizacion-doc-note">Cotizar no reserva existencias, no crea ventas ni realiza cobros. Al guardar o emitir se recalculan precios y disponibilidad.</p>
      </div>
      {error && <p className="cotizacion-doc-alert" role="alert">{error}</p>}
      {quote?.estado === "BORRADOR" && <p className="cotizacion-doc-info">{employee
        ? "Revise los productos y cantidades y pulse Emitir cotización para que el cliente pueda aceptarla o rechazarla. Si modifica el borrador, guarde los cambios antes de emitir."
        : "Su cotización está pendiente de revisión por la sucursal. Un empleado debe emitirla desde el panel administrativo; después podrá aceptarla o rechazarla aquí."}</p>}
      {quote && dirty && <div className="cotizacion-doc-info">
        <p>Guarde o descarte los cambios del borrador antes de cambiar su estado.</p>
      </div>}
      <div className="cotizacion-doc-actions">
        {editable && <button className="cotizacion-btn" type="submit">Guardar borrador</button>}
        {quote && dirty && <button className="cotizacion-btn cotizacion-btn-secondary" type="button" onClick={() => { setForm(initial); setError(""); }}>Descartar cambios sin guardar</button>}
        {quoteActions(quote?.estado, employee).map(state => <button key={state} className={`cotizacion-btn ${state === "RECHAZADA" || state === "ANULADA" ? "cotizacion-btn-danger" : ""}`} type="button" disabled={dirty}
          onClick={() => onState(state)}>{quoteActionLabels[state]}</button>)}
      </div>
    </fieldset>
  </form>;
}
