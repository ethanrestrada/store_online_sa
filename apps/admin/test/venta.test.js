import assert from "node:assert/strict";
import test from "node:test";
import { buildSaleCreatePayload, buildSaleUpdatePayload, getSaleStates, saleToForm, validateSaleForm } from "../src/utils/ventaWorkflow.js";

const sale = { ventaID: 7, estado: "PENDIENTE", sucursalID: 2, total: 180,
  fecha: "2026-12-04T12:00:00Z", cliente: { clienteID: 1, nombre: "Client" },
  detalles: [{ detalleVentaID: 4, cantidad: 2, precioOriginal: 100, precioUnitario: 90,
    producto: { productoID: 1, nombre: "Product 1" } }],
};

test("sale state options match the server and never reopen a canceled sale", () => {
  assert.deepEqual(getSaleStates(), ["PENDIENTE"]);
  assert.deepEqual(getSaleStates(sale), ["PENDIENTE", "PAGADO", "CANCELADO"]);
  assert.deepEqual(getSaleStates({ estado: "PAGADO" }), ["PAGADO", "CANCELADO"]);
  assert.deepEqual(getSaleStates({ estado: "CANCELADO" }), ["CANCELADO"]);
});

test("saving sends the entire final product list including changed existing quantities", () => {
  const form = saleToForm(sale);
  form.detalles[0].valor = 3;
  form.detalles.push({ elementoID: 2, valor: 1, precioFinal: 0.01 });
  form.estado = "PAGADO";
  assert.deepEqual(buildSaleUpdatePayload(form, sale), {
    id: 7, estado: "PAGADO", detalles: [{ productoID: 1, cantidad: 3 }, { productoID: 2, cantidad: 1 }],
  });
  form.detalles.shift();
  assert.deepEqual(buildSaleUpdatePayload(form, sale).detalles, [{ productoID: 2, cantidad: 1 }]);
});

test("cancellation sends only state and preserves registered details even when local lines are invalid", () => {
  const form = { ...saleToForm(sale), estado: "CANCELADO", detalles: [] };
  assert.deepEqual(buildSaleUpdatePayload(form, sale), { id: 7, estado: "CANCELADO" });
  assert.deepEqual(buildSaleUpdatePayload(form, { ...sale, estado: "PAGADO" }), { id: 7, estado: "CANCELADO" });
});

test("creation and edits omit client prices, totals, employee and series", () => {
  const form = saleToForm(sale);
  const create = buildSaleCreatePayload(form);
  assert.deepEqual(create, { clienteID: 1, sucursalID: 2, fecha: "2026-12-04T00:00:00Z", detalles: [{ productoID: 1, cantidad: 2 }] });
  assert.equal(form.sucursalID, 2);
  for (const payload of [create, buildSaleUpdatePayload(form, sale)]) {
    for (const key of ["total", "usuarioID", "serie"]) assert.equal(key in payload, false);
  }
});

test("invalid quantities, duplicates, empty lines and invalid state transitions are rejected before submission", () => {
  for (const detalles of [[], [{ elementoID: 1, valor: 0 }], [{ elementoID: 1, valor: 1.5 }], [{ elementoID: 1, valor: 1 }, { elementoID: 1, valor: 2 }]]) {
    const form = { ...saleToForm(sale), detalles };
    assert.ok(validateSaleForm(form, sale).detalles);
    assert.throws(() => buildSaleUpdatePayload(form, sale));
  }
  assert.throws(() => buildSaleUpdatePayload(saleToForm(sale), { ...sale, estado: "CANCELADO" }));
});
