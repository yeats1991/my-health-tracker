<script setup>
import { computed, ref } from 'vue'
import AppShell from '../components/AppShell.vue'
import DateMonthField from '../components/DateMonthField.vue'
import MonthPhotosModal from '../components/MonthPhotosModal.vue'
import {
  healthState,
  isOutOfRange,
  setLabResultForMonth,
  upsertLabReportMonth
} from '../state/healthStore'
import { formatMonth, formatNumber, toMonthKey } from '../domain/format'

const message = ref('')
const reportMonth = ref(healthState.today.slice(0, 7))
const selectedMonth = ref('')

/** 總表欄位 = 已有檢驗值的月份 ∪ 已上傳照片的月份（新上傳沒數值也會多一欄） */
const months = computed(() => {
  const keys = new Set()
  healthState.labResults.forEach((result) => {
    const key = toMonthKey(result.measuredOn)
    if (key) keys.add(key)
  })
  healthState.reportImages.forEach((image) => {
    if (image.reportMonth) keys.add(image.reportMonth)
  })
  return [...keys].sort()
})

const selectedPhotos = computed(() => {
  if (!selectedMonth.value) return []
  return healthState.reportImages.filter((image) => image.reportMonth === selectedMonth.value)
})

function resultAt(code, month) {
  return healthState.labResults.find(
    (result) => result.itemCode === code && toMonthKey(result.measuredOn) === month
  )
}

function openMonthModal(month) {
  selectedMonth.value = month
}

function closeMonthModal() {
  selectedMonth.value = ''
}

function onValue(code, month, event) {
  const next = Number(event.target.value)
  const error = setLabResultForMonth(code, month, next)
  if (error) {
    const current = resultAt(code, month)
    event.target.value = current?.value ?? ''
    message.value = error
    return
  }
  message.value = '已改在這個瀏覽器裡。回到儀表板會看到新的點。'
}

function onFiles(event) {
  const file = event.target.files?.[0]
  if (!file) return
  if (!reportMonth.value) {
    message.value = '請先選擇報告月份。'
    event.target.value = ''
    return
  }

  const month = reportMonth.value
  const existedBefore = monthAlreadyPresent(month)
  const reader = new FileReader()
  reader.onload = () => {
    const error = upsertLabReportMonth({
      month,
      name: file.name,
      url: String(reader.result)
    })
    if (error) {
      message.value = error
      return
    }
    selectedMonth.value = month
    message.value = existedBefore
      ? `已覆蓋 ${formatMonth(month)} 的照片與該月數值（數值已清空，請手改總表）。`
      : `已新增 ${formatMonth(month)} 一欄。展示版不會讀照片數字，請直接改下方總表。`
  }
  reader.readAsDataURL(file)
  event.target.value = ''
}

function monthAlreadyPresent(month) {
  return healthState.labResults.some((result) => toMonthKey(result.measuredOn) === month) ||
    healthState.reportImages.some((image) => image.reportMonth === month)
}
</script>

<template>
  <AppShell>
    <section class="page-head">
      <div>
        <p class="eyebrow">報告</p>
        <h1>抽血報告</h1>
        <p class="lead">
          先選報告月份再上傳照片（不一定是當月）。點總表上方月份可看該月照片；
          同月再傳會蓋掉舊照片與該月數值。沒有的月份上傳後會多一欄。
        </p>
      </div>
    </section>

    <form class="entry entry-upload" @submit.prevent>
      <DateMonthField v-model="reportMonth" :show-date="false" label="報告月份" required />
      <label class="upload">
        選擇照片
        <input type="file" accept="image/*" @change="onFiles" />
      </label>
    </form>

    <p v-if="message" class="banner">{{ message }}</p>
    <p class="hint month-hint">點下方總表的月份欄位標題，會以 Modal 顯示該月照片。</p>

    <MonthPhotosModal
      :month="selectedMonth"
      :photos="selectedPhotos"
      @close="closeMonthModal"
    />

    <div class="sheet-wrap">
      <table class="sheet">
        <thead>
          <tr>
            <th>項目</th>
            <th>範圍</th>
            <th
              v-for="month in months"
              :key="month"
              class="month-head"
              :class="{ active: selectedMonth === month }"
              role="button"
              tabindex="0"
              :title="`顯示 ${formatMonth(month)} 的照片`"
              @click="openMonthModal(month)"
              @keydown.enter.prevent="openMonthModal(month)"
              @keydown.space.prevent="openMonthModal(month)"
            >
              {{ formatMonth(month) }}
            </th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="item in healthState.labItems" :key="item.code">
            <th>
              {{ item.name }}
              <small>{{ item.unit }}</small>
            </th>
            <td>{{ formatNumber(item.normalMin) }}–{{ formatNumber(item.normalMax) }}</td>
            <td
              v-for="month in months"
              :key="`${item.code}-${month}`"
              :class="{
                'out-cell': resultAt(item.code, month) &&
                  isOutOfRange(resultAt(item.code, month).value, item.normalMin, item.normalMax)
              }"
            >
              <input
                type="number"
                step="0.01"
                min="0"
                :value="resultAt(item.code, month)?.value ?? ''"
                :aria-label="`${item.name} ${formatMonth(month)}`"
                @change="onValue(item.code, month, $event)"
              />
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </AppShell>
</template>
