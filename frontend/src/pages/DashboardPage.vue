<template>
  <div>
    <h1 class="text-h5 mb-2">{{ $t('dashboard') }}</h1>
    <p class="text-medium-emphasis">
      Đây là shell admin. Thay nội dung trang này bằng widget của dự án mới.
    </p>
    <v-alert type="info" variant="tonal" class="mt-4">
      User hiện tại: {{ auth.profile?.displayName }} ({{ auth.profile?.role }})
    </v-alert>
  </div>
</template>

<script setup>
import { useAuthStore } from '../store/auth'
const auth = useAuthStore()
</script>
