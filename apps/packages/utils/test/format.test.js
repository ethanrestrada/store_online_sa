import assert from "node:assert/strict";
import test from "node:test";
import { formatearPrecio } from "../src/index.js";

test("prices retain quetzal currency, grouping and two decimal places", () => {
  // ICU versions differ in the space between the symbol and the amount.
  assert.match(formatearPrecio(1234.5), /^Q\s?1,234\.50$/);
  assert.match(formatearPrecio(0), /^Q\s?0\.00$/);
});
