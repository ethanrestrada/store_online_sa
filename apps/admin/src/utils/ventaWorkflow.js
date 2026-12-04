export const saleStateLabels = { PENDIENTE: "Pendiente", PAGADO: "Pagado", CANCELADO: "Cancelado" };

export function getSaleStates(sale) {
  if (!sale) return ["PENDIENTE"];
  if (sale.estado === "PENDIENTE") return ["PENDIENTE", "PAGADO", "CANCELADO"];
  if (sale.estado === "PAGADO") return ["PAGADO", "CANCELADO"];
  return ["CANCELADO"];
}

export function initialSaleForm(branchId) {
  return { fecha: new Date().toISOString().slice(0, 10), clienteID: 0, clienteNombre: "",
    sucursalID: branchId, estado: "PENDIENTE", detalles: [] };
}

export function saleToForm(sale) {
  return {
    fecha: sale.fecha.slice(0, 10), clienteID: sale.cliente.clienteID, clienteNombre: sale.cliente.nombre,
    sucursalID: sale.sucursalID, estado: sale.estado,
    detalles: sale.detalles.map(d => ({ elementoID: d.producto.productoID, nombre: d.producto.nombre,
      valor: d.cantidad, precioOriginal: d.precioOriginal, precioFinal: d.precioUnitario })),
  };
}

export function validateSaleForm(form, sale) {
  const errors = {};
  const positive = n => Number.isSafeInteger(Number(n)) && Number(n) > 0;
  if (!getSaleStates(sale).includes(form.estado)) errors.estado = "La transición de estado no está permitida.";
  // Cancellation preserves the registered lines and must remain possible for inactive products.
  if (sale && (sale.estado !== "PENDIENTE" || form.estado === "CANCELADO")) return errors;
  if (!positive(form.clienteID)) errors.clienteID = "Seleccione un cliente.";
  if (!positive(form.sucursalID)) errors.sucursalID = "Seleccione una sucursal válida.";
  if (!form.fecha || !Number.isFinite(Date.parse(`${form.fecha}T00:00:00Z`))) errors.fecha = "Ingrese una fecha válida.";
  if (!form.detalles?.length || form.detalles.length > 100 ||
      form.detalles.some(d => !positive(d.elementoID) || !positive(d.valor)) ||
      new Set(form.detalles.map(d => Number(d.elementoID))).size !== form.detalles.length) {
    errors.detalles = "Indique de 1 a 100 productos sin repetir, con cantidades enteras positivas.";
  }
  return errors;
}

function requireValid(form, sale) {
  const errors = validateSaleForm(form, sale);
  if (Object.keys(errors).length) throw new Error(Object.values(errors)[0]);
}
const lines = form => form.detalles.map(d => ({ productoID: Number(d.elementoID), cantidad: Number(d.valor) }));

export function buildSaleCreatePayload(form) {
  requireValid(form);
  return { clienteID: Number(form.clienteID), sucursalID: Number(form.sucursalID),
    fecha: `${form.fecha}T00:00:00Z`, detalles: lines(form) };
}

export function buildSaleUpdatePayload(form, sale) {
  requireValid(form, sale);
  return { id: sale.ventaID, estado: form.estado,
    ...(sale.estado === "PENDIENTE" && form.estado !== "CANCELADO" ? { detalles: lines(form) } : {}),
  };
}
