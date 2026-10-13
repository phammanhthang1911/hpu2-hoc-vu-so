<template>
  <div>
    <div class="d-flex align-center mb-4">
      <h1 class="text-h5">{{ auth.isAdmin ? 'Quản lý khóa học' : 'Khóa học của tôi' }}</h1>
      <v-spacer />
      <v-btn color="primary" @click="open()">Thêm khóa</v-btn>
    </div>
    <v-alert v-if="error" type="error" density="compact" class="mb-4">{{ error }}</v-alert>
    <v-data-table :headers="headers" :items="rows" :loading="loading" item-value="id">
      <template #item.status="{ item }">
        <v-chip size="small" :color="statusColor(item.status)">
          {{ statusLabel(item.status) }}
        </v-chip>
      </template>
      <template #item.actions="{ item }">
        <v-btn size="small" variant="text" :to="`/admin/khoa-hoc/${item.id}`">Bài giảng</v-btn>
        <v-btn size="small" variant="text" @click="open(item)">Sửa</v-btn>
        <v-btn
          v-if="auth.isAdmin"
          size="small"
          color="error"
          variant="text"
          @click="deleteCourse(item)"
        >Xóa</v-btn>
        <v-btn
          v-if="auth.isAdmin && item.status === 'Pending'"
          size="small"
          color="success"
          variant="text"
          @click="review(item, true)"
        >Duyệt</v-btn>
        <v-btn
          v-if="auth.isAdmin && item.status === 'Pending'"
          size="small"
          color="warning"
          variant="text"
          @click="review(item, false)"
        >Trả lại</v-btn>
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
            v-if="auth.isAdmin"
            v-model="form.lecturerId"
            :items="lecturers"
            item-title="displayName"
            item-value="id"
            label="Giảng viên"
            clearable
          />
          <v-switch v-if="auth.isAdmin" v-model="form.isPublished" label="Xuất bản ngay" />
          <v-alert v-else type="info" density="compact" variant="tonal">
            Khóa học sẽ ở trạng thái nháp cho đến khi gửi duyệt.
          </v-alert>
        </v-card-text>
        <v-card-actions>
          <v-spacer />
          <v-btn @click="dialog = false">Hủy</v-btn>
          <v-btn
            v-if="!auth.isAdmin && form.id"
            :loading="saving"
            @click="save(true)"
          >Lưu và gửi duyệt</v-btn>
          <v-btn color="primary" :loading="saving" @click="save()">Lưu</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
  </div>
</template>

<script setup>
import { onMounted, reactive, ref } from 'vue'
import { lecturers as loadLecturers } from '../../api/action-defines/auth'
import { approve, create, getList, reject, remove as removeCourse, submit, update } from '../../api/action-defines/course'
import { useAuthStore } from '../../store/auth'

const headers = [
  { title: 'Mã', key: 'code' },
  { title: 'Tên', key: 'title' },
  { title: 'Trạng thái', key: 'status' },
  { title: '', key: 'actions', sortable: false },
]
const auth = useAuthStore()
const rows = ref([])
const lecturers = ref([])
const loading = ref(false)
const saving = ref(false)
const dialog = ref(false)
const error = ref('')
const form = reactive({ id: null, code: '', title: '', description: '', lecturerId: null, isPublished: false, status: 'Draft' })

async function load() {
  loading.value = true
  error.value = ''
  try {
    const [c, l] = await Promise.all([getList(), loadLecturers()])
    rows.value = c.data || []
    lecturers.value = l.data || []
  } catch (e) {
    error.value = e.message || 'Không tải được danh sách khóa học.'
  } finally {
    loading.value = false
  }
}

function open(item) {
  Object.assign(form, item
    ? { id: item.id, code: item.code, title: item.title, description: item.description, lecturerId: item.lecturerId, isPublished: item.isPublished, status: item.status }
    : { id: null, code: '', title: '', description: '', lecturerId: null, isPublished: false, status: 'Draft' })
  dialog.value = true
}

async function save(submitForReview = false) {
  saving.value = true
  error.value = ''
  try {
    if (form.id) await update({ ...form })
    else await create({
      code: form.code,
      title: form.title,
      description: form.description,
      lecturerId: form.lecturerId,
      isPublished: form.isPublished,
    })
    if (submitForReview && form.id) await submit(form.id)
    dialog.value = false
    await load()
  } catch (e) {
    error.value = e.message || 'Không lưu được khóa học.'
  } finally {
    saving.value = false
  }
}

async function review(item, shouldApprove) {
  if (!confirm(`${shouldApprove ? 'Duyệt' : 'Trả lại'} khóa học "${item.title}"?`)) return
  error.value = ''
  try {
    if (shouldApprove) await approve(item.id)
    else await reject(item.id)
    await load()
  } catch (e) {
    error.value = e.message || 'Không cập nhật được trạng thái duyệt.'
  }
}

async function deleteCourse(item) {
  if (!confirm(`Xóa khóa học "${item.title}" và toàn bộ bài giảng?`)) return
  error.value = ''
  try {
    await removeCourse(item.id)
    await load()
  } catch (e) {
    error.value = e.message || 'Không xóa được khóa học.'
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
