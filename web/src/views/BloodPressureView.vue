<script setup>
import { computed, ref } from 'vue'
import AppShell from '../components/AppShell.vue'
import DateMonthField from '../components/DateMonthField.vue'
import { healthState, addBloodPressure, pressureOutOfRange, removeBloodPressure, updateBloodPressure } from '../state/healthStore'
import { bloodPressureReference } from '../data/demoData'
import { BLOOD_PRESSURE_PERIODS, periodLabel, periodOrder } from '../domain/bloodPressurePeriod'
import { formatDate } from '../domain/format'

const measuredOn = ref(healthState.today)
const period = ref('morning')
const systolic = ref('')
const diastolic = ref('')
const message = ref('')

const records = computed(() => healthState.bloodPressures
  .slice()
  .sort((a, b) =>
    b.measuredOn.localeCompare(a.measuredOn) ||
    periodOrder(b.period) - periodOrder(a.period) ||
    b.id - a.id))

function submit() {
  const error = addBloodPressure({
    measuredOn: measuredOn.value,
    period: period.value,
    systolic: systolic.value,
    diastolic: diastolic.value
  })
  message.value = error || '已加入。儀表板的血壓圖會跟著變。'
  if (!error) {
    systolic.value = ''
    diastolic.value = ''
  }
}

function edit(record, field, event) {
  const error = updateBloodPressure(record.id, { [field]: Number(event.target.value) })
  if (error) {
    event.target.value = record[field]
    message.value = error
    return
  }
  message.value = '已更新這筆血壓。'
}

function remove(record) {
  removeBloodPressure(record.id)
  message.value = '已刪除這筆血壓。'
}
</script>

<template>
  <AppShell>
    <section class="page-head">
      <div>
        <p class="eyebrow">量測</p>
        <h1>血壓</h1>
        <p class="lead">
          參考範圍是收縮壓 {{ bloodPressureReference.systolicMin }}–{{ bloodPressureReference.systolicMax }}、
          舒張壓 {{ bloodPressureReference.diastolicMin }}–{{ bloodPressureReference.diastolicMax }} mmHg。
          同一天可依早／中／晚各記一筆。
        </p>
      </div>
    </section>

    <form class="entry" @submit.prevent="submit">
      <DateMonthField v-model="measuredOn" :show-date="true" label="日期" required />
      <label>
        時段
        <select v-model="period" required aria-label="量測時段 早中晚">
          <option v-for="item in BLOOD_PRESSURE_PERIODS" :key="item.id" :value="item.id">
            {{ item.label }}
          </option>
        </select>
      </label>
      <label>
        收縮壓
        <input v-model="systolic" type="number" inputmode="numeric" min="50" max="260" required />
      </label>
      <label>
        舒張壓
        <input v-model="diastolic" type="number" inputmode="numeric" min="30" max="180" required />
      </label>
      <button type="submit">加入</button>
    </form>
    <p v-if="message" class="banner">{{ message }}</p>

    <div class="sheet-wrap">
      <table class="sheet">
        <thead>
          <tr>
            <th>日期</th>
            <th>時段</th>
            <th>收縮壓</th>
            <th>舒張壓</th>
            <th></th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="record in records" :key="record.id">
            <td>{{ formatDate(record.measuredOn) }}</td>
            <td>{{ periodLabel(record.period) }}</td>
            <td :class="{ 'out-cell': pressureOutOfRange(record).systolic }">
              <input
                type="number"
                :value="record.systolic"
                :aria-label="`收縮壓 ${formatDate(record.measuredOn)} ${periodLabel(record.period)}`"
                @change="edit(record, 'systolic', $event)"
              />
            </td>
            <td :class="{ 'out-cell': pressureOutOfRange(record).diastolic }">
              <input
                type="number"
                :value="record.diastolic"
                :aria-label="`舒張壓 ${formatDate(record.measuredOn)} ${periodLabel(record.period)}`"
                @change="edit(record, 'diastolic', $event)"
              />
            </td>
            <td>
              <button type="button" class="text-button danger" @click="remove(record)">刪除</button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </AppShell>
</template>
