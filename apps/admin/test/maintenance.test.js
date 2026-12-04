import assert from "node:assert/strict";
import test from "node:test";
import { File } from "node:buffer";
import { canMaintain, employeePayload, passwordError, promotionPayload } from "../src/utils/maintenanceWorkflow.js";

test("maintenance permissions allow catalog management and restrict users/branches to administrator", () => {
  for (const entity of ["productos", "promociones", "marcas", "clientes", "categorias"]) assert.equal(canMaintain(entity, {}), true);
  for (const entity of ["usuarios", "sucursales"]) {
    assert.equal(canMaintain(entity, {}), false); assert.equal(canMaintain(entity, { isAdministrator: true }), true);
  }
  assert.equal(canMaintain("ventas", { isAdministrator: true }), false);
  assert.equal(canMaintain("productos", null), false);
});
test("password validation rejects invalid creation/change and allows preserving existing password", () => {
  for (const value of ["", "  ", "12345", " 12345 "]) assert.ok(passwordError(value, false));
  assert.equal(passwordError("", true), ""); assert.equal(passwordError("      ", true), "");
  assert.ok(passwordError("123", true)); assert.equal(passwordError("123456", false), "");
});
const form = { nombre: "Staff", nombreUsuario: "staff", email: "staff@example.test", rolID: "2", contrasena: "" };
test("editing without a new file preserves the employee photo and never mutates form data", async () => {
  let uploads = 0;
  const payload = await employeePayload(form, { imagenUrl: "https://example.test/original.png" }, 1, async () => { uploads++; });
  assert.equal(payload.imagenUrl, "https://example.test/original.png"); assert.equal(payload.contrasena, "");
  assert.equal("sucursalID" in payload, false); assert.equal(uploads, 0);
  assert.equal("imagenUrl" in form, false);
});
test("invalid passwords and upload errors stop before a mutation can run", async () => {
  let uploads = 0, saves = 0;
  const save = async value => { const result = await employeePayload(value, { imagenUrl: "original" }, 1,
    async () => { uploads++; throw new Error("Upload failed"); }); saves++; return result; };
  const file = new File(["image"], "photo.png", { type: "image/png" });
  await assert.rejects(save({ ...form, contrasena: "123", imagen: file }));
  assert.equal(uploads, 0); assert.equal(saves, 0);
  await assert.rejects(save({ ...form, imagen: file }), /Upload failed/);
  assert.equal(uploads, 1); assert.equal(saves, 0);
});
test("promotion payload replaces the full association list and uses inclusive UTC end date", () => {
  const input = { nombre: "Offer", tipoDescuento: "PORCENTAJE", valorDescuento: "10", fechaInicio: "2026-12-04", fechaFin: "2026-12-05", detalles: [{ id: 8, elementoID: 1 }, { elementoID: 2 }] };
  const payload = promotionPayload(input);
  assert.deepEqual(payload.productos, [{ productoID: 1 }, { productoID: 2 }]);
  assert.equal(payload.fechaFin, "2026-12-05T23:59:59Z"); assert.equal(payload.valorDescuento, 10);
  assert.throws(() => promotionPayload({ ...input, detalles: [{ elementoID: 1 }, { elementoID: 1 }] }));
});
