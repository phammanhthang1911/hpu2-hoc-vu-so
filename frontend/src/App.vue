<template>
  <RouterView />
</template>

<script setup>
import { onMounted, onUnmounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from './store/auth'

const auth = useAuthStore()
const router = useRouter()

function recheck() {
  auth.syncFromStorage()
  const path = router.currentRoute.value.path
  const needAuth = path.startsWith('/hoc') || path.startsWith('/admin')
  if (needAuth && !auth.isAuthed) {
    router.replace({ path: '/login', query: { next: router.currentRoute.value.fullPath } })
  }
}

function onStorage(e) {
  if (e.key === 'ws_token' || e.key === 'ws_logout_at' || e.key === 'ws_profile') recheck()
}

function onPageShow(e) {
  if (e.persisted) recheck()
}

onMounted(() => {
  window.addEventListener('storage', onStorage)
  window.addEventListener('pageshow', onPageShow)
  document.addEventListener('visibilitychange', () => {
    if (document.visibilityState === 'visible') recheck()
  })
})

onUnmounted(() => {
  window.removeEventListener('storage', onStorage)
  window.removeEventListener('pageshow', onPageShow)
})
</script>
