import { defineConfig } from 'vitest/config'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'
import { readFileSync } from 'node:fs'

export default defineConfig(({ command, mode }) => ({
  plugins: [react(), tailwindcss()],
  server: {
    host: 'localhost', port: 5173, strictPort: true,
    https: command === 'serve' && mode !== 'test' ? {
      cert: readFileSync('../.local/localhost.pem'),
      key: readFileSync('../.local/localhost.key')
    } : undefined
  },
  test: { environment: 'jsdom', setupFiles: ['./tests/setup.js'] }
}))
