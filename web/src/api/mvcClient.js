/**
 * 前端 → MVC 的輕量客戶端。
 * 儀表板等業務資料目前仍用 healthStore 假資料；這裡先負責登入取 JWT，以及之後接真資料時共用。
 */

const TOKEN_KEY = 'health-tracker-token'
const ACCOUNT_KEY = 'health-tracker-account'
const AUTH_FLAG = 'health-tracker-auth'

function mvcBaseUrl() {
  // 開發時走 Vite proxy：/mvc → http://127.0.0.1:5280
  return import.meta.env.VITE_MVC_BASE_URL || '/mvc'
}

export function getStoredToken() {
  return sessionStorage.getItem(TOKEN_KEY) || ''
}

export function getStoredAccount() {
  return sessionStorage.getItem(ACCOUNT_KEY) || ''
}

export function clearSession() {
  sessionStorage.removeItem(TOKEN_KEY)
  sessionStorage.removeItem(ACCOUNT_KEY)
  sessionStorage.removeItem(AUTH_FLAG)
}

export function isSignedIn() {
  return sessionStorage.getItem(AUTH_FLAG) === '1' && Boolean(getStoredToken())
}

/**
 * 呼叫 MVC 登入，取得 JWT。成功後寫入 sessionStorage。
 */
export async function loginViaMvc(account, password) {
  const response = await fetch(`${mvcBaseUrl()}/api/auth/login`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ account, password })
  })

  const payload = await response.json().catch(() => ({}))
  if (!response.ok) {
    throw new Error(payload.message || '登入失敗。請確認 MVC 已啟動（port 5280）。')
  }

  sessionStorage.setItem(TOKEN_KEY, payload.token)
  sessionStorage.setItem(ACCOUNT_KEY, payload.account)
  sessionStorage.setItem(AUTH_FLAG, '1')
  return payload
}

/**
 * 帶 Bearer 呼叫 MVC（之後接真資料時用）。目前畫面仍以假資料為主。
 */
export async function mvcFetch(path, options = {}) {
  const headers = new Headers(options.headers || {})
  const token = getStoredToken()
  if (token) {
    headers.set('Authorization', `Bearer ${token}`)
  }
  if (options.body && !(options.body instanceof FormData) && !headers.has('Content-Type')) {
    headers.set('Content-Type', 'application/json')
  }

  const response = await fetch(`${mvcBaseUrl()}${path}`, {
    ...options,
    headers
  })

  if (response.status === 401) {
    clearSession()
    throw new Error('登入已失效，請重新登入。')
  }

  return response
}
