export const estadoLabels = {
  SOLICITADO: "Solicitado",
  ENVIADO: "Enviado",
  RECIBIDO: "Recibido",
  ANULADO: "Anulado",
};

export function getTransferActions(transfer, session) {
  if (!transfer || !session) return [];
  const source = session.isAdministrator || session.branchId === transfer.sucursalOrigenID;
  const destination = session.isAdministrator || session.branchId === transfer.sucursalDestinoID;
  if (transfer.estado === "SOLICITADO") return source ? ["ENVIADO", "ANULADO"] : [];
  if (transfer.estado === "ENVIADO") return [
    ...(destination ? ["RECIBIDO"] : []),
    ...(source ? ["ANULADO"] : []),
  ];
  return [];
}

export function validateTransfer(form) {
  const errors = {};
  const positive = value => Number.isSafeInteger(Number(value)) && Number(value) > 0;
  if (!positive(form.sucursalOrigenID)) errors.sucursalOrigenID = "Seleccione la sucursal de origen.";
  if (!positive(form.sucursalDestinoID)) errors.sucursalDestinoID = "Seleccione la sucursal de destino.";
  else if (Number(form.sucursalOrigenID) === Number(form.sucursalDestinoID)) {
    errors.sucursalDestinoID = "Origen y destino deben ser diferentes.";
  }
  if (!form.detalles?.length) errors.detalles = "Agregue al menos un producto del origen.";
  else if (form.detalles.some(d => !positive(d.elementoID) || !positive(d.valor) || Number(d.valor) > d.stock) ||
    new Set(form.detalles.map(d => Number(d.elementoID))).size !== form.detalles.length) {
    errors.detalles = "Use productos sin repetir y cantidades enteras positivas dentro del stock disponible.";
  }
  return errors;
}

export function buildTransferPayload(form) {
  const errors = validateTransfer(form);
  if (Object.keys(errors).length) throw new Error(Object.values(errors)[0]);
  return {
    fechaSolicitud: new Date().toISOString(),
    sucursalOrigenID: Number(form.sucursalOrigenID),
    sucursalDestinoID: Number(form.sucursalDestinoID),
    detalles: form.detalles.map(d => ({ productoID: Number(d.elementoID), cantidad: Number(d.valor) })),
  };
}

export function buildTransferStatePayload(transfer, state, session) {
  if (!getTransferActions(transfer, session).includes(state)) throw new Error("La transición de traslado no está permitida.");
  // The server records the actual transition time and resolves the employee from the token.
  return { id: transfer.trasladoID, estado: state };
}
