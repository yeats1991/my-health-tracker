/**
 * 靜態展示站的帳密規則（無後端）。抽成純函式方便單元測試。
 */
export function validateStaticDemoCredentials(account, password) {
  return account === 'demo' && password === 'demo'
}
