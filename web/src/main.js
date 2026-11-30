import { createApp } from 'vue'
import {
  Chart as ChartJS,
  CategoryScale,
  LinearScale,
  PointElement,
  LineElement,
  Tooltip,
  Legend
} from 'chart.js'
import App from './App.vue'
import router from './router'
import './assets/main.css'

ChartJS.register(CategoryScale, LinearScale, PointElement, LineElement, Tooltip, Legend)

if (import.meta.env.PROD && 'serviceWorker' in navigator) {
  // BASE_URL 在 GitHub Pages 專案站會是 /my-health-tracker/
  const swUrl = `${import.meta.env.BASE_URL}sw.js`
  navigator.serviceWorker.register(swUrl)
}

createApp(App).use(router).mount('#app')
