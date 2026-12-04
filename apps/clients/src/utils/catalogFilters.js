export const catalogOrders = ["nombre asc", "nombre desc", "precio asc", "precio desc", "recientes asc", "recientes desc"];
export function readCatalogFilters(params, category = null) {
  const number = (key, fallback, min, max) => {
    const raw = params.get(key);
    const value = raw === null || raw.trim() === "" ? NaN : Number(raw);
    return Number.isSafeInteger(value) && value >= min && value <= max ? value : fallback;
  };
  const min = number("min", 0, 0, 9000);
  const max = number("max", 10000, 1000, 10000);
  const unique = values => [...new Set(values.filter(Boolean))];
  return { precioMin: max - min >= 1000 ? min : 0, precioMax: max - min >= 1000 ? max : 10000,
    pageNumber: number("page", 1, 1, 214748364), pageSize: 10,
    orderBy: catalogOrders.includes(params.get("sort")) ? params.get("sort") : "nombre asc",
    busqueda: params.get("search") || null,
    categorias: unique([category, ...params.getAll("category")]).length ? unique([category, ...params.getAll("category")]) : null,
    marcas: params.getAll("brand").length ? unique(params.getAll("brand")) : null };
}
export function catalogSearch(filters) {
  const params = new URLSearchParams();
  if (filters.busqueda) params.set("search", filters.busqueda);
  if (filters.pageNumber > 1) params.set("page", filters.pageNumber);
  if (filters.precioMin !== 0) params.set("min", filters.precioMin);
  if (filters.precioMax !== 10000) params.set("max", filters.precioMax);
  if (filters.orderBy !== "nombre asc") params.set("sort", filters.orderBy);
  filters.categorias?.forEach(value => params.append("category", value));
  filters.marcas?.forEach(value => params.append("brand", value));
  return params;
}
export function changeCatalogFilters(current, change) {
  const next = typeof change === "function" ? change(current) : { ...current, ...change };
  const { pageNumber: beforePage, ...before } = current;
  const { pageNumber: afterPage, ...after } = next;
  return { ...next, pageNumber: JSON.stringify(before) === JSON.stringify(after) ? (afterPage ?? beforePage) : 1 };
}
