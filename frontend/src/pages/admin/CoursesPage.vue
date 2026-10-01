<template>
  <div>
    <div class="d-flex align-center mb-4">
      <h1 class="text-h5">Khóa học</h1>
      <v-spacer />
      <v-btn color="primary" @click="open()">Thêm khóa</v-btn>
    </div>
    <v-data-table :headers="headers" :items="rows" :loading="loading" item-value="id">
      <template #item.isPublished="{ item }">
        <v-chip size="small" :color="item.isPublished ? 'success' : 'warning'">
          {{ item.isPublished ? 'Đã mở' : 'Nháp' }}
        </v-chip>
      </template>
      <template #item.actions="{ item }">
        <v-btn size="small" variant="text" :to="`/admin/khoa-hoc/${item.id}`">Bài giảng</v-btn>
        <v-btn size="small" variant="text" @click="open(item)">Sửa</v-btn>
      </template>
    </v-data-table>

    <v-dialog v-model="dialog" max-width="560">
      <v-card>
        <v-card-title>{{ form.id ? 'Sửa khóa' : 'Thêm khóa' }}</v-card-title>
        <v-card-text>
          <v-text-field v-model="form.code" label="Mã (TIN101)" />
          <v-text-field v-model="form.title" label="Tên khóa học" />
          <v-textarea v-model="form.description" label="Mô tả" rows="3" />
          <v-select
            v-model="form.lecturerId"
            :items="lecturers"
            item-title="displayName"
            item-value="id"
            label="Giảng viên"
            clearable
          />
          <v-switch v-model="form.isPublished" label="Mở cho học viên xem" />
        </v-card-text>
        <v-card-actions>
          <v-spacer />
          <v-btn @click="dialog = false">Hủy</v-btn>
          <v-btn color="primary" :loading="saving" @click="save">Lưu</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
  </div>
</template>

<script setup>
import { onMounted, reactive, ref } from 'vue'
import { lecturersApi } from '../../api/actions/auth'
import { listCourses, upsertCourse } from '../../api/actions/courses'

const headers = [
  { title: 'Mã', key: 'code' },
  { title: 'Tên', key: 'title' },
  { title: 'Trạng thái', key: 'isPublished' },
  { title: '', key: 'actions', sortable: false },
]
const rows = ref([])
const lecturers = ref([])
const loading = ref(false)
const saving = ref(false)
const dialog = ref(false)
const form = reactive({ id: null, code: '', title: '', description: '', lecturerId: null, isPublished: false })

async function load() {
  loading.value = true
  try {
    const [c, l] = await Promise.all([listCourses(), lecturersApi()])
    rows.value = c.data || []
    lecturers.value = l.data || []
  } finally {
    loading.value = false
  }
}

function open(item) {
  Object.assign(form, item
    ? { id: item.id, code: item.code, title: item.title, description: item.description, lecturerId: item.lecturerId, isPublished: item.isPublished }
    : { id: null, code: '', title: '', description: '', lecturerId: null, isPublished: false })
  dialog.value = true
}

async function save() {
  saving.value = true
  try {
    await upsertCourse({ ...form })
    dialog.value = false
    await load()
  } finally {
    saving.value = false
  }
}

onMounted(load)
</script>
