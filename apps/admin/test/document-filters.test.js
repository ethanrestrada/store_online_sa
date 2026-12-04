import assert from "node:assert/strict";
import { Buffer } from "node:buffer";
import { after, test } from "node:test";
import { fileURLToPath } from "node:url";
import { createElement } from "react";
import { renderToStaticMarkup } from "react-dom/server";
import { Provider } from "react-redux";
import { MemoryRouter } from "react-router-dom";
import { createServer } from "vite";

const storage = new Map();
globalThis.localStorage = { getItem: key => storage.get(key) ?? null, setItem: (key, value) => storage.set(key, value), removeItem: key => storage.delete(key) };
const token = administrator => storage.set("token", `e30.${Buffer.from(JSON.stringify({ sub: "1", actor_type: "employee", branch_id: "1", role: administrator ? "administrador" : "gerente", exp: Date.now() / 1000 + 3600 })).toString("base64url")}.sig`);
const server = await createServer({ root: fileURLToPath(new URL("../", import.meta.url)), optimizeDeps: { noDiscovery: true, entries: [] }, server: { middlewareMode: true, watch: null, ws: false, hmr: false } });
const { store } = await server.ssrLoadModule("/src/api/store.js");
const { pedidosApi } = await server.ssrLoadModule("/src/api/pedidosApi.js");
const { cotizacionesApi } = await server.ssrLoadModule("/src/api/cotizacionesApi.js");
const { sucursalesApi } = await server.ssrLoadModule("/src/api/sucursalesApi.js");
const { default: Filters } = await server.ssrLoadModule("/src/components/DocumentFilters.jsx");
const { emptyDocumentFilters } = await server.ssrLoadModule("/src/utils/documentFilters.js");
const { default: Orders } = await server.ssrLoadModule("/src/pages/Pedidos.jsx");
const { default: Quotes } = await server.ssrLoadModule("/src/pages/Cotizaciones.jsx");
const originalFetch = globalThis.fetch;
after(async () => { for (const api of [pedidosApi, cotizacionesApi, sucursalesApi]) store.dispatch(api.util.resetApiState()); globalThis.fetch = originalFetch; await server.close(); });
const render = (component, props) => renderToStaticMarkup(createElement(Provider, { store }, createElement(MemoryRouter, null, createElement(component, props))));

test("both lists send encoded search, date, state, branch and page filters without session hints", async () => {
  token(true);
  const urls = [];
  globalThis.fetch = async request => { urls.push(new URL(request.url)); return new Response(JSON.stringify({ items: [], totalCount: 0 }), { headers: { "Content-Type": "application/json" } }); };
  const args = { busqueda: "  Ana & José  ", estado: "", fechaDesde: "2026-07-01", fechaHasta: "2026-07-02", sucursalId: 2, pageNumber: 3, scope: 99 };
  await store.dispatch(pedidosApi.endpoints.getPedidos.initiate(args)).unwrap();
  await store.dispatch(cotizacionesApi.endpoints.getCotizaciones.initiate(args)).unwrap();
  assert.equal(urls.length, 2);
  for (const url of urls) {
    for (const [key, value] of Object.entries({ busqueda: "Ana & José", fechaDesde: "2026-07-01", fechaHasta: "2026-07-02", sucursalId: "2", pageNumber: "3" })) assert.equal(url.searchParams.get(key), value);
    assert.equal(url.searchParams.has("scope"), false); assert.equal(url.searchParams.has("estado"), false);
  }
});

test("search controls appear in both screens and branch selection is restricted to administrators", async () => {
  token(false);
  for (const component of [Orders, Quotes]) {
    const html = render(component);
    assert.match(html, /type="search"/); assert.match(html, /Número o nombre del cliente/);
    assert.match(html, /name="fechaDesde"/); assert.match(html, /name="fechaHasta"/);
    assert.match(html, /Limpiar filtros/); assert.doesNotMatch(html, /name="sucursalId"/);
  }
  token(true);
  await store.dispatch(sucursalesApi.util.upsertQueryData("getSucursalBusqueda", {}, [{ sucursalID: 2, nombre: "Branch two" }]));
  const html = render(Filters, { value: emptyDocumentFilters, states: ["BORRADOR"], onApply: () => {} });
  assert.match(html, /Todas las sucursales/); assert.match(html, /Branch two/);
});
