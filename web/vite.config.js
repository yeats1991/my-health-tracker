import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'

export default defineConfig({
  plugins: [vue()],
  server: {
    host: '127.0.0.1',
    port: 5173,
    proxy: {
      // 前端 → MVC（BFF）。開發時用 /mvc 前綴轉到 5280。
      '/mvc': {
        target: 'http://127.0.0.1:5280',
        changeOrigin: true,
        rewrite: (path) => path.replace(/^\/mvc/, '')
      }
    }
  }
})
