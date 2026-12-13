import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

export default defineConfig({
  plugins: [react()],
  server: {
    // Same-origin API calls in dev so the HTTP-only admin cookie just works
    proxy: {
      // Only API calls. Not plain '/api': that would also catch source files under the repo's api/ folder.
      '/api/v1': 'http://localhost:5080',
    },
  },
})
