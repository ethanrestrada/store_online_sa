import assert from "node:assert/strict";
import { after, test } from "node:test";
import { fileURLToPath } from "node:url";
import { createElement } from "react";
import { renderToStaticMarkup } from "react-dom/server";
import { Provider } from "react-redux";
import { MemoryRouter } from "react-router-dom";
import { createServer } from "vite";

const values = new Map([["cart", JSON.stringify([{ productoID: 1, cantidad: 2, nombre: "Product 1", precio: 0.01 }])]]);
globalThis.localStorage = { getItem: key => values.get(key) ?? null, setItem: (key, value) => values.set(key, value), removeItem: key => values.delete(key) };
const server = await createServer({ root: fileURLToPath(new URL("../", import.meta.url)),
  optimizeDeps: { noDiscovery: true, entries: [] }, server: { middlewareMode: true, watch: null, hmr: false, ws: false } });
after(async () => {
  store.dispatch(productosApi.util.resetApiState());
  await server.close();
});
const { default: Cart } = await server.ssrLoadModule("/src/pages/Cart.jsx");
const { store } = await server.ssrLoadModule("/src/app/store.js");
const { setSucursal } = await server.ssrLoadModule("/src/app/sucursalSlice.js");
const { productosApi } = await server.ssrLoadModule("/src/api/productosApi.js");
const render = () => renderToStaticMarkup(createElement(Provider, { store }, createElement(MemoryRouter, null, createElement(Cart))));

test("cart renders without a selected branch and keeps submission disabled", () => {
  const html = render();
  assert.match(html, /Seleccione una sucursal/);
  assert.match(html, /Product 1/);
  assert.match(html, /disabled="">Enviar pedido/);
});

test("cart uses public server prices and disables submission when stock is insufficient", async () => {
  store.dispatch(setSucursal({ sucursalID: 1, nombre: "Central" }));
  const args = { id: 1, productoIds: [1] };
  await store.dispatch(productosApi.util.upsertQueryData("getInventariosParaCarrito", args, [{ productoID: 1, stock: 10, precioUnitario: 90 }]));
  let html = render();
  assert.match(html, /180\.00/);
  assert.doesNotMatch(html, /disabled="">Enviar pedido/);
  await store.dispatch(productosApi.util.upsertQueryData("getInventariosParaCarrito", args, [{ productoID: 1, stock: 0, precioUnitario: 90 }]));
  html = render();
  assert.match(html, /Stock disponible: 0/);
  assert.match(html, /disabled="">Enviar pedido/);
});
