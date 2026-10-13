<template>
  <v-app>
    <v-main class="auth-shell d-flex align-center justify-center">
      <v-card width="440" class="auth-card pa-6" rounded="xl" elevation="0">
        <div class="auth-header">
          <div class="brand-seal">HPU2</div>
          <div>
            <div class="brand-subtitle">Bình dân học vụ số</div>
            <div class="text-h6">Đăng ký học viên</div>
          </div>
        </div>

        <v-text-field v-model="displayName" label="Họ tên" variant="outlined" class="auth-field" />
        <v-text-field v-model="unitName" label="Đơn vị (không bắt buộc)" variant="outlined" class="auth-field" />
        <v-text-field v-model="email" label="Email" variant="outlined" class="auth-field" />
        <v-text-field v-model="password" label="Mật khẩu" type="password" variant="outlined" class="auth-field" />

        <v-alert v-if="error" type="error" density="compact" class="mb-3">{{ error }}</v-alert>
        <v-btn class="primary-cta" block size="large" :loading="loading" @click="submit">Tạo tài khoản</v-btn>

        <div class="text-center mt-4">
          <RouterLink class="auth-link" to="/login">Đã có tài khoản</RouterLink>
        </div>

      </v-card>
    </v-main>
  </v-app>
</template>

<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { register } from '../api/action-defines/auth'
import { useAuthStore } from '../store/auth'

const displayName = ref('')
const unitName = ref('')
const email = ref('')
const password = ref('')
const loading = ref(false)
const error = ref('')
const auth = useAuthStore()
const router = useRouter()

async function submit() {
  error.value = ''
  if (!email.value.trim() || !password.value) {
    error.value = 'Email và mật khẩu bắt buộc.'
    return
  }
  loading.value = true
  try {
    const res = await register({
      displayName: displayName.value,
      unitName: unitName.value,
      email: email.value,
      password: password.value,
    })
    if (!res.success) throw new Error(res.message || 'Không đăng ký được')
    auth.persist(res)
    router.push('/hoc')
  } catch (e) {
    error.value = e.message || 'Không đăng ký được'
  } finally {
    loading.value = false
  }
}
</script>
