export function buildPedidoRequest(cart, branchId, customerId, storage = localStorage, newId = () => crypto.randomUUID()) {
  if (!Number.isSafeInteger(branchId) || branchId <= 0) throw new Error("Seleccione una sucursal.");
  if (!customerId) throw new Error("Inicie sesión para enviar el pedido.");
  if (!cart.length || cart.length > 100 || cart.some(p => !Number.isSafeInteger(p.productoID) || p.productoID <= 0 ||
    !Number.isSafeInteger(p.cantidad) || p.cantidad <= 0) || new Set(cart.map(p => p.productoID)).size !== cart.length) {
    throw new Error("Revise los productos y sus cantidades enteras positivas.");
  }
  const detalles = cart.map(p => ({ productoID: p.productoID, cantidad: p.cantidad })).sort((a, b) => a.productoID - b.productoID);
  const signature = JSON.stringify({ sucursalID: branchId, detalles });
  const key = `pedidoSolicitud:${customerId}`;
  let previous;
  try { previous = JSON.parse(storage.getItem(key)); } catch { /* Replace invalid draft metadata. */ }
  const solicitudID = previous?.signature === signature ? previous.solicitudID : newId();
  storage.setItem(key, JSON.stringify({ signature, solicitudID }));
  return { solicitudID, sucursalID: branchId, detalles };
}
