/**
 * 前端 → MVC 的輕量客戶端。
 * 儀表板等業務資料目前仍用 healthStore 假資料；這裡先負責登入取 JWT，以及之後接真資料時共用。
 *
 * GitHub Pages 靜態展示：建置時設 VITE_STATIC_DEMO=true，登入改走本機假 token，不呼叫 MVC。
 */

import { validateStaticDemoCredentials } from '../domain/staticDemoAuth'

const TOKEN_KEY = 'health-tracker-token'
const ACCOUNT_KEY = 'health-tracker-account'
const AUTH_FLAG = 'health-tracker-auth'
const STATIC_DEMO_TOKEN = 'static-demo-token'

function mvcBaseUrl() {
  // 開發時走 Vite proxy：/mvc → http://127.0.0.1:5280
  return import.meta.env.VITE_MVC_BASE_URL || '/mvc'
}

/** GitHub Pages／靜態建置：不依賴後端。 */
export function isStaticDemo() {
  return import.meta.env.VITE_STATIC_DEMO === 'true'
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

function storeSession(token, account) {
  sessionStorage.setItem(TOKEN_KEY, token)
  sessionStorage.setItem(ACCOUNT_KEY, account)
  sessionStorage.setItem(AUTH_FLAG, '1')
}

/**
 * 靜態展示登入：只接受 demo / demo，寫入假 token。
 */
function loginStaticDemo(account, password) {
  if (validateStaticDemoCredentials(account, password)) {
    storeSession(STATIC_DEMO_TOKEN, 'demo')
    return { token: STATIC_DEMO_TOKEN, account: 'demo', expiresAtUtc: null }
  }
  throw new Error('帳號或密碼錯誤。展示站請使用 demo / demo。')
}

/**
 * 登入。靜態展示模式不打網路；本機開發仍呼叫 MVC 取得 JWT。
 */
export async function loginViaMvc(account, password) {
  if (isStaticDemo()) {
    return loginStaticDemo(account, password)
  }

  const response = await fetch(`${mvcBaseUrl()}/api/auth/login`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ account, password })
  })

  const payload = await response.json().catch(() => ({}))
  if (!response.ok) {
    throw new Error(payload.message || '登入失敗。請確認 MVC 已啟動（port 5280）。')
  }

  storeSession(payload.token, payload.account)
  return payload
}

/**
 * 帶 Bearer 呼叫 MVC（之後接真資料時用）。目前畫面仍以假資料為主。
 * 靜態展示模式沒有後端，直接拒絕。
 */
export async function mvcFetch(path, options = {}) {
  if (isStaticDemo()) {
    throw new Error('靜態展示站未連接 MVC／API。')
  }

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
