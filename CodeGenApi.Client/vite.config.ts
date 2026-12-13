import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

// React uygulaması 5173 portunda çalışır. /api ve /swagger istekleri
// CodeGenApi'ye (http://localhost:5151) yönlendirilir; bu yüzden CORS ayarı gerekmez.
const apiTarget = "http://localhost:5151";

export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    strictPort: true,
    proxy: {
      "/api": apiTarget,
      "/swagger": apiTarget
    }
  },
  preview: {
    port: 5173,
    proxy: {
      "/api": apiTarget,
      "/swagger": apiTarget
    }
  }
});
