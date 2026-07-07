import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import path from 'path'

export default defineConfig({
  plugins: [react()],
  resolve: {
    alias: {
      '@': path.resolve(__dirname, './src'),
      '@neura-graph/shared': path.resolve(__dirname, '../../packages/shared/src'),
      '@neura-graph/ui': path.resolve(__dirname, '../../packages/ui/src'),
      '@neura-graph/hooks': path.resolve(__dirname, '../../packages/hooks/src'),
      '@neura-graph/sync': path.resolve(__dirname, '../../packages/sync/src'),
      '@neura-graph/encryption': path.resolve(__dirname, '../../packages/encryption/src'),
    },
  },
  server: {
    port: 3000,
    proxy: {
      '/api': {
        target: 'http://localhost:5000',
        changeOrigin: true,
      },
      '/hub': {
        target: 'ws://localhost:5000',
        ws: true,
      },
    },
  },
  build: {
    target: 'ES2020',
    sourcemap: true,
    rollupOptions: {
      output: {
        manualChunks: {
          'graph-lib': ['cytoscape', 'reactflow'],
          'editor-lib': ['monaco-editor', '@tiptap/react'],
          'query': ['@tanstack/react-query'],
        },
      },
    },
  },
})
