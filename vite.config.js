import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

export default defineConfig({
  plugins: [react()],
  server: {
    // Same-origin API calls in dev so the HTTP-only admin cookie just works
    proxy: {
      '/api': 'http://localhost:5080',
    },
  },
})
