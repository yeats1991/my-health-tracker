import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'

// 本機 / 一般 CI：base = '/'
// GitHub Pages CD：設 VITE_BASE_PATH=/my-health-tracker/
export default defineConfig({
  base: process.env.VITE_BASE_PATH || '/',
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
