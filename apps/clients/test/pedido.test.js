import assert from "node:assert/strict";
import test from "node:test";
import { buildPedidoRequest } from "../src/utils/pedido.js";

const cart = [{ productoID: 1, cantidad: 2, precio: 0.01, clienteID: 999 }];
function storage() {
  const data = new Map();
  return { getItem: k => data.get(k) ?? null, setItem: (k, v) => data.set(k, v) };
}
test("order payload sends only branch, request key and product quantities", () => {
  assert.deepEqual(buildPedidoRequest(cart, 1, 42, storage(), () => "key"), {
    solicitudID: "key", sucursalID: 1, detalles: [{ productoID: 1, cantidad: 2 }],
  });
});
test("failed submissions reuse their key across reloads; changed contents and customers use new keys", () => {
  const saved = storage(); let counter = 0;
  const create = (products = cart, branch = 1, customer = 42) => buildPedidoRequest(products, branch, customer, saved, () => String(++counter));
  assert.equal(create().solicitudID, "1");
  assert.equal(create().solicitudID, "1");
  assert.equal(create([{ ...cart[0], precio: 200 }]).solicitudID, "1");
  assert.equal(create([{ ...cart[0], cantidad: 3 }]).solicitudID, "2");
  assert.equal(create(cart, 2).solicitudID, "3");
  assert.equal(create(cart, 2, 99).solicitudID, "4");
});
test("checkout rejects absent branch, empty carts, repeated products and nonpositive or fractional quantities", () => {
  for (const products of [[], [...cart, ...cart], ...[0, -1, 1.5, NaN].map(cantidad => [{ ...cart[0], cantidad }])]) {
    assert.throws(() => buildPedidoRequest(products, 1, 42, storage()));
  }
  assert.throws(() => buildPedidoRequest(cart, undefined, 42, storage()));
  assert.throws(() => buildPedidoRequest(cart, 1, null, storage()));
});
