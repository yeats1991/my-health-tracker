<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { loginViaMvc } from '../api/mvcClient'

const router = useRouter()
const account = ref('demo')
const password = ref('demo')
const error = ref('')
const loading = ref(false)

async function submit() {
  error.value = ''
  loading.value = true
  try {
    // 正式鏈：前端 → MVC 取 JWT。儀表板資料仍用前端假資料。
    await loginViaMvc(account.value, password.value)
    router.push({ name: 'dashboard' })
  } catch (err) {
    error.value = err instanceof Error ? err.message : '登入失敗。'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div class="login-screen">
    <form class="login-card" @submit.prevent="submit">
      <p class="eyebrow">展示用</p>
      <h1>抽血紀錄</h1>
      <p class="lead">每三個月的抽血數值、下一次抽血日，以及血壓，先集中在這一頁。</p>
      <label>
        帳號
        <input v-model="account" autocomplete="username" :disabled="loading" />
      </label>
      <label>
        密碼
        <input v-model="password" type="password" autocomplete="current-password" :disabled="loading" />
      </label>
      <p v-if="error" class="form-error">{{ error }}</p>
      <button type="submit" :disabled="loading">{{ loading ? '登入中…' : '進入儀表板' }}</button>
      <p class="hint">
        帳號與密碼都是 demo。登入會呼叫 MVC 取得 JWT；畫面資料目前仍用前端假資料。
      </p>
    </form>
  </div>
</template>
