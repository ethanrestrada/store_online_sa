import assert from "node:assert/strict";
import { after, test } from "node:test";
import { Buffer } from "node:buffer";
import { fileURLToPath } from "node:url";
import { createElement } from "react";
import { renderToStaticMarkup } from "react-dom/server";
import { Provider } from "react-redux";
import { MemoryRouter } from "react-router-dom";
import { createServer } from "vite";
import { quoteActions, quotePayload, quoteSignature } from "../../packages/ui/src/quoteWorkflow.js";

const values = new Map([["cart", JSON.stringify([{ productoID: 9, nombre: "Guest product", cantidad: 1, precio: 10 }])]]);
globalThis.localStorage = { getItem: key => values.get(key) ?? null, setItem: (key, value) => values.set(key, value), removeItem: key => values.delete(key) };
globalThis.window = new EventTarget();
const server = await createServer({ root: fileURLToPath(new URL("../", import.meta.url)),
  optimizeDeps: { noDiscovery: true, entries: [] }, server: { middlewareMode: true, watch: null, hmr: false, ws: false } });
const { store } = await server.ssrLoadModule("/src/app/store.js");
const { carritosApi } = await server.ssrLoadModule("/src/api/carritosApi.js");
const { cotizacionesApi } = await server.ssrLoadModule("/src/api/cotizacionesApi.js");
const { pedidosApi } = await server.ssrLoadModule("/src/api/pedidosApi.js");
const { baseQuery } = await server.ssrLoadModule("/src/api/baseQuery.js");
const { default: Cart } = await server.ssrLoadModule("/src/pages/Cart.jsx");
const { default: Banner } = await server.ssrLoadModule("/src/components/GuestCartBanner.jsx");
const { CotizacionDocument } = await server.ssrLoadModule("@store/ui");
const { resetCustomerCaches } = await server.ssrLoadModule("/src/utils/customerSession.js");
const nativeFetch = globalThis.fetch;
after(async () => { resetCustomerCaches(store.dispatch); globalThis.fetch = nativeFetch; await server.close(); });
function login(id) {
  values.set("token", `e30.${Buffer.from(JSON.stringify({ sub: String(id), actor_type: "customer", exp: Date.now() / 1000 + 600 })).toString("base64url")}.signature`);
}
const render = Component => renderToStaticMarkup(createElement(Provider, { store }, createElement(MemoryRouter, null, createElement(Component))));

test("account cart comes only from the API and guest contents require an explicit import", async () => {
  login(42);
  await store.dispatch(carritosApi.util.upsertQueryData("getCarrito", 42, { clienteID: 42, total: 60,
    detalles: [{ productoID: 1, nombreProducto: "Account product", cantidad: 3, precioUnitario: 20, productoActivo: true }] }));
  const html = render(Cart);
  assert.match(html, /Account product/); assert.doesNotMatch(html, /Guest product/);
  assert.match(render(Banner), /Incorporar a mi carrito/);
  login(99);
  assert.doesNotMatch(render(Cart), /Account product|Guest product/);
  values.delete("token");
  assert.match(render(Cart), /Guest product/);
  assert.doesNotMatch(render(Cart), /Account product/);
});

test("private caches are cleared on account changes without deleting the guest cart", async () => {
  await store.dispatch(cotizacionesApi.util.upsertQueryData("getCotizaciones", { customerId: 42 }, { items: [{ cotizacionID: 3 }] }));
  resetCustomerCaches(store.dispatch);
  assert.equal(Object.keys(store.getState().carritosApi.queries).length, 0);
  assert.equal(Object.keys(store.getState().cotizacionesApi.queries).length, 0);
  assert.equal(store.getState().cart[0].nombre, "Guest product");
});

test("cart and quote mutations use persistent contracts with quantities and no owner or price fields", async () => {
  login(42);
  const requests = [];
  globalThis.fetch = async request => {
    requests.push({ path: new URL(request.url).pathname.toLowerCase(), method: request.method, body: JSON.parse(await request.text()) });
    return new Response(JSON.stringify({ clienteID: 42, detalles: [], cotizacionID: 8 }), { headers: { "Content-Type": "application/json" } });
  };
  await store.dispatch(carritosApi.endpoints.setCartProduct.initiate({ productoID: 1, cantidad: 4 })).unwrap();
  await store.dispatch(carritosApi.endpoints.importCart.initiate([{ productoID: 9, cantidad: 1 }])).unwrap();
  await store.dispatch(cotizacionesApi.endpoints.quoteFromCart.initiate(2)).unwrap();
  await store.dispatch(cotizacionesApi.endpoints.updateCotizacion.initiate({ id: 8, detalles: [{ productoID: 1, cantidad: 3 }] })).unwrap();
  await store.dispatch(pedidosApi.endpoints.createPedidoDesdeCarrito.initiate({ solicitudID: "key", sucursalID: 2,
    detalles: [{ productoID: 1, cantidad: 3 }], total: 0.01 })).unwrap();
  assert.deepEqual(requests.map(r => [r.method, r.path, r.body]), [
    ["PUT", "/api/carritos/actual/productos/1", { cantidad: 4 }],
    ["POST", "/api/carritos/actual/importar", { detalles: [{ productoID: 9, cantidad: 1 }] }],
    ["POST", "/api/cotizaciones/desde-carrito", { sucursalID: 2 }],
    ["PUT", "/api/cotizaciones/8", { detalles: [{ productoID: 1, cantidad: 3 }] }],
    ["POST", "/api/pedidos/desde-carrito", { solicitudID: "key", sucursalID: 2, detallesEsperados: [{ productoID: 1, cantidad: 3 }] }],
  ]);
});

test("responses started under another account are rejected before reaching private caches", async () => {
  login(42);
  let release, started;
  const waiting = new Promise(resolve => { release = resolve; });
  const ready = new Promise(resolve => { started = resolve; });
  globalThis.fetch = async () => { started(); await waiting; return new Response(JSON.stringify({ clienteID: 42 }), { headers: { "Content-Type": "application/json" } }); };
  const response = baseQuery("/carritos/actual", { signal: new AbortController().signal, dispatch: store.dispatch,
    getState: store.getState, type: "query", endpoint: "getCarrito" }, {});
  await ready;
  login(99);
  release();
  const result = await response;
  assert.equal(result.error.status, "CUSTOM_ERROR");
  assert.equal(result.data, undefined);
});

const quote = { cotizacionID: 3, sucursalID: 1, estado: "BORRADOR", totalEstimado: 0,
  detalles: [{ productoID: 1, nombreProducto: "Quoted product", cantidad: 2, precioUnitario: 0, existenciaDisponible: false }] };
const formatPrice = value => `Q${Number(value).toFixed(2)}`;
function renderQuote(state, employee = false) {
  return renderToStaticMarkup(createElement(CotizacionDocument, { quote: { ...quote, estado: state }, employee, formatPrice,
    onSearch: () => {}, onBranch: () => {}, onSave: () => {}, onState: () => {} }));
}
test("quote screens restrict issuing to employees and freeze editing after issue", () => {
  assert.match(renderQuote("BORRADOR"), /Guardar borrador/);
  assert.doesNotMatch(renderQuote("BORRADOR"), />Emitir cotización<\/button>/);
  assert.match(renderQuote("BORRADOR", true), />Emitir cotización<\/button>/);
  const issued = renderQuote("EMITIDA");
  assert.doesNotMatch(issued, /type="number"|Guardar borrador/);
  assert.match(issued, />Aceptar cotización<\/button>/); assert.match(issued, />Rechazar cotización<\/button>/);
  assert.match(issued, /Q0\.00/); assert.match(issued, /Sin stock suficiente/);
  for (const state of ["ACEPTADA", "RECHAZADA", "ANULADA"]) assert.doesNotMatch(renderQuote(state), /<button|type="number"/);
});
test("quote workflow preserves scope, validates quantities and detects unsaved changes", () => {
  assert.deepEqual(quoteActions("BORRADOR"), ["ANULADA"]);
  assert.deepEqual(quoteActions("BORRADOR", true), ["EMITIDA", "ANULADA"]);
  const form = { sucursalID: 1, detalles: quote.detalles };
  assert.deepEqual(quotePayload(form), { sucursalID: 1, detalles: [{ productoID: 1, cantidad: 2 }] });
  assert.deepEqual(quotePayload(form, true), { detalles: [{ productoID: 1, cantidad: 2 }] });
  assert.notEqual(quoteSignature(form), quoteSignature({ ...form, detalles: [{ productoID: 1, cantidad: 3 }] }));
  for (const cantidad of [0, -1, 1.5]) assert.throws(() => quotePayload({ ...form, detalles: [{ productoID: 1, cantidad }] }));
});
