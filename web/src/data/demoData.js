import { bloodPressureDates, demoVisitDate, labDates, toDateOnly } from '../domain/schedule'

/**
 * 展示用假資料。重新整理就回到這裡，不會寫進 MSSQL。
 * 數字與 api/Infrastructure/DemoDataSeeder.cs 相同，之後前端改打 API 時可以對照。
 * 性別、電話是版面用的假值。尿酸最新一筆是 9，用來示範超出範圍。
 */
const LAB_ITEMS = [
  { code: 'UA', name: '尿酸', unit: 'mg/dL', normalMin: 4, normalMax: 7, values: [6.1, 6.6, 7.3, 7.8, 9] },
  { code: 'GLU', name: '空腹血糖', unit: 'mg/dL', normalMin: 70, normalMax: 99, values: [91, 96, 103, 99, 108] },
  { code: 'TC', name: '總膽固醇', unit: 'mg/dL', normalMin: 130, normalMax: 200, values: [176, 188, 205, 194, 182] },
  { code: 'TG', name: '三酸甘油酯', unit: 'mg/dL', normalMin: 30, normalMax: 150, values: [118, 146, 172, 155, 132] },
  { code: 'HDL', name: '高密度膽固醇', unit: 'mg/dL', normalMin: 40, normalMax: 90, values: [52, 49, 45, 47, 50] },
  { code: 'LDL', name: '低密度膽固醇', unit: 'mg/dL', normalMin: 70, normalMax: 130, values: [109, 121, 138, 126, 114] },
  { code: 'AST', name: 'GOT', unit: 'U/L', normalMin: 10, normalMax: 40, values: [21, 24, 29, 27, 33] },
  { code: 'ALT', name: 'GPT', unit: 'U/L', normalMin: 10, normalMax: 40, values: [24, 31, 42, 39, 35] },
  { code: 'CRE', name: '肌酸酐', unit: 'mg/dL', normalMin: 0.7, normalMax: 1.3, values: [0.9, 0.96, 1.02, 0.98, 1.08] },
  { code: 'HB', name: '血紅素', unit: 'g/dL', normalMin: 13, normalMax: 17.5, values: [15.1, 14.8, 14.6, 15, 14.7] }
]

const SYSTOLIC = [122, 128, 134, 126, 130, 138, 124, 132, 129, 141, 136, 133]
const DIASTOLIC = [76, 80, 84, 78, 82, 88, 77, 83, 81, 90, 86, 84]

export const bloodPressureReference = {
  systolicMin: 90,
  systolicMax: 120,
  diastolicMin: 60,
  diastolicMax: 80
}

export function createInitialState(now = new Date()) {
  const today = toDateOnly(now)
  const dates = labDates(today)
  const labResults = []
  let nextLabResultId = 1

  const labItems = LAB_ITEMS.map(({ values, ...item }) => {
    values.forEach((value, index) => {
      labResults.push({
        id: nextLabResultId++,
        itemCode: item.code,
        measuredOn: dates[index],
        value
      })
    })
    return item
  })

  const bpPeriods = ['morning', 'noon', 'evening']
  const bpDates = bloodPressureDates(today)
  const bloodPressures = bpDates.map((measuredOn, index) => ({
    id: index + 1,
    measuredOn,
    period: bpPeriods[index % bpPeriods.length],
    systolic: SYSTOLIC[index],
    diastolic: DIASTOLIC[index]
  }))

  return {
    today,
    profile: {
      name: 'Weis',
      gender: '男',
      phone: '0900-000-000'
    },
    nextVisitDate: demoVisitDate(today),
    range: '1y',
    labItems,
    labResults,
    bloodPressures,
    reportImages: [],
    nextLabResultId,
    nextBloodPressureId: bloodPressures.length + 1,
    nextImageId: 1
  }
}
