import { defineConfig } from "vitest/config";
import react from "@vitejs/plugin-react";

const proxy = {
  "/api": {
    target: process.env.API_TARGET ?? "http://localhost:5123",
    rewrite: (path: string) => path.slice(4),
  },
};
export default defineConfig({
  plugins: [react()],
  server: { proxy },
  preview: { proxy },
  test: { environment: "jsdom", setupFiles: ["./src/test/setup.ts"] },
});
