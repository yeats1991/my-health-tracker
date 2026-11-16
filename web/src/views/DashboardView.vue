<script setup>
import { computed } from 'vue'
import AppShell from '../components/AppShell.vue'
import MetricChart from '../components/MetricChart.vue'
import { healthState, isOutOfRange, pressureOutOfRange, setNextVisitDate, setRange } from '../state/healthStore'
import { bloodPressureReference } from '../data/demoData'
import { periodLabel, periodOrder } from '../domain/bloodPressurePeriod'
import { describeAppointment, inRange, rangeStart } from '../domain/schedule'
import { formatDate, formatNumber } from '../domain/format'

const ranges = [
  { id: '3m', label: '近 3 個月' },
  { id: '6m', label: '近 6 個月' },
  { id: '1y', label: '近 1 年' }
]

const appointment = computed(() => describeAppointment(healthState.today, healthState.nextVisitDate))
const start = computed(() => rangeStart(healthState.today, healthState.range))

const labCards = computed(() => healthState.labItems.map((item) => {
  const points = healthState.labResults
    .filter((result) => result.itemCode === item.code && inRange(result.measuredOn, start.value, healthState.today))
    .slice()
    .sort((a, b) => a.measuredOn.localeCompare(b.measuredOn))
  const latest = points.at(-1) ?? null
  return {
    item,
    points,
    latest,
    outOfRange: latest != null && isOutOfRange(latest.value, item.normalMin, item.normalMax)
  }
}))

const pressurePoints = computed(() => healthState.bloodPressures
  .filter((record) => inRange(record.measuredOn, start.value, healthState.today))
  .slice()
  .sort((a, b) =>
    a.measuredOn.localeCompare(b.measuredOn) ||
    periodOrder(a.period) - periodOrder(b.period) ||
    a.id - b.id))

const latestPressure = computed(() => pressurePoints.value.at(-1) ?? null)
const pressureAlert = computed(() => {
  if (!latestPressure.value) return false
  const flags = pressureOutOfRange(latestPressure.value)
  return flags.systolic || flags.diastolic
})

const noticeText = computed(() => {
  switch (appointment.value.notice) {
    case 'noVisit':
      return '尚未輸入下一次回診日。'
    case 'bloodDrawPassed':
      return '依這個回診日推出的抽血日已經過了。'
    case 'reminder':
      return '已進入抽血提醒，上方跑馬燈會一直留到抽血日當天。'
    default:
      return '提醒會在抽血日前 7 天出現。國定假日尚未計入。'
  }
})

function onVisit(event) {
  setNextVisitDate(event.target.value)
}

function chartKey(prefix, points) {
  return `${prefix}-${healthState.range}-${points.map((point) => `${point.id}:${point.value ?? ''}:${point.systolic ?? ''}:${point.diastolic ?? ''}`).join('|')}`
}
</script>

<template>
  <AppShell>
    <section class="summary">
      <div>
        <p class="eyebrow">登入人員</p>
        <h1>{{ healthState.profile.name }}</h1>
        <p class="quiet">{{ healthState.profile.gender }} · {{ healthState.profile.phone }}</p>
      </div>
      <label class="date-field">
        <span>預計下次看報告</span>
        <input type="date" :value="healthState.nextVisitDate || ''" @change="onVisit" />
      </label>
      <div>
        <p class="eyebrow">預計下次抽血</p>
        <p class="date-readout">{{ formatDate(appointment.nextBloodDrawDate) }}</p>
        <p class="quiet">回診日前 3 個工作日，週六日不算。</p>
      </div>
      <p class="notice">{{ noticeText }}</p>
      <div class="ranges" role="group" aria-label="圖表日期區間">
        <button
          v-for="item in ranges"
          :key="item.id"
          type="button"
          :class="{ active: healthState.range === item.id }"
          :aria-pressed="healthState.range === item.id"
          @click="setRange(item.id)"
        >
          {{ item.label }}
        </button>
      </div>
    </section>

    <section class="board">
      <!-- 血壓放在檢驗項目之前，因此會出現在尿酸、空腹血糖上面。 -->
      <article class="metric metric-wide" :class="{ alert: pressureAlert }">
        <header>
          <div>
            <p class="code">BP</p>
            <h2>血壓</h2>
          </div>
          <span class="badge">{{ latestPressure ? (pressureAlert ? '超出範圍' : '範圍內') : '尚無資料' }}</span>
        </header>
        <p class="reading">
          <strong>{{ latestPressure ? latestPressure.systolic : '—' }}</strong>
          <span>/ {{ latestPressure ? latestPressure.diastolic : '—' }} mmHg</span>
        </p>
        <p class="meta">
          參考範圍 收縮壓 {{ bloodPressureReference.systolicMin }}–{{ bloodPressureReference.systolicMax }}、
          舒張壓 {{ bloodPressureReference.diastolicMin }}–{{ bloodPressureReference.diastolicMax }}
          · {{ latestPressure ? formatDate(latestPressure.measuredOn) : '這個區間沒有紀錄' }}
          · {{ pressurePoints.length }} 筆
        </p>
        <MetricChart
          v-if="pressurePoints.length"
          :key="chartKey('bp', pressurePoints)"
          :labels="pressurePoints.map((point) => `${formatDate(point.measuredOn)} ${periodLabel(point.period)}`)"
          :series="[
            {
              label: '收縮壓',
              values: pressurePoints.map((point) => point.systolic),
              color: '#1b6b63',
              rangeMin: bloodPressureReference.systolicMin,
              rangeMax: bloodPressureReference.systolicMax
            },
            {
              label: '舒張壓',
              values: pressurePoints.map((point) => point.diastolic),
              color: '#b86a2a',
              rangeMin: bloodPressureReference.diastolicMin,
              rangeMax: bloodPressureReference.diastolicMax
            }
          ]"
          :references="[
            { label: '收縮壓上限', value: bloodPressureReference.systolicMax, color: '#7ea39d' },
            { label: '舒張壓上限', value: bloodPressureReference.diastolicMax, color: '#d7b08a' }
          ]"
        />
        <p v-else class="empty">這個區間沒有紀錄。</p>
      </article>

      <article v-for="card in labCards" :key="card.item.code" class="metric" :class="{ alert: card.outOfRange }">
        <header>
          <div>
            <p class="code">{{ card.item.code }}</p>
            <h2>{{ card.item.name }}</h2>
          </div>
          <span class="badge">{{ card.latest ? (card.outOfRange ? '超出範圍' : '範圍內') : '尚無資料' }}</span>
        </header>
        <p class="reading">
          <strong>{{ formatNumber(card.latest?.value) }}</strong>
          <span>{{ card.item.unit }}</span>
        </p>
        <p class="meta">
          正常範圍 {{ formatNumber(card.item.normalMin) }}–{{ formatNumber(card.item.normalMax) }}
          · {{ card.latest ? formatDate(card.latest.measuredOn) : '這個區間沒有紀錄' }}
          · {{ card.points.length }} 筆
        </p>
        <MetricChart
          v-if="card.points.length"
          :key="chartKey(card.item.code, card.points)"
          :labels="card.points.map((point) => formatDate(point.measuredOn))"
          :series="[{
            label: card.item.name,
            values: card.points.map((point) => point.value),
            color: '#1b6b63',
            rangeMin: card.item.normalMin,
            rangeMax: card.item.normalMax
          }]"
          :references="[
            { label: '下限', value: card.item.normalMin },
            { label: '上限', value: card.item.normalMax }
          ]"
        />
        <p v-else class="empty">這個區間沒有紀錄。</p>
      </article>
    </section>
  </AppShell>
</template>
