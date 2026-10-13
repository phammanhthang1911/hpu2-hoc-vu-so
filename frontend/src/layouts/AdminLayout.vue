<template>
  <v-app>
    <v-navigation-drawer permanent color="#4f0e1a" theme="dark" width="250">
      <div class="pa-4">
        <div class="text-caption">HPU2</div>
        <div class="text-subtitle-1 font-weight-bold">Bảng quản trị</div>
        <div class="text-caption mt-1">{{ auth.profile?.email }}</div>
      </div>
      <v-list nav density="compact">
        <v-list-item to="/admin" title="Tổng quan" prepend-icon="mdi-view-dashboard-outline" />
        <v-list-item to="/admin/khoa-hoc" title="Khóa học / bài giảng" prepend-icon="mdi-book-open-page-variant" />
        <v-list-item v-if="auth.isAdmin" to="/admin/nguoi-dung" title="Người dùng" prepend-icon="mdi-account-group-outline" />
        <v-list-item to="/hoc" title="Xem trang học" prepend-icon="mdi-school-outline" />
      </v-list>
    </v-navigation-drawer>
    <v-app-bar color="white" elevation="0" class="border-b">
      <v-toolbar-title>Quản trị học vụ số</v-toolbar-title>
      <v-spacer />
      <span class="mr-3">{{ auth.profile?.displayName }} ({{ auth.profile?.role }})</span>
      <v-btn variant="text" @click="out">Đăng xuất</v-btn>
    </v-app-bar>
    <v-main>
      <v-container class="py-6" fluid>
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
