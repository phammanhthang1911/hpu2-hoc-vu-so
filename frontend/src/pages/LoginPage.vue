<template>
  <v-app>
    <v-main class="auth-shell d-flex align-center justify-center">
      <v-card width="440" class="auth-card pa-6" rounded="xl" elevation="0">
        <div class="auth-header">
          <div class="brand-seal">HPU2</div>
          <div>
            <div class="brand-subtitle">Bình dân học vụ số</div>
            <div class="text-h6">Đăng nhập</div>
          </div>
        </div>

        <v-text-field v-model="email" label="Email" variant="outlined" class="auth-field" />
        <v-text-field v-model="password" label="Mật khẩu" type="password" variant="outlined" class="auth-field" />

        <v-alert v-if="error" type="error" density="compact" class="mb-3">{{ error }}</v-alert>
        <v-btn class="primary-cta" block size="large" :loading="loading" @click="submit">Vào hệ thống</v-btn>

        <div class="text-center mt-4">
          <RouterLink class="auth-link" to="/dang-ky">Học viên đăng ký</RouterLink>
          <span class="mx-2 text-medium-emphasis">·</span>
          <RouterLink class="auth-link" to="/">Về trang giới thiệu</RouterLink>
        </div>

      </v-card>
    </v-main>
  </v-app>
</template>
<script setup>
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { login } from '../api/action-defines/auth'
import { useAuthStore } from '../store/auth'
const email = ref('')
const password = ref('')
const loading = ref(false)
const error = ref('')
const auth = useAuthStore()
const router = useRouter()
const route = useRoute()
async function submit() {
  error.value = ''
  loading.value = true
  try {
    const res = await login({ email: email.value, password: password.value })
    if (!res.success) throw new Error(res.message || 'Không đăng nhập được')
    auth.persist(res)
    const next = typeof route.query.next === 'string' ? route.query.next : ''
    const safe = next.startsWith('/') && !next.startsWith('//')
    if (safe && next.startsWith('/admin') && !auth.isStaff) router.replace('/hoc')
    else if (safe) router.replace(next)
    else router.replace(auth.homePath)
  } catch (e) {
    error.value = e.message || 'Không đăng nhập được'
  } finally {
    loading.value = false
  }
}
</script>
