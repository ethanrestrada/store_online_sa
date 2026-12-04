export const quoteStateLabels = { BORRADOR: "Borrador", EMITIDA: "Emitida", ACEPTADA: "Aceptada", RECHAZADA: "Rechazada", ANULADA: "Anulada" };
export const quoteActionLabels = { EMITIDA: "Emitir cotización", ACEPTADA: "Aceptar cotización", RECHAZADA: "Rechazar cotización", ANULADA: "Anular cotización" };
export function quoteActions(state, employee = false) {
  if (state === "BORRADOR") return employee ? ["EMITIDA", "ANULADA"] : ["ANULADA"];
  if (state === "EMITIDA") return ["ACEPTADA", "RECHAZADA", "ANULADA"];
  return [];
}
export function validateQuote(form) {
  if (!Number.isSafeInteger(Number(form.sucursalID)) || Number(form.sucursalID) <= 0) return "Seleccione una sucursal.";
  if (!form.detalles?.length || form.detalles.length > 100 ||
      form.detalles.some(d => !Number.isSafeInteger(Number(d.productoID)) || Number(d.productoID) <= 0 || !Number.isSafeInteger(Number(d.cantidad)) || Number(d.cantidad) <= 0) ||
      new Set(form.detalles.map(d => Number(d.productoID))).size !== form.detalles.length) return "Indique de 1 a 100 productos sin repetir y cantidades enteras positivas.";
  return "";
}
export function quotePayload(form, existing = false) {
  const error = validateQuote(form);
  if (error) throw new Error(error);
  return { ...(existing ? {} : { sucursalID: Number(form.sucursalID) }),
    detalles: form.detalles.map(d => ({ productoID: Number(d.productoID), cantidad: Number(d.cantidad) })) };
}
export function quoteForm(quote, initialBranch = 0) {
  return quote ? { sucursalID: quote.sucursalID, detalles: quote.detalles.map(d => ({ ...d })) } : { sucursalID: initialBranch, detalles: [] };
}
export function quoteSignature(form) {
  return JSON.stringify({ sucursalID: Number(form.sucursalID), detalles: form.detalles.map(d => [Number(d.productoID), Number(d.cantidad)]).sort((a, b) => a[0] - b[0]) });
}
