import assert from "node:assert/strict";
import { after, test } from "node:test";
import { fileURLToPath } from "node:url";
import { createElement } from "react";
import { renderToStaticMarkup } from "react-dom/server";
import { Provider } from "react-redux";
import { MemoryRouter, Routes, Route } from "react-router-dom";
import { createServer } from "vite";

globalThis.localStorage = { getItem: () => null, setItem: () => {}, removeItem: () => {} };
globalThis.location = { pathname: "/usuarios/1" };
const server = await createServer({ root: fileURLToPath(new URL("../", import.meta.url)), optimizeDeps: { noDiscovery: true, entries: [] }, server: { middlewareMode: true, watch: null, ws: false, hmr: false } });
const { store } = await server.ssrLoadModule("/src/api/store.js");
const { usuariosApi } = await server.ssrLoadModule("/src/api/usuariosApi.js");
const { clientesApi } = await server.ssrLoadModule("/src/api/clientesApi.js");
const { marcasApi } = await server.ssrLoadModule("/src/api/marcasApi.js");
const { promocionesApi } = await server.ssrLoadModule("/src/api/promocionesApi.js");
const { productosApi } = await server.ssrLoadModule("/src/api/productosApi.js");
const { inventariosApi } = await server.ssrLoadModule("/src/api/inventariosApi.js");
const originalFetch = globalThis.fetch;
after(async () => { for (const api of [usuariosApi, clientesApi, marcasApi, promocionesApi, productosApi, inventariosApi]) store.dispatch(api.util.resetApiState()); globalThis.fetch = originalFetch; await server.close(); });
const render = (component, entity, id = "1") => {
  location.pathname = `/${entity}/${id}`;
  return renderToStaticMarkup(createElement(Provider, { store }, createElement(MemoryRouter, { initialEntries: [location.pathname] },
    createElement(Routes, null, createElement(Route, { path: `/${entity}/:id`, element: createElement(component) })))));
};
test("employee info handles missing records, recovers without a nested role, and never displays a different cached employee", async () => {
  const { default: Component } = await server.ssrLoadModule("/src/pages/infos/UsuarioInfo.jsx");
  globalThis.fetch = async () => new Response("{}", { status: 404, headers: { "Content-Type": "application/json" } });
  await store.dispatch(usuariosApi.endpoints.getUsuarioById.initiate("1", { forceRefetch: true }));
  let html = render(Component, "usuarios");
  assert.match(html, /No se encontró el registro/); assert.match(html, /Reintentar/);
  await store.dispatch(usuariosApi.util.upsertQueryData("getUsuarioById", "1", { nombre: "Saved employee", nombreUsuario: "saved", email: "employee@example.test" }));
  html = render(Component, "usuarios"); assert.match(html, /Saved employee/); assert.match(html, /Sin rol/);
  assert.doesNotMatch(render(Component, "usuarios", "2"), /Saved employee/);
});
test("customer, brand, promotion and product info represent failed queries without rendering missing data", async () => {
  globalThis.fetch = async () => new Response("{}", { status: 500, headers: { "Content-Type": "application/json" } });
  for (const [file, entity, api, endpoint] of [
    ["ClienteInfo", "clientes", clientesApi, "getClienteById"], ["MarcaInfo", "marcas", marcasApi, "getMarcaById"],
    ["PromocionInfo", "promociones", promocionesApi, "getPromocionById"], ["ProductoInfo", "productos", productosApi, "getProductoById"],
  ]) {
    const { default: Component } = await server.ssrLoadModule(`/src/pages/infos/${file}.jsx`);
    if (entity === "promociones") await store.dispatch(promocionesApi.util.upsertQueryData("getProductosPromocion", "1", []));
    if (entity === "productos") await store.dispatch(inventariosApi.util.upsertQueryData("getInventarioProducto", "1", []));
    await store.dispatch(api.endpoints[endpoint].initiate("1", { forceRefetch: true }));
    const html = render(Component, entity);
    assert.match(html, /role="alert"/, file); assert.match(html, /Reintentar/, file);
  }
});
