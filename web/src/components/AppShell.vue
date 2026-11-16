<script setup>
import { computed } from 'vue'
import { useRouter } from 'vue-router'
import { healthState } from '../state/healthStore'
import { describeAppointment } from '../domain/schedule'
import { reminderSentence } from '../domain/format'

const router = useRouter()
const reminder = computed(() => reminderSentence(describeAppointment(healthState.today, healthState.nextVisitDate)))

function logout() {
  sessionStorage.removeItem('health-tracker-auth')
  router.push({ name: 'login' })
}
</script>

<template>
  <div class="app">
    <header class="topbar">
      <p class="brand">抽血紀錄</p>
      <nav>
        <RouterLink to="/">儀表板</RouterLink>
        <RouterLink to="/reports">抽血報告</RouterLink>
        <RouterLink to="/blood-pressure">血壓</RouterLink>
        <button type="button" class="text-button" @click="logout">登出</button>
      </nav>
    </header>
    <div v-if="reminder" class="ticker" role="status">
      <p>{{ reminder }}</p>
    </div>
    <main>
      <slot />
    </main>
    <footer>
      展示模式：數字寫在這個瀏覽器裡，重新整理會還原。照片不會被辨識，LINE 尚未接上。
    </footer>
  </div>
</template>
