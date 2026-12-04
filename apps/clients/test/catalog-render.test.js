import assert from "node:assert/strict";
import { Buffer } from "node:buffer";
import { after, test } from "node:test";
import { fileURLToPath } from "node:url";
import { createElement } from "react";
import { renderToStaticMarkup } from "react-dom/server";
import { Provider } from "react-redux";
import { MemoryRouter, Routes, Route } from "react-router-dom";
import { createServer } from "vite";
import { readCatalogFilters } from "../src/utils/catalogFilters.js";

const storage = new Map();
globalThis.localStorage = { getItem: key => storage.get(key) ?? null, setItem: (key, value) => storage.set(key, value), removeItem: key => storage.delete(key) };
const server = await createServer({ root: fileURLToPath(new URL("../", import.meta.url)), optimizeDeps: { noDiscovery: true, entries: [] }, server: { middlewareMode: true, watch: null, ws: false, hmr: false } });
const { store } = await server.ssrLoadModule("/src/app/store.js");
const { productosApi } = await server.ssrLoadModule("/src/api/productosApi.js");
const { marcasParaProductoApi: brandsApi } = await server.ssrLoadModule("/src/api/marcasApi.js");
const { categoriasParaProductoApi: categoriesApi } = await server.ssrLoadModule("/src/api/categoriasApi.js");
const { default: Catalog } = await server.ssrLoadModule("/src/pages/ProductCollection.jsx");
const { default: Brands } = await server.ssrLoadModule("/src/pages/Marcas.jsx");
const { default: Product } = await server.ssrLoadModule("/src/pages/ProductView.jsx");
const { default: Account } = await server.ssrLoadModule("/src/pages/Account.jsx");
const { clientesApi } = await server.ssrLoadModule("/src/api/clientesApi.js");
const originalFetch = globalThis.fetch;
after(async () => { for (const api of [productosApi, brandsApi, categoriesApi, clientesApi]) store.dispatch(api.util.resetApiState()); globalThis.fetch = originalFetch; await server.close(); });
const render = (component, url, path = "/collections") => renderToStaticMarkup(createElement(Provider, { store }, createElement(MemoryRouter, { initialEntries: [url] },
  createElement(Routes, null, createElement(Route, { path, element: createElement(component) })))));
const args = url => readCatalogFilters(new URL(url, "https://test").searchParams);
const page = (number, count = 12) => ({ items: [{ productoID: number * 10, nombre: `Page ${number} item`, precioUnitario: 100 }], pageNumber: number, pageSize: 10, totalPages: 2, totalCount: count });
const failure = () => new Response(JSON.stringify({ mensaje: "Error" }), { status: 500, headers: { "Content-Type": "application/json" } });

test("catalog renders first and last page with bounded navigation and never shows another page's cached products", async () => {
  await store.dispatch(productosApi.util.upsertQueryData("getProductos", args("/collections"), page(1)));
  let html = render(Catalog, "/collections");
  assert.match(html, /Page 1 item/); assert.match(html, /disabled="">Anterior/); assert.doesNotMatch(html, /disabled="">Siguiente/);
  html = render(Catalog, "/collections?page=2");
  assert.doesNotMatch(html, /Page 1 item/); assert.match(html, /Cargando productos/);
  await store.dispatch(productosApi.util.upsertQueryData("getProductos", args("/collections?page=2"), page(2)));
  html = render(Catalog, "/collections?page=2");
  assert.match(html, /Page 2 item/); assert.match(html, /Página 2 de 2/); assert.match(html, /disabled="">Siguiente/);
});
test("catalog empty, failed and recovered queries produce distinct states and usable retry controls", async () => {
  const url = "/collections?search=empty";
  await store.dispatch(productosApi.util.upsertQueryData("getProductos", args(url), { items: [], pageNumber: 1, pageSize: 10, totalPages: 0, totalCount: 0 }));
  assert.match(render(Catalog, url), /No hay productos/);
  globalThis.fetch = async () => failure();
  await store.dispatch(productosApi.endpoints.getProductos.initiate(args(url), { forceRefetch: true }));
  let html = render(Catalog, url); assert.match(html, /Reintentar productos/); assert.doesNotMatch(html, /No hay productos/);
  globalThis.fetch = async () => new Response(JSON.stringify(page(1)), { headers: { "Content-Type": "application/json" } });
  await store.dispatch(productosApi.endpoints.getProductos.initiate(args(url), { forceRefetch: true }));
  assert.match(render(Catalog, url), /Page 1 item/);
});
test("failed filter queries have separate retry controls without discarding loaded catalog results", async () => {
  globalThis.fetch = async () => failure();
  await store.dispatch(categoriesApi.endpoints.getCategoriasProducto.initiate({ busqueda: null, categorias: null }, { forceRefetch: true }));
  await store.dispatch(brandsApi.endpoints.getMarcasProducto.initiate({ precioMin: 0, precioMax: 10000, busqueda: null, categorias: null }, { forceRefetch: true }));
  const html = render(Catalog, "/collections");
  assert.match(html, /Reintentar categorías/); assert.match(html, /Reintentar marcas/); assert.match(html, /Page 1 item/);
});
test("brands distinguish empty results from HTTP failure and recover on a successful query", async () => {
  await store.dispatch(brandsApi.util.upsertQueryData("getMarcas", undefined, []));
  assert.match(render(Brands, "/marcas", "/marcas"), /No hay marcas disponibles/);
  globalThis.fetch = async () => failure();
  await store.dispatch(brandsApi.endpoints.getMarcas.initiate(undefined, { forceRefetch: true }));
  assert.match(render(Brands, "/marcas", "/marcas"), /Reintentar/);
  await store.dispatch(brandsApi.util.upsertQueryData("getMarcas", undefined, [{ marcaID: 1, nombre: "Saved brand" }]));
  assert.match(render(Brands, "/marcas", "/marcas"), /Saved brand/);
});
test("a failed recommendation query preserves the product page and its stock controls", async () => {
  await store.dispatch(productosApi.util.upsertQueryData("getProductoById", "1", { productoID: 1, nombre: "Visible product", descripcion: "Saved description", precioUnitario: 100, marca: { nombre: "Brand" }, categoria: { nombre: "Audio" } }));
  await store.dispatch(productosApi.util.upsertQueryData("getInventarioProducto", "1", []));
  globalThis.fetch = async () => failure();
  await store.dispatch(productosApi.endpoints.getProductos.initiate({ categorias: ["Audio"], pageSize: 5 }, { forceRefetch: true }));
  const html = render(Product, "/collections/view/1", "/collections/view/:id");
  assert.match(html, /Visible product/); assert.match(html, /Reintentar recomendaciones/); assert.match(html, /Añadir al carrito/);
});
test("the previously empty account route renders the current customer's saved profile", async () => {
  storage.set("token", `e30.${Buffer.from(JSON.stringify({ sub: "7", actor_type: "customer", exp: Math.floor(Date.now() / 1000) + 3600 })).toString("base64url")}.signature`);
  await store.dispatch(clientesApi.util.upsertQueryData("getCliente", 7, { nombre: "Real customer", email: "saved@example.test", direccion: "Saved address" }));
  const html = render(Account, "/account", "/account");
  assert.match(html, /Real customer/); assert.match(html, /saved@example.test/); assert.match(html, /Mis pedidos/);
  storage.delete("token");
});
