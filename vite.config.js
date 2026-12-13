import { defineConfig, loadEnv } from 'vite'
import react from '@vitejs/plugin-react'

export default defineConfig(({ mode }) => {
  // Where `npm run dev` sends API calls. Default: a local API.
  // To develop against the live Railway API, put this in .env.local (not committed):
  //   API_PROXY_TARGET=https://royal-treatment-skincare-production.up.railway.app
  const env = loadEnv(mode, process.cwd(), '')
  const target = env.API_PROXY_TARGET || 'http://localhost:5080'

  return {
    plugins: [react()],
    server: {
      // Same-origin API calls in dev so the HTTP-only admin cookie just works.
      // Only /api/v1 — plain '/api' would also catch source files under the repo's api/ folder.
      proxy: {
        '/api/v1': { target, changeOrigin: true, secure: true },
      },
    },
  }
})
