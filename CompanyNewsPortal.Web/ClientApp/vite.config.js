import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import path from 'node:path'

export default defineConfig({
  plugins: [react()],
  base: '/react/',
  build: {
    outDir: path.resolve(__dirname, '../wwwroot/react'),
    emptyOutDir: true,
    manifest: true
  }
})
