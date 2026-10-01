<template>
  <div v-if="course">
    <v-btn variant="text" to="/admin/khoa-hoc" class="mb-2">← Danh sách</v-btn>
    <h1 class="text-h5 mb-1">{{ course.title }}</h1>
    <p class="text-medium-emphasis mb-4">{{ course.code }} — thêm bài và video</p>

    <v-btn color="primary" class="mb-4" @click="openLesson()">Thêm bài giảng</v-btn>

    <v-list>
      <v-list-item v-for="ls in course.lessons" :key="ls.id">
        <v-list-item-title>{{ ls.sortOrder }}. {{ ls.title }}</v-list-item-title>
        <v-list-item-subtitle>{{ ls.videoPath || ls.videoUrl || 'Chưa có video' }}</v-list-item-subtitle>
        <template #append>
          <v-btn size="small" variant="text" @click="openLesson(ls)">Sửa</v-btn>
          <v-btn size="small" variant="text" color="error" @click="removeLesson(ls)">Xóa</v-btn>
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
import { deleteLesson, getCourse, uploadVideo, upsertLesson } from '../../api/actions/courses'

const route = useRoute()
const course = ref(null)
const dialog = ref(false)
const saving = ref(false)
const file = ref(null)
const form = reactive({
  id: null, courseId: '', title: '', sortOrder: 1, videoPath: '', videoUrl: '',
})

async function load() {
  const res = await getCourse(route.params.id)
  course.value = res.data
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
  try {
    const picked = Array.isArray(file.value) ? file.value[0] : file.value
    if (picked) {
      const up = await uploadVideo(picked)
      form.videoPath = up.data
    }
    await upsertLesson({ ...form })
    dialog.value = false
    await load()
  } finally {
    saving.value = false
  }
}

async function removeLesson(ls) {
  if (!confirm(`Xóa bài "${ls.title}"?`)) return
  await deleteLesson(ls.id)
  await load()
}

onMounted(load)
</script>
