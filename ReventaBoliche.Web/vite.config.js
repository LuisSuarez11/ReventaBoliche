import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

// La interfaz llama a /api; Vite lo reenvía a la Web API (evita problemas de CORS en desarrollo).
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: { '/api': { target: 'http://localhost:5273', changeOrigin: true } },
  },
});
