<template>
  <v-app>
    <v-app-bar color="white" elevation="0" class="border-b">
      <div class="brand-seal ml-4">HPU2</div>
      <v-toolbar-title class="text-body-1">Bình dân học vụ số</v-toolbar-title>
      <v-btn variant="text" to="/hoc">Khóa học</v-btn>
      <v-spacer />
      <v-btn v-if="auth.isStaff" variant="text" to="/admin">Quản trị</v-btn>
      <span class="mr-3 text-body-2">{{ auth.profile?.displayName }}</span>
      <v-btn variant="text" @click="out">Đăng xuất</v-btn>
    </v-app-bar>
    <v-main>
      <v-container class="py-8">
        <RouterView />
      </v-container>
    </v-main>
  </v-app>
</template>
<script setup>
import { useRouter } from 'vue-router'
import { useAuthStore } from '../store/auth'
const auth = useAuthStore()
const router = useRouter()
function out() {
  auth.logout()
  router.replace('/')
}
</script>
