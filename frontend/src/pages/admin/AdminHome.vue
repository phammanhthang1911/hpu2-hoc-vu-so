<template>
  <div>
    <h1 class="text-h5 mb-3">Xin chào {{ auth.profile?.displayName }}</h1>
    <p>Đây là trang quản trị: tạo khóa học, thêm bài giảng, upload video hoặc dán link YouTube.</p>
    <v-btn color="primary" to="/admin/khoa-hoc" class="mt-4">Quản lý khóa học</v-btn>
  </div>
</template>

<script setup>
import { useAuthStore } from '../../store/auth'
const auth = useAuthStore()
</script>
