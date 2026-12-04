import assert from "node:assert/strict";
import { after, test } from "node:test";
import { fileURLToPath } from "node:url";
import { createElement } from "react";
import { renderToStaticMarkup } from "react-dom/server";
import { MemoryRouter } from "react-router-dom";
import { createServer } from "vite";

globalThis.localStorage = { getItem: () => null, setItem: () => {}, removeItem: () => {} };
globalThis.location = { pathname: "/categorias/1" };
const server = await createServer({ root: fileURLToPath(new URL("../", import.meta.url)),
  optimizeDeps: { noDiscovery: true, entries: [] }, server: { middlewareMode: true, watch: null, ws: false, hmr: false } });
const { default: Form } = await server.ssrLoadModule("/src/components/collection/ObjectForm.jsx");
const { store } = await server.ssrLoadModule("/src/api/store.js");
const { mantenimientoApi } = await server.ssrLoadModule("/src/api/mantenimientoApi.js");
const fetch = globalThis.fetch;
after(async () => { store.dispatch(mantenimientoApi.util.resetApiState()); globalThis.fetch = fetch; await server.close(); });
test("object forms display loaded values, lock during save and hide save controls on read-only routes", () => {
  const render = props => renderToStaticMarkup(createElement(MemoryRouter, null, createElement(Form, {
    title: "Categoría", initialForm: { nombre: "Saved category" }, fields: [{ name: "nombre", label: "Nombre" }],
    validateForm: () => ({}), onSubmit: () => {}, ...props,
  })));
  assert.match(render({ disabled: true }), /<fieldset disabled=""/);
  assert.match(render({}), /value="Saved category"/);
  assert.doesNotMatch(render({ readOnly: true }), /Guardar información/);
});
test("maintenance API sends category names as JSON strings and state changes as authorized paths", async () => {
  const calls = [];
  globalThis.fetch = async request => {
    const text = await request.text(); calls.push([request.method, new URL(request.url).pathname, text ? JSON.parse(text) : null]);
    return new Response(JSON.stringify("OK"), { headers: { "Content-Type": "application/json" } });
  };
  await store.dispatch(mantenimientoApi.endpoints.saveCategory.initiate({ nombre: "New" })).unwrap();
  await store.dispatch(mantenimientoApi.endpoints.saveCategory.initiate({ id: 3, nombre: "Changed" })).unwrap();
  await store.dispatch(mantenimientoApi.endpoints.toggleEntity.initiate({ entity: "productos", id: 1, active: false })).unwrap();
  assert.deepEqual(calls, [["POST", "/api/categorias", "New"], ["PUT", "/api/categorias/3", "Changed"], ["PATCH", "/api/productos/1/desactivar", null]]);
});
