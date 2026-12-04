import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";
import { fileURLToPath } from "node:url";

export default defineConfig({
  envDir: fileURLToPath(new URL("../", import.meta.url)),
  plugins: [react()],
  resolve: { dedupe: ["react", "react-dom", "react-redux"] },
  server: { port: 5173, strictPort: true },
  preview: { port: 4173, strictPort: true },
});
