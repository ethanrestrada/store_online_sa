import assert from "node:assert/strict";
import test from "node:test";
import { buildTransferPayload, buildTransferStatePayload, getTransferActions, validateTransfer } from "../src/utils/trasladoWorkflow.js";

const transfer = { trasladoID: 7, sucursalOrigenID: 1, sucursalDestinoID: 2, estado: "SOLICITADO" };
const source = { branchId: 1 };
const destination = { branchId: 2 };
const admin = { branchId: 3, isAdministrator: true };

test("only source or administrator can send or cancel a requested transfer", () => {
  for (const actor of [source, admin]) assert.deepEqual(getTransferActions(transfer, actor), ["ENVIADO", "ANULADO"]);
  for (const actor of [destination, { branchId: 3 }, null]) assert.deepEqual(getTransferActions(transfer, actor), []);
});
test("sent transfer can be received by destination, canceled by source, or either by admin", () => {
  const sent = { ...transfer, estado: "ENVIADO" };
  assert.deepEqual(getTransferActions(sent, source), ["ANULADO"]);
  assert.deepEqual(getTransferActions(sent, destination), ["RECIBIDO"]);
  assert.deepEqual(getTransferActions(sent, admin), ["RECIBIDO", "ANULADO"]);
});
test("received and canceled transfers cannot change state", () => {
  for (const estado of ["RECIBIDO", "ANULADO"]) for (const actor of [source, destination, admin]) {
    assert.deepEqual(getTransferActions({ ...transfer, estado }, actor), []);
  }
});
test("state payload never forces receipt and leaves timestamps to the server", () => {
  assert.deepEqual(buildTransferStatePayload(transfer, "ENVIADO", source), { id: 7, estado: "ENVIADO" });
  assert.throws(() => buildTransferStatePayload(transfer, "RECIBIDO", destination));
  assert.throws(() => buildTransferStatePayload(transfer, "ENVIADO", destination));
  assert.deepEqual(buildTransferStatePayload({ ...transfer, estado: "ENVIADO" }, "RECIBIDO", destination), { id: 7, estado: "RECIBIDO" });
});
const form = { sucursalOrigenID: 1, sucursalDestinoID: 2, detalles: [{ elementoID: 4, nombre: "Product", valor: 2, stock: 5 }] };
test("creation converts table details to API quantities without client identity or dates for future transitions", () => {
  const payload = buildTransferPayload(form);
  assert.deepEqual(payload.detalles, [{ productoID: 4, cantidad: 2 }]);
  assert.equal(payload.sucursalOrigenID, 1);
  assert.equal(payload.sucursalDestinoID, 2);
  assert.ok(Number.isFinite(Date.parse(payload.fechaSolicitud)));
  for (const field of ["usuarioID", "fechaEnvio", "fechaRecepcion", "estado"]) assert.equal(field in payload, false);
});
test("creation rejects missing branches, same branch, empty lines, duplicates and invalid quantities", () => {
  for (const invalid of [
    { ...form, sucursalOrigenID: 0 }, { ...form, sucursalDestinoID: 0 },
    { ...form, sucursalDestinoID: 1 }, { ...form, detalles: [] },
    { ...form, detalles: [...form.detalles, ...form.detalles] },
    ...[0, -1, 1.5, 6, NaN].map(valor => ({ ...form, detalles: [{ ...form.detalles[0], valor }] })),
  ]) {
    assert.ok(Object.keys(validateTransfer(invalid)).length);
    assert.throws(() => buildTransferPayload(invalid));
  }
});
