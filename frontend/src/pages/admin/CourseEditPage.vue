<template>
  <v-alert v-if="error" type="error" density="compact" class="mb-4">{{ error }}</v-alert>
  <div v-if="course">
    <v-btn variant="text" to="/admin/khoa-hoc" class="mb-2">← Danh sách</v-btn>
    <h1 class="text-h5 mb-1">{{ course.title }}</h1>
    <div class="d-flex align-center ga-2 mb-4">
      <span class="text-medium-emphasis">{{ course.code }} — thêm bài và video</span>
      <v-chip size="small" :color="statusColor(course.status)">{{ statusLabel(course.status) }}</v-chip>
    </div>

    <v-btn color="primary" class="mb-4" @click="openLesson()">Thêm bài giảng</v-btn>

    <v-list>
      <v-list-item v-for="ls in course.lessons" :key="ls.id">
        <v-list-item-title>{{ ls.sortOrder }}. {{ ls.title }}</v-list-item-title>
        <v-list-item-subtitle>{{ ls.videoPath || ls.videoUrl || 'Chưa có video' }}</v-list-item-subtitle>
        <template #append>
          <v-btn size="small" variant="text" @click="openLesson(ls)">Sửa</v-btn>
          <v-btn v-if="auth.isAdmin" size="small" variant="text" color="error" @click="removeLesson(ls)">Xóa</v-btn>
        </template>
      </v-list-item>
    </v-list>

    <v-dialog v-model="dialog" max-width="640">
      <v-card>
        <v-card-title>{{ form.id ? 'Sửa bài' : 'Thêm bài' }}</v-card-title>
        <v-card-text>
          <v-text-field v-model="form.title" label="Tên bài giảng" />
          <v-text-field v-model.number="form.sortOrder" label="Thứ tự" type="number" />
          <v-text-field v-model="form.videoUrl" label="Hoặc dán link YouTube / URL video" />
          <v-file-input
            v-model="file"
            label="Hoặc upload file mp4/webm/mov"
            accept="video/*"
            prepend-icon="mdi-upload"
          />
          <div v-if="form.videoPath" class="text-caption">File hiện tại: {{ form.videoPath }}</div>
        </v-card-text>
        <v-card-actions>
          <v-spacer />
          <v-btn @click="dialog = false">Hủy</v-btn>
          <v-btn color="primary" :loading="saving" @click="saveLesson">Lưu</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
  </div>
</template>

<script setup>
import { onMounted, reactive, ref } from 'vue'
import { useRoute } from 'vue-router'
import { getDetail } from '../../api/action-defines/course'
import { create, remove, update } from '../../api/action-defines/lesson'
import { uploadVideo } from '../../api/action-defines/upload'
import { useAuthStore } from '../../store/auth'

const route = useRoute()
const auth = useAuthStore()
const course = ref(null)
const dialog = ref(false)
const saving = ref(false)
const error = ref('')
const file = ref(null)
const form = reactive({
  id: null, courseId: '', title: '', sortOrder: 1, videoPath: '', videoUrl: '',
})

async function load() {
  error.value = ''
  try {
    const res = await getDetail(route.params.id)
    course.value = res.data
  } catch (e) {
    error.value = e.message || 'Không tải được khóa học.'
  }
}

function openLesson(ls) {
  file.value = null
  Object.assign(form, ls
    ? { id: ls.id, courseId: course.value.id, title: ls.title, sortOrder: ls.sortOrder, videoPath: ls.videoPath || '', videoUrl: ls.videoUrl || '' }
    : { id: null, courseId: course.value.id, title: '', sortOrder: (course.value.lessons?.length || 0) + 1, videoPath: '', videoUrl: '' })
  dialog.value = true
}

async function saveLesson() {
  saving.value = true
  error.value = ''
  try {
    const picked = Array.isArray(file.value) ? file.value[0] : file.value
    if (picked) {
      const up = await uploadVideo(picked)
      form.videoPath = up.data
    }
    if (form.id) await update({ ...form })
    else await create({
      courseId: form.courseId,
      title: form.title,
      sortOrder: form.sortOrder,
      videoPath: form.videoPath,
      videoUrl: form.videoUrl,
    })
    dialog.value = false
    await load()
  } catch (e) {
    error.value = e.message || 'Không lưu được bài giảng.'
  } finally {
    saving.value = false
  }
}

async function removeLesson(ls) {
  if (!confirm(`Xóa bài "${ls.title}"?`)) return
  error.value = ''
  try {
    await remove(ls.id)
    await load()
  } catch (e) {
    error.value = e.message || 'Không xóa được bài giảng.'
  }
}

function statusLabel(status) {
  return { Draft: 'Nháp', Pending: 'Chờ duyệt', Published: 'Đã xuất bản' }[status] || status
}

function statusColor(status) {
  return { Draft: 'warning', Pending: 'info', Published: 'success' }[status] || 'default'
}

onMounted(load)
</script>
