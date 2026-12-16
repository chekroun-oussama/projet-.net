import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

export default defineConfig({
  plugins: [react()],
  server: {
    // Les appels à /api sont envoyés au backend .NET
    proxy: {
      '/api': {
        target: 'http://localhost:5106',
        rewrite: (path) => path.replace(/^\/api/, ''),
      },
    },
  },
})
