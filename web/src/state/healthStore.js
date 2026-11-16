import { reactive } from 'vue'
import { bloodPressureReference, createInitialState } from '../data/demoData'
import { isBloodPressurePeriod } from '../domain/bloodPressurePeriod'

/**
 * 全站共用的一份響應式資料。
 * 展示階段仍用前端假資料（demoData）：總表改數字、血壓新增，儀表板會立刻跟著變；重新整理就還原。
 * 登入已改打 MVC 取 JWT；之後若要接真資料，改由此處改呼叫 mvcClient 即可。
 */
export const healthState = reactive(createInitialState())

export function setRange(range) {
  if (range === '3m' || range === '6m' || range === '1y') {
    healthState.range = range
  }
}

export function setNextVisitDate(iso) {
  healthState.nextVisitDate = iso || null
}

export function updateLabResult(id, value) {
  const result = healthState.labResults.find((item) => item.id === id)
  if (!result) return '找不到這筆檢驗。'
  if (!Number.isFinite(value) || value < 0) return '請輸入 0 以上的數字。'
  result.value = value
  return ''
}

export function addBloodPressure(draft) {
  const error = validatePressure(
    draft.measuredOn,
    Number(draft.systolic),
    Number(draft.diastolic),
    draft.period
  )
  if (error) return error
  healthState.bloodPressures.push({
    id: healthState.nextBloodPressureId++,
    measuredOn: draft.measuredOn,
    period: draft.period,
    systolic: Number(draft.systolic),
    diastolic: Number(draft.diastolic)
  })
  return ''
}

export function updateBloodPressure(id, patch) {
  const record = healthState.bloodPressures.find((item) => item.id === id)
  if (!record) return '找不到這筆血壓。'
  const measuredOn = patch.measuredOn ?? record.measuredOn
  const period = patch.period ?? record.period
  const systolic = patch.systolic ?? record.systolic
  const diastolic = patch.diastolic ?? record.diastolic
  const error = validatePressure(measuredOn, Number(systolic), Number(diastolic), period)
  if (error) return error
  record.measuredOn = measuredOn
  record.period = period
  record.systolic = Number(systolic)
  record.diastolic = Number(diastolic)
  return ''
}

export function removeBloodPressure(id) {
  const index = healthState.bloodPressures.findIndex((item) => item.id === id)
  if (index >= 0) healthState.bloodPressures.splice(index, 1)
}

/**
 * 依「報告月份」上傳照片。
 * - 該月已有照片／檢驗值：整月蓋掉再寫入新照片（數值清空，等手改或之後 OCR）。
 * - 該月原本沒有：總表會多一欄。
 */
export function upsertLabReportMonth({ month, name, url }) {
  if (!/^\d{4}-\d{2}$/.test(month || '')) {
    return '請選擇報告月份。'
  }
  if (!url) return '請選擇照片。'

  // 蓋掉同月舊照片
  for (let i = healthState.reportImages.length - 1; i >= 0; i -= 1) {
    if (healthState.reportImages[i].reportMonth === month) {
      healthState.reportImages.splice(i, 1)
    }
  }

  // 蓋掉同月舊檢驗值
  for (let i = healthState.labResults.length - 1; i >= 0; i -= 1) {
    if (String(healthState.labResults[i].measuredOn).slice(0, 7) === month) {
      healthState.labResults.splice(i, 1)
    }
  }

  healthState.reportImages.unshift({
    id: healthState.nextImageId++,
    reportMonth: month,
    name,
    url,
    uploadedAt: new Date().toLocaleString('zh-TW', { hour12: false })
  })

  return ''
}

/** 在指定月份寫入／更新某個檢驗項目；沒有該月欄位時會新建（日期用該月 1 日）。 */
export function setLabResultForMonth(itemCode, month, value) {
  if (!/^\d{4}-\d{2}$/.test(month || '')) return '月份不正確。'
  if (!Number.isFinite(value) || value < 0) return '請輸入 0 以上的數字。'

  const existing = healthState.labResults.find(
    (result) => result.itemCode === itemCode && String(result.measuredOn).slice(0, 7) === month
  )
  if (existing) {
    existing.value = value
    return ''
  }

  healthState.labResults.push({
    id: healthState.nextLabResultId++,
    itemCode,
    measuredOn: `${month}-01`,
    value
  })
  return ''
}

export function isOutOfRange(value, min, max) {
  return value < min || value > max
}

export function pressureOutOfRange(record) {
  const ref = bloodPressureReference
  return {
    systolic: record.systolic < ref.systolicMin || record.systolic > ref.systolicMax,
    diastolic: record.diastolic < ref.diastolicMin || record.diastolic > ref.diastolicMax
  }
}

function validatePressure(measuredOn, systolic, diastolic, period) {
  if (!measuredOn) return '請輸入量測日期。'
  if (!isBloodPressurePeriod(period)) return '請選擇早、中、晚。'
  if (!Number.isInteger(systolic) || !Number.isInteger(diastolic)) return '血壓請輸入整數。'
  if (systolic < 50 || systolic > 260 || diastolic < 30 || diastolic > 180) {
    return '收縮壓要在 50–260，舒張壓要在 30–180。'
  }
  if (systolic <= diastolic) return '收縮壓要大於舒張壓。'
  return ''
}
