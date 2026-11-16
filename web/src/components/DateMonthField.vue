<script setup>
/**
 * 共用日期／月份欄位。
 * - showDate = true  → type="date"（YYYY-MM-DD），例如血壓
 * - showDate = false → type="month"（YYYY-MM），例如抽血報告
 * 外觀與血壓表單的 label + input 一致。
 */
defineProps({
  modelValue: {
    type: String,
    default: ''
  },
  showDate: {
    type: Boolean,
    default: true
  },
  label: {
    type: String,
    default: ''
  },
  required: {
    type: Boolean,
    default: false
  },
  disabled: {
    type: Boolean,
    default: false
  }
})

defineEmits(['update:modelValue'])
</script>

<template>
  <label class="date-month-field">
    {{ label || (showDate ? '日期' : '月份') }}
    <input
      :type="showDate ? 'date' : 'month'"
      :value="modelValue"
      :required="required"
      :disabled="disabled"
      :aria-label="label || (showDate ? '日期' : '月份')"
      @input="$emit('update:modelValue', $event.target.value)"
    />
  </label>
</template>
