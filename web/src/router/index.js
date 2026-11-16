import { createRouter, createWebHistory } from 'vue-router'
import { isSignedIn } from '../api/mvcClient'
import LoginView from '../views/LoginView.vue'
import DashboardView from '../views/DashboardView.vue'
import LabReportView from '../views/LabReportView.vue'
import BloodPressureView from '../views/BloodPressureView.vue'

const router = createRouter({
  // 搭配 Vite base（GitHub Pages 專案站會是 /my-health-tracker/）
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    { path: '/login', name: 'login', component: LoginView, meta: { public: true, title: '登入' } },
    { path: '/', name: 'dashboard', component: DashboardView, meta: { title: '儀表板' } },
    { path: '/reports', name: 'reports', component: LabReportView, meta: { title: '抽血報告' } },
    { path: '/blood-pressure', name: 'blood-pressure', component: BloodPressureView, meta: { title: '血壓' } }
  ]
})

router.beforeEach((to) => {
  const signedIn = isSignedIn()
  if (!to.meta.public && !signedIn) return { name: 'login' }
  if (to.name === 'login' && signedIn) return { name: 'dashboard' }
  return true
})

router.afterEach((to) => {
  document.title = `${to.meta.title || '抽血紀錄'} · 抽血紀錄`
})

export default router
