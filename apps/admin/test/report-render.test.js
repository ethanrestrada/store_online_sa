import assert from "node:assert/strict";
import { Buffer } from "node:buffer";
import { after, test } from "node:test";
import { fileURLToPath } from "node:url";
import { createElement } from "react";
import { renderToStaticMarkup } from "react-dom/server";
import { Provider } from "react-redux";
import { MemoryRouter } from "react-router-dom";
import { createServer } from "vite";
import { reportDateRange } from "../src/utils/reportWorkflow.js";
const storage = new Map();
globalThis.localStorage = { getItem: key => storage.get(key) ?? null, setItem: (key, value) => storage.set(key, value), removeItem: key => storage.delete(key) };
const token = administrator => storage.set("token", `e30.${Buffer.from(JSON.stringify({ sub: "1", actor_type: "employee", branch_id: "2", role: administrator ? "administrador" : "gerente", exp: Math.floor(Date.now() / 1000) + 3600 })).toString("base64url")}.signature`);
const server = await createServer({ root: fileURLToPath(new URL("../", import.meta.url)), optimizeDeps: { noDiscovery: true, entries: [] }, server: { middlewareMode: true, watch: null, ws: false, hmr: false } });
const { store } = await server.ssrLoadModule("/src/api/store.js");
const { productosApi } = await server.ssrLoadModule("/src/api/productosApi.js");
const { sucursalesApi } = await server.ssrLoadModule("/src/api/sucursalesApi.js");
const { usuariosApi } = await server.ssrLoadModule("/src/api/usuariosApi.js");
const { ReportBranchFilter } = await server.ssrLoadModule("/src/components/reports/ReportControls.jsx");
const { default: Chart } = await server.ssrLoadModule("/src/components/reports/MonthlyChart.jsx");
const { default: Monthly } = await server.ssrLoadModule("/src/components/reports/ReporteMensual.jsx");
const { default: Customers } = await server.ssrLoadModule("/src/components/reports/CustomerReports.jsx");
const { default: Dashboard } = await server.ssrLoadModule("/src/pages/Dashboard.jsx");
const { default: Summary } = await server.ssrLoadModule("/src/components/reports/DashboardSummary.jsx");
const { default: Top } = await server.ssrLoadModule("/src/components/reports/TopVendidos.jsx");
const { default: Stock } = await server.ssrLoadModule("/src/components/reports/ProductosBajoStock.jsx");
const originalFetch = globalThis.fetch;
after(async () => { for (const api of [productosApi, sucursalesApi, usuariosApi]) store.dispatch(api.util.resetApiState()); globalThis.fetch = originalFetch; await server.close(); });
const render = (component, props) => renderToStaticMarkup(createElement(Provider, { store }, createElement(MemoryRouter, null, createElement(component, props))));

test("report requests send year, dates, branch and page while omitting global scope", async () => {
  token(true);
  const paths = [];
  globalThis.fetch = async request => { paths.push(new URL(request.url)); return new Response("[]", { headers: { "Content-Type": "application/json" } }); };
  await store.dispatch(productosApi.endpoints.getReporteMensual.initiate({ anio: 2025, mes: 2, sucursalId: null })).unwrap();
  await store.dispatch(productosApi.endpoints.getComprasReporte.initiate({ fechaDesde: "2026-01-01", fechaHasta: "2026-01-31", sucursalId: 2, clienteId: 4, pageNumber: 3, pageSize: 10 })).unwrap();
  assert.equal(paths[0].searchParams.get("anio"), "2025"); assert.equal(paths[0].searchParams.has("sucursalId"), false);
  assert.equal(paths[1].pathname, "/api/reportes/compras");
  for (const [key, value] of Object.entries({ fechaDesde: "2026-01-01", fechaHasta: "2026-01-31", sucursalId: "2", clienteId: "4", pageNumber: "3" })) assert.equal(paths[1].searchParams.get(key), value);
});
test("branch controls let administrators return to all branches and hide other branches from managers", async () => {
  await store.dispatch(sucursalesApi.util.upsertQueryData("getSucursalBusqueda", {}, [{ sucursalID: 2, nombre: "Own branch" }, { sucursalID: 3, nombre: "Other branch" }]));
  token(true); let html = render(ReportBranchFilter, { value: null, onChange: () => {} });
  assert.match(html, /Todas las sucursales/); assert.match(html, /Other branch/);
  await store.dispatch(usuariosApi.util.upsertQueryData("getPerfil", undefined, { sucursal: { sucursalID: 2, nombre: "Own branch" } }));
  token(false); html = render(ReportBranchFilter, { value: 3, onChange: () => {} });
  assert.match(html, /Sucursal: Own branch/); assert.doesNotMatch(html, /Sucursal: 2|Other branch|<select/);
});
test("monthly chart and detail display the requested year and sum units across products", async () => {
  const year = new Date().getFullYear(); token(false);
  const rows = [{ productoID: 1, nombre: "One", numeroMes: 1, mes: "enero", anio: year, cantidadVendida: 3 }, { productoID: 2, nombre: "Two", numeroMes: 1, mes: "enero", anio: year, cantidadVendida: 7 }];
  await store.dispatch(productosApi.util.upsertQueryData("getReporteMensual", { anio: year, sucursalId: 2 }, rows));
  const html = render(Monthly);
  assert.match(html, /Consultar año/); assert.match(html, /Todos los meses/); assert.match(html, /enero: 10 unidades/); assert.match(html, /One/); assert.match(html, /Two/);
  assert.match(render(Chart, { rows: [], year: 2025 }), /diciembre: 0 unidades/);
});
test("customer purchase report renders persisted totals and sale links and represents failure with retry", async () => {
  token(false);
  const args = { ...reportDateRange(), sucursalId: 2, pageNumber: 1, pageSize: 10 };
  await store.dispatch(productosApi.util.upsertQueryData("getComprasReporte", args, { items: [{ ventaID: 7, serie: "VTA-2026-0007", fecha: "2026-01-31T23:59:59Z", cliente: "Saved client", sucursal: "Own branch", total: 900 }], totalPages: 1, totalCount: 1 }));
  let html = render(Customers, { kind: "purchases" });
  assert.match(html, /href="\/ventas\/7"/); assert.match(html, /Saved client/); assert.match(html, /900\.00/); assert.match(html, /disabled="">Siguiente/);
  globalThis.fetch = async () => new Response("{}", { status: 500, headers: { "Content-Type": "application/json" } });
  await store.dispatch(productosApi.endpoints.getComprasReporte.initiate(args, { forceRefetch: true }));
  html = render(Customers, { kind: "purchases" }); assert.match(html, /Reintentar/); assert.doesNotMatch(html, /Saved client/);
});

test("dashboard shares one branch selector, groups reports and calculates annual summary from all monthly rows", async () => {
  token(true);
  const year = new Date().getFullYear();
  await store.dispatch(productosApi.util.upsertQueryData("getReporteMensual", { anio: year, sucursalId: null }, [
    { productoID: 1, nombre: "One", numeroMes: 1, mes: "enero", anio: year, cantidadVendida: 3 },
    { productoID: 1, nombre: "One", numeroMes: 2, mes: "febrero", anio: year, cantidadVendida: 7 },
    { productoID: 2, nombre: "Two", numeroMes: 2, mes: "febrero", anio: year, cantidadVendida: 2 },
  ]));
  await store.dispatch(productosApi.util.upsertQueryData("getBajoStock", null, []));
  const html = render(Dashboard);
  assert.equal((html.match(/Todas las sucursales/g) ?? []).length, 1);
  assert.equal((html.match(/role="tab"/g) ?? []).length, 3);
  assert.match(html, /id="dashboard-tab-rendimiento"[^>]*aria-selected="true"/);
  assert.match(html, /id="dashboard-tab-productos"[^>]*aria-selected="false"/);
  assert.match(html, /id="dashboard-tab-clientes"[^>]*aria-selected="false"/);
  const performance = html.slice(html.indexOf('<section class="dashboard-panel"'), html.indexOf('id="dashboard-panel-productos"'));
  assert.match(performance, /Año del resumen de ventas/);
  assert.match(performance, /dashboard-summary/);
  assert.match(performance, /Ventas mensuales por producto/);
  assert.doesNotMatch(performance, /hidden=""/);
  assert.match(html, /id="dashboard-panel-productos"[^>]*hidden=""/);
  assert.match(html, /id="dashboard-panel-clientes"[^>]*hidden=""/);
  assert.match(html, /Evolución de ventas/); assert.match(html, /Demanda y disponibilidad/); assert.match(html, /Actividad comercial/);
  assert.match(html, /Unidades vendidas<\/p><strong>12<\/strong>/);
  assert.match(html, /Productos vendidos<\/p><strong>2<\/strong>/);
  assert.match(html, /Mes con más ventas<\/p><strong>febrero<\/strong>/);
  assert.match(html, /hasta 20 resultados/);
  assert.match(html, /<details/); assert.match(html, /href="\/pedidos"/);
});

test("product charts limit visible rankings, retain full tables and display zero stock explicitly", async () => {
  token(false);
  const products = Array.from({ length: 12 }, (_, index) => ({ productoID: index + 1, nombre: `Product ${index + 1}`, cantidadVendida: 12 - index, marca: "Brand", categoria: "Category", sucursalID: 2 }));
  await store.dispatch(productosApi.util.upsertQueryData("getTopVendidos", 2, products));
  const top = render(Top);
  assert.equal((top.match(/class="ranking-chart-label"/g) ?? []).length, 10);
  assert.match(top, /12 resultados/); assert.match(top, /Product 12/);
  await store.dispatch(productosApi.util.upsertQueryData("getBajoStock", 2, [{ ...products[0], stock: 0 }, { ...products[1], stock: 9 }]));
  const stock = render(Stock);
  assert.match(stock, /width:0%/); assert.match(stock, /width:90%/); assert.match(stock, /0 <small>unidades/);
  assert.match(stock, /Sucursal #2/); assert.doesNotMatch(stock, /NaN|Infinity/);
});

test("summary distinguishes empty results from failed requests", async () => {
  token(false);
  const scope = { year: 2024, sucursalId: 2 };
  await store.dispatch(productosApi.util.upsertQueryData("getReporteMensual", { anio: 2024, sucursalId: 2 }, []));
  let html = render(Summary, { scope });
  assert.match(html, /Unidades vendidas<\/p><strong>0<\/strong>/); assert.match(html, /Sin ventas/);
  globalThis.fetch = async () => new Response("{}", { status: 500, headers: { "Content-Type": "application/json" } });
  await store.dispatch(productosApi.endpoints.getReporteMensual.initiate({ anio: 2024, sucursalId: 2 }, { forceRefetch: true }));
  html = render(Summary, { scope });
  assert.match(html, /No disponible/); assert.match(html, /Reintentar/);
  assert.doesNotMatch(html, /Unidades vendidas<\/p><strong>0<\/strong>/);
});
