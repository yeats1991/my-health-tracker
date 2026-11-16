<script setup>
import { computed } from 'vue'
import { Line } from 'vue-chartjs'

const props = defineProps({
  labels: { type: Array, required: true },
  series: { type: Array, required: true },
  references: { type: Array, default: () => [] }
})

const options = {
  responsive: true,
  maintainAspectRatio: false,
  interaction: { mode: 'index', intersect: false },
  plugins: {
    legend: {
      position: 'bottom',
      labels: {
        boxWidth: 10,
        usePointStyle: true,
        font: { family: '"Noto Sans TC", "Microsoft JhengHei", sans-serif', size: 12 }
      }
    }
  },
  scales: {
    x: {
      grid: { display: false },
      ticks: { maxRotation: 0, autoSkip: true, font: { size: 11 } }
    },
    y: {
      grace: '12%',
      ticks: { font: { size: 11 } }
    }
  }
}

const chartData = computed(() => ({
  labels: props.labels,
  datasets: [
    ...props.series.map((series) => ({
      label: series.label,
      data: series.values,
      borderColor: series.color,
      backgroundColor: series.color,
      borderWidth: 2,
      tension: 0,
      pointRadius: 4,
      pointHoverRadius: 5,
      pointBackgroundColor: series.values.map((value) => pointColor(series, value))
    })),
    ...props.references.map((line) => ({
      label: line.label,
      data: props.labels.map(() => line.value),
      borderColor: line.color || '#b7ab9c',
      borderDash: [5, 4],
      borderWidth: 1,
      pointRadius: 0,
      pointHoverRadius: 0
    }))
  ]
}))

function pointColor(series, value) {
  if (series.rangeMin == null || series.rangeMax == null) return series.color
  if (value < series.rangeMin || value > series.rangeMax) return '#b6402c'
  return series.color
}
</script>

<template>
  <div class="chart-frame">
    <Line :data="chartData" :options="options" />
  </div>
</template>
