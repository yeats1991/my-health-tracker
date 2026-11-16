export function formatDate(iso) {
  if (!iso) return '—'
  const [y, m, d] = iso.split('-')
  return `${y}/${m}/${d}`
}

/** YYYY-MM → 2026/11 */
export function formatMonth(monthKey) {
  if (!monthKey || !/^\d{4}-\d{2}$/.test(monthKey)) return '—'
  const [y, m] = monthKey.split('-')
  return `${y}/${m}`
}

/** 從 YYYY-MM-DD 取出 YYYY-MM */
export function toMonthKey(isoDate) {
  if (!isoDate || isoDate.length < 7) return ''
  return isoDate.slice(0, 7)
}

export function formatNumber(value) {
  const n = Number(value)
  if (!Number.isFinite(n)) return '—'
  if (Number.isInteger(n)) return String(n)
  return n.toFixed(2).replace(/0+$/, '').replace(/\.$/, '')
}

export function reminderSentence(appointment) {
  if (appointment.notice !== 'reminder') return ''
  const when = appointment.daysUntilBloodDraw === 0
    ? '就是今天'
    : `還有 ${appointment.daysUntilBloodDraw} 天`
  return `請在 ${formatDate(appointment.nextBloodDrawDate)} 完成抽血（${when}）。回診看報告是 ${formatDate(appointment.nextVisitDate)}，抽血要早於回診 3 個工作日。`
}
