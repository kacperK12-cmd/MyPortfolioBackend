import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      // Alles wat met /api begint, stuurt Vite door naar de ASP.NET-API.
      '/api': 'http://localhost:5145',
    },
  },
})