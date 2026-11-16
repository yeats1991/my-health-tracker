/**
 * 日期與工作日規則。
 * 要與 api/Infrastructure/BusinessDayCalendar.cs、SchedulingRules.cs 一致：
 * 抽血日是回診日往前 3 個工作日（不含回診當天，跳過週六日），
 * 提醒從抽血日前 7 個日曆日開始，含抽血日當天。
 * 國定假日兩邊都還沒算。
 */

export const BLOOD_DRAW_LEAD_BUSINESS_DAYS = 3
export const REMINDER_LEAD_DAYS = 7

export function toDateOnly(date) {
  const y = date.getFullYear()
  const m = String(date.getMonth() + 1).padStart(2, '0')
  const d = String(date.getDate()).padStart(2, '0')
  return `${y}-${m}-${d}`
}

export function parseDateOnly(iso) {
  const [y, m, d] = iso.split('-').map(Number)
  return new Date(y, m - 1, d)
}

export function addDays(iso, days) {
  const date = parseDateOnly(iso)
  date.setDate(date.getDate() + days)
  return toDateOnly(date)
}

/** 月底截斷，對齊 .NET 的 DateOnly.AddMonths，避免 3/31 加一個月變成 5 月。 */
export function addMonths(iso, months) {
  const date = parseDateOnly(iso)
  const day = date.getDate()
  const target = new Date(date.getFullYear(), date.getMonth() + months, 1)
  const last = new Date(target.getFullYear(), target.getMonth() + 1, 0).getDate()
  target.setDate(Math.min(day, last))
  return toDateOnly(target)
}

export function addYears(iso, years) {
  return addMonths(iso, years * 12)
}

export function isWeekend(iso) {
  const day = parseDateOnly(iso).getDay()
  return day === 0 || day === 6
}

export function subtractBusinessDays(iso, count) {
  let cursor = iso
  let left = count
  while (left > 0) {
    cursor = addDays(cursor, -1)
    if (!isWeekend(cursor)) left -= 1
  }
  return cursor
}

export function addBusinessDays(iso, count) {
  let cursor = iso
  let left = count
  while (left > 0) {
    cursor = addDays(cursor, 1)
    if (!isWeekend(cursor)) left -= 1
  }
  return cursor
}

/** 讓「今天」落在提醒區間：抽血日約在四天後，回診再晚三個工作日。 */
export function demoVisitDate(todayIso) {
  let draw = addDays(todayIso, 4)
  while (isWeekend(draw)) draw = addDays(draw, 1)
  return addBusinessDays(draw, BLOOD_DRAW_LEAD_BUSINESS_DAYS)
}

export function describeAppointment(todayIso, visitIso) {
  if (!visitIso) {
    return {
      nextVisitDate: null,
      nextBloodDrawDate: null,
      notice: 'noVisit',
      daysUntilBloodDraw: null
    }
  }

  const draw = subtractBusinessDays(visitIso, BLOOD_DRAW_LEAD_BUSINESS_DAYS)
  if (todayIso > draw) {
    return {
      nextVisitDate: visitIso,
      nextBloodDrawDate: draw,
      notice: 'bloodDrawPassed',
      daysUntilBloodDraw: null
    }
  }

  const start = addDays(draw, -REMINDER_LEAD_DAYS)
  const daysUntilBloodDraw = Math.round((parseDateOnly(draw) - parseDateOnly(todayIso)) / 86400000)
  return {
    nextVisitDate: visitIso,
    nextBloodDrawDate: draw,
    notice: todayIso >= start ? 'reminder' : 'waiting',
    daysUntilBloodDraw
  }
}

export function rangeStart(todayIso, range) {
  if (range === '3m') return addMonths(todayIso, -3)
  if (range === '6m') return addMonths(todayIso, -6)
  return addYears(todayIso, -1)
}

export function labDates(todayIso) {
  const dates = []
  for (let i = 4; i >= 0; i -= 1) dates.push(addMonths(todayIso, -3 * i))
  return dates
}

export function bloodPressureDates(todayIso) {
  const today = parseDateOnly(todayIso)
  const dates = []
  for (let i = 11; i >= 0; i -= 1) {
    dates.push(toDateOnly(new Date(today.getFullYear(), today.getMonth() - i, 1)))
  }
  return dates
}

export function inRange(iso, start, end) {
  return iso >= start && iso <= end
}
