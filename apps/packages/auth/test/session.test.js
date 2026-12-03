import assert from "node:assert/strict";
import test from "node:test";
import { clearSession, getCustomerId, getToken, hasValidSession } from "../src/index.js";

function storageFor(token) {
  const values = new Map([["user", "{}"], ["cart", "[]"]]);
  if (token) values.set("token", token);
  return {
    getItem: (key) => values.get(key) ?? null,
    removeItem: (key) => values.delete(key),
  };
}

function tokenFor(payload) {
  return `e30.${Buffer.from(JSON.stringify(payload)).toString("base64url")}.signature`;
}

test("a current session retains its token and user", () => {
  const token = tokenFor({ exp: 200 });
  const storage = storageFor(token);
  assert.equal(hasValidSession(storage, 100), true);
  assert.equal(getToken(storage), token);
  assert.equal(storage.getItem("user"), "{}");
});

for (const [name, token] of [
  ["expired", tokenFor({ exp: 50 })],
  ["malformed", "invalid"],
  ["missing", null],
]) {
  test(`${name} session clears credentials and preserves the cart`, () => {
    const storage = storageFor(token);
    assert.equal(hasValidSession(storage, 100), false);
    assert.equal(getToken(storage), null);
    assert.equal(storage.getItem("user"), null);
    assert.equal(storage.getItem("cart"), "[]");
  });
}

test("clearSession preserves other application storage", () => {
  const storage = storageFor(tokenFor({ exp: 200 }));
  clearSession(storage);
  assert.equal(storage.getItem("cart"), "[]");
  assert.equal(storage.getItem("user"), null);
  assert.equal(getToken(storage), null);
});

test("storefront identity comes from the customer token rather than the cached user", () => {
  const storage = storageFor(tokenFor({ exp: 200, sub: "42", actor_type: "customer" }));
  assert.equal(getCustomerId(storage, 100), 42);
  assert.equal(storage.getItem("user"), "{}");
});

for (const [name, payload] of [
  ["administrator", { exp: 200, sub: "1", actor_type: "employee", role: "administrador" }],
  ["manager", { exp: 200, sub: "2", actor_type: "employee", role: "gerente" }],
  ["legacy", { exp: 200, sub: "1" }],
  ["missing expiration", { sub: "1", actor_type: "customer" }],
  ["expired", { exp: 100, sub: "1", actor_type: "customer" }],
  ["invalid ID", { exp: 200, sub: "invalid", actor_type: "customer" }],
  ["missing ID", { exp: 200, actor_type: "customer" }],
]) {
  test(`${name} cannot be used as a storefront customer session`, () => {
    const storage = storageFor(tokenFor(payload));
    assert.equal(getCustomerId(storage, 100), null);
    assert.equal(getToken(storage), null);
    assert.equal(storage.getItem("user"), null);
    assert.equal(storage.getItem("cart"), "[]");
  });
}
