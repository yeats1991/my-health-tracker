/** 血壓量測時段：早 / 中 / 晚 */
export const BLOOD_PRESSURE_PERIODS = [
  { id: 'morning', label: '早', order: 0 },
  { id: 'noon', label: '中', order: 1 },
  { id: 'evening', label: '晚', order: 2 }
]

const byId = Object.fromEntries(BLOOD_PRESSURE_PERIODS.map((item) => [item.id, item]))

export function isBloodPressurePeriod(value) {
  return Boolean(byId[value])
}

export function periodLabel(period) {
  return byId[period]?.label ?? '—'
}

export function periodOrder(period) {
  return byId[period]?.order ?? 99
}
