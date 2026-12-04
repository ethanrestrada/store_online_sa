import assert from "node:assert/strict";
import { test } from "node:test";
import { readCatalogFilters, catalogSearch, changeCatalogFilters } from "../src/utils/catalogFilters.js";

test("catalog URLs preserve page, search, sort, prices and repeated brand/category filters across reloads", () => {
  const filters = readCatalogFilters(new URLSearchParams("page=3&search=gaming&min=1000&max=9000&sort=precio+desc&brand=A&brand=B&category=Audio"), "Portátiles");
  assert.equal(filters.pageNumber, 3);
  assert.deepEqual(filters.categorias, ["Portátiles", "Audio"]);
  assert.deepEqual(readCatalogFilters(catalogSearch(filters), "Portátiles"), filters);
});
test("changing any catalog filter returns to page one while pagination preserves the active filters", () => {
  const filters = readCatalogFilters(new URLSearchParams("page=3&search=gaming&brand=A"));
  for (const change of [{ orderBy: "precio asc" }, { precioMax: 9000 }, { precioMin: 1000 }, { marcas: [] }, { categorias: ["Audio"] }, { busqueda: "new" }])
    assert.equal(changeCatalogFilters(filters, change).pageNumber, 1);
  const next = changeCatalogFilters(filters, { pageNumber: 4 });
  assert.deepEqual({ ...next, pageNumber: 3 }, filters);
  const removed = changeCatalogFilters(filters, previous => ({ ...previous, marcas: previous.marcas.filter(value => value !== "A") }));
  assert.deepEqual(removed.marcas, []);
  assert.equal(removed.pageNumber, 1);
});
test("invalid URL values use safe defaults and route categories remain unique", () => {
  for (const page of ["-1", "0", "1.5", "bad", "2147483648", "214748365"]) assert.equal(readCatalogFilters(new URLSearchParams({ page })).pageNumber, 1);
  const filters = readCatalogFilters(new URLSearchParams("min=9000&max=1000&sort=invalid&category=Audio&category=Audio"), "Audio");
  assert.equal(filters.precioMin, 0); assert.equal(filters.precioMax, 10000);
  assert.equal(filters.orderBy, "nombre asc"); assert.deepEqual(filters.categorias, ["Audio"]);
});
