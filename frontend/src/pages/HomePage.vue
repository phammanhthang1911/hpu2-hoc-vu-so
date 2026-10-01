<template>
  <v-app>
    <v-app-bar color="white" elevation="0" class="border-b home-topbar">
      <div class="brand-seal ml-4">HPU2</div>
      <div class="ml-3">
        <div class="text-caption font-weight-bold topbar-title">TRƯỜNG ĐH SƯ PHẠM HÀ NỘI 2</div>
        <div class="text-body-2 topbar-sub">Bình dân học vụ số</div>
      </div>
      <v-spacer />
      <template v-if="auth.isAuthed">
        <v-btn variant="text" :to="auth.homePath">Vào hệ thống</v-btn>
        <v-btn class="mr-4" variant="text" @click="out">Đăng xuất</v-btn>
      </template>
      <template v-else>
        <v-btn variant="text" to="/login">Đăng nhập</v-btn>
        <v-btn class="mr-4 primary-cta" to="/dang-ky">Đăng ký</v-btn>
      </template>
    </v-app-bar>

    <v-main class="home-shell">
      <v-container class="py-8">
        <div class="hero-shell">
          <div class="hero">
            <div class="hero-badge">Học liệu nội bộ</div>
            <div class="hero-row">
              <div class="hero-copy">
                <h1>Bình dân học vụ số HPU2</h1>
                <p>
                  Nền tảng học tập trực tuyến giúp bạn tiếp cận các khóa học hiện đại,
                  dễ theo dõi và thuận tiện trong việc học tập mọi lúc, mọi nơi.
                </p>
                <div class="mt-6 d-flex flex-wrap gap-3">
                  <v-btn color="white" class="hero-btn" style="color:#a6192e" :to="auth.isAuthed ? '/hoc' : '/login'">Vào học</v-btn>
                  <v-btn v-if="!auth.isAuthed" variant="outlined" color="white" to="/dang-ky">Đăng ký</v-btn>
                </div>
              </div>
            </div>
          </div>
        </div>

        <div class="section-head mt-10 mb-4">
          <h2 id="khoa" class="text-h5 mb-0">Khóa đang mở</h2>
          <span class="text-medium-emphasis">Cập nhật mới nhất</span>
        </div>

        <v-row>
          <v-col v-for="c in courses" :key="c.id" cols="12" md="4">
            <v-card class="course-card pa-4" variant="outlined">
              <v-chip size="small" color="primary" variant="tonal">{{ c.code }}</v-chip>
              <div class="text-h6 mt-3">{{ c.title }}</div>
              <p class="text-medium-emphasis mt-2">{{ c.summary }}</p>
              <div class="text-caption meta-line">{{ c.lessonCount }} bài · {{ c.level }}</div>
              <v-btn color="primary" class="mt-4 primary-cta" @click="goLearn(c.id)">Vào học</v-btn>
            </v-card>
          </v-col>
        </v-row>

        <v-alert v-if="!loading && !courses.length" type="info" variant="tonal" class="mt-4">
          Chưa có khóa published.
        </v-alert>
      </v-container>
    </v-main>
  </v-app>
</template>

<script setup>
import { onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import { listPublicCourses } from '../api/actions/courses'
import { useAuthStore } from '../store/auth'

const auth = useAuthStore()
const router = useRouter()
const courses = ref([])
const loading = ref(false)

onMounted(async () => {
  loading.value = true
  try {
    const res = await listPublicCourses()
    courses.value = res.data || []
  } catch {
    courses.value = []
  } finally {
    loading.value = false
  }
})

function goLearn(id) {
  const next = `/hoc/${id}`
  if (!auth.isAuthed) router.push({ path: '/login', query: { next } })
  else router.push(next)
}

function out() {
  auth.logout()
  router.replace('/')
}
</script>
