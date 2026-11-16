<script setup>
import { onMounted, onUnmounted, watch } from 'vue'
import { formatMonth } from '../domain/format'

const props = defineProps({
  /** YYYY-MM；有值就開啟 Modal */
  month: {
    type: String,
    default: ''
  },
  photos: {
    type: Array,
    default: () => []
  }
})

const emit = defineEmits(['close'])

function onKeydown(event) {
  if (event.key === 'Escape') emit('close')
}

watch(
  () => props.month,
  (value) => {
    document.body.style.overflow = value ? 'hidden' : ''
  }
)

onMounted(() => window.addEventListener('keydown', onKeydown))
onUnmounted(() => {
  window.removeEventListener('keydown', onKeydown)
  document.body.style.overflow = ''
})
</script>

<template>
  <Teleport to="body">
    <div
      v-if="month"
      class="modal-backdrop"
      role="presentation"
      @click.self="emit('close')"
    >
      <div
        class="modal-panel"
        role="dialog"
        aria-modal="true"
        :aria-label="`${formatMonth(month)} 的照片`"
      >
        <header class="modal-header">
          <h2>{{ formatMonth(month) }}</h2>
          <button type="button" class="modal-close" aria-label="關閉" @click="emit('close')">
            ×
          </button>
        </header>
        <div class="modal-body">
          <ul v-if="photos.length" class="previews modal-previews">
            <li v-for="image in photos" :key="image.id">
              <img :src="image.url" :alt="image.name" />
              <span>{{ image.name }}</span>
              <small>上傳於 {{ image.uploadedAt }}</small>
            </li>
          </ul>
          <p v-else class="empty">這個月份還沒有上傳照片。</p>
        </div>
      </div>
    </div>
  </Teleport>
</template>
