import assert from "node:assert/strict";
import { after, test } from "node:test";
import { fileURLToPath } from "node:url";
import { createElement } from "react";
import { renderToStaticMarkup } from "react-dom/server";
import { Provider } from "react-redux";
import { MemoryRouter } from "react-router-dom";
import { createServer } from "vite";

const server = await createServer({
  root: fileURLToPath(new URL("../", import.meta.url)),
  optimizeDeps: { noDiscovery: true, entries: [] },
  server: { middlewareMode: true, watch: null, hmr: false, ws: false },
});
after(() => server.close());
const { default: Form } = await server.ssrLoadModule("/src/components/traslado/FormDeTraslado.jsx");
const { store } = await server.ssrLoadModule("/src/api/store.js");
const transfer = { trasladoID: 1, sucursalOrigenID: 1, sucursalDestinoID: 2,
  estado: "SOLICITADO", serie: "TRSLD-1", fechaSolicitud: "2026-12-04T12:00:00Z" };

function render(session, state, readOnly = false) {
  const current = { ...transfer, estado: state };
  return renderToStaticMarkup(createElement(Provider, { store },
    createElement(MemoryRouter, null, createElement(Form, {
      transfer: current, session, readOnly, onSubmit: () => {},
      initialForm: { ...current, detalles: [{ elementoID: 1, nombre: "Product 1", valor: 2 }] },
      sucursales: [{ sucursalID: 1, nombre: "Branch 1" }, { sucursalID: 2, nombre: "Branch 2" }],
    }))));
}

test("transfer screen renders source and destination with read-only saved quantities", () => {
  const html = render({ branchId: 1 }, "SOLICITADO");
  assert.match(html, /Branch 1/);
  assert.match(html, /Branch 2/);
  assert.match(html, /Product 1/);
  assert.match(html, /<td>2<\/td>/);
  assert.doesNotMatch(html, /type="number"|>Quitar<|Buscar\.\.\./);
  assert.match(html, /value="ENVIADO"/);
  assert.match(html, /value="ANULADO"/);
  assert.doesNotMatch(html, /value="RECIBIDO"/);
});

test("destination screen offers receipt only after sending and view route has no mutation controls", () => {
  assert.doesNotMatch(render({ branchId: 2 }, "SOLICITADO"), /<select|Guardar estado/);
  const sent = render({ branchId: 2 }, "ENVIADO");
  assert.match(sent, /value="RECIBIDO"/);
  assert.doesNotMatch(sent, /value="ANULADO"|value="ENVIADO"/);
  assert.doesNotMatch(render({ isAdministrator: true }, "ENVIADO", true), /<select|Guardar estado/);
  for (const state of ["ANULADO", "RECIBIDO"]) {
    assert.doesNotMatch(render({ isAdministrator: true }, state), /<select|Guardar estado/);
  }
});
