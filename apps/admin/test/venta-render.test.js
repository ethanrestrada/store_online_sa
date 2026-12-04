import assert from "node:assert/strict";
import { after, test } from "node:test";
import { fileURLToPath } from "node:url";
import { createElement } from "react";
import { renderToStaticMarkup } from "react-dom/server";
import { Provider } from "react-redux";
import { MemoryRouter } from "react-router-dom";
import { createServer } from "vite";
import { saleToForm } from "../src/utils/ventaWorkflow.js";

const server = await createServer({ root: fileURLToPath(new URL("../", import.meta.url)),
  optimizeDeps: { noDiscovery: true, entries: [] }, server: { middlewareMode: true, watch: null, hmr: false, ws: false } });
after(() => server.close());
const { default: Form } = await server.ssrLoadModule("/src/components/venta/FormDeVenta.jsx");
const { store } = await server.ssrLoadModule("/src/api/store.js");
const sale = { ventaID: 7, estado: "PENDIENTE", sucursalID: 2, total: 180,
  fecha: "2026-12-04T12:00:00Z", cliente: { clienteID: 1, nombre: "Client" },
  detalles: [{ cantidad: 2, precioOriginal: 100, precioUnitario: 90, producto: { productoID: 1, nombre: "Product 1" } }],
};
function render(state, readOnly = false) {
  const current = { ...sale, estado: state };
  return renderToStaticMarkup(createElement(Provider, { store }, createElement(MemoryRouter, null,
    createElement(Form, { sale: current, initialForm: saleToForm(current), readOnly, onSubmit: () => {}, branchName: "Branch 2", employeeName: "Employee" }))));
}

test("pending sale renders stored quantities, branch and controls to save existing lines", () => {
  const html = render("PENDIENTE");
  assert.match(html, /Branch 2/); assert.match(html, /Product 1/);
  assert.match(html, /aria-label="Cantidad de Product 1"/);
  assert.match(html, /Guardar venta/); assert.match(html, /value="PAGADO"/);
  assert.match(html, /value="CANCELADO"/);
});

test("paid sales lock lines and offer cancellation; canceled sales and view route have no mutation controls", () => {
  const paid = render("PAGADO");
  assert.doesNotMatch(paid, /type="number"|>Quitar<|Agregar producto|value="PENDIENTE"/);
  assert.match(paid, /value="CANCELADO"/);
  for (const html of [render("CANCELADO"), render("PENDIENTE", true)]) {
    assert.doesNotMatch(html, /<select|type="number"|>Quitar<|Guardar venta|Cancelar venta/);
    assert.match(html, /<td>2<\/td>/);
  }
});

test("zero price promotions remain zero in the table and total preview", () => {
  const current = { ...sale, total: 0, detalles: [{ ...sale.detalles[0], precioUnitario: 0 }] };
  const html = renderToStaticMarkup(createElement(Provider, { store }, createElement(MemoryRouter, null,
    createElement(Form, { sale: current, initialForm: saleToForm(current), readOnly: true, onSubmit: () => {}, branchName: "Branch 2", employeeName: "Employee" }))));
  assert.match(html, /Q\s*0\.00/);
  assert.doesNotMatch(html, /Q\s*180\.00/);
});
