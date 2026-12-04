import assert from "node:assert/strict";
import { after, test } from "node:test";
import { fileURLToPath } from "node:url";
import { createServer } from "vite";

globalThis.localStorage = { getItem: () => null, setItem: () => {}, removeItem: () => {} };
const server = await createServer({ root: fileURLToPath(new URL("../", import.meta.url)),
  optimizeDeps: { noDiscovery: true, entries: [] }, server: { middlewareMode: true, watch: null, ws: false, hmr: false } });
const { store } = await server.ssrLoadModule("/src/api/store.js");
const { backupApi } = await server.ssrLoadModule("/src/api/backupApi.js");
const originalFetch = globalThis.fetch;
after(async () => { store.dispatch(backupApi.util.resetApiState()); globalThis.fetch = originalFetch; await server.close(); });
test("manual backup parses confirmed JSON success and preserves disabled/conflict errors", async () => {
  let status = 200;
  globalThis.fetch = async request => {
    assert.equal(request.method, "POST");
    assert.equal(new URL(request.url).pathname, "/api/backup/ejecutar");
    return new Response(JSON.stringify({ mensaje: status === 200 ? "Respaldo almacenado." : "Respaldo no disponible." }), {
      status, headers: { "Content-Type": "application/json" },
    });
  };
  assert.deepEqual(await store.dispatch(backupApi.endpoints.startBackup.initiate()).unwrap(), { mensaje: "Respaldo almacenado." });
  for (status of [409, 503, 500]) {
    await assert.rejects(store.dispatch(backupApi.endpoints.startBackup.initiate()).unwrap(), error =>
      error.status === status && error.data.mensaje === "Respaldo no disponible.");
  }
});
