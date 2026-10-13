<template>
  <section>
    <div class="d-flex align-center mb-4">
      <h1 class="text-h5">Quản lý người dùng</h1>
      <v-spacer />
      <v-btn color="primary" @click="openCreate">Tạo giảng viên</v-btn>
    </div>

    <v-alert v-if="error" type="error" density="compact" class="mb-4">{{ error }}</v-alert>
    <v-alert v-if="success" type="success" density="compact" class="mb-4">{{ success }}</v-alert>

    <v-data-table :headers="headers" :items="users" :loading="loading" item-value="id">
      <template #item.role="{ item }">
        {{ item.role === 'Lecturer' ? 'Giảng viên' : item.role === 'Admin' ? 'Quản trị viên' : 'Học viên' }}
      </template>
      <template #item.status="{ item }">
        <v-chip size="small" :color="item.status === 'Active' ? 'success' : 'error'">
          {{ item.status === 'Active' ? 'Hoạt động' : 'Đã khóa' }}
        </v-chip>
      </template>
      <template #item.actions="{ item }">
        <v-btn
          v-if="item.status === 'Active' && item.id !== currentUserId"
          size="small"
          color="error"
          variant="text"
          @click="lockUser(item)"
        >Khóa</v-btn>
      </template>
    </v-data-table>

    <v-dialog v-model="dialog" max-width="560">
      <v-card>
        <v-card-title>Tạo tài khoản giảng viên</v-card-title>
        <v-card-text>
          <v-text-field v-model="form.displayName" label="Họ tên" autocomplete="name" />
          <v-text-field v-model="form.email" label="Email" type="email" autocomplete="email" />
          <v-text-field v-model="form.unitName" label="Đơn vị (không bắt buộc)" />
          <v-text-field
            v-model="form.password"
            label="Mật khẩu khởi tạo"
            type="password"
            autocomplete="new-password"
            hint="Tối thiểu 8 ký tự"
            persistent-hint
          />
        </v-card-text>
        <v-card-actions>
          <v-spacer />
          <v-btn @click="dialog = false">Hủy</v-btn>
          <v-btn color="primary" :loading="saving" @click="createUser">Tạo tài khoản</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
  </section>
</template>

<script setup>
import { onMounted, reactive, ref } from 'vue'
import { me } from '../../api/action-defines/auth'
import { createLecturer, getList, lock } from '../../api/action-defines/user'

const currentUserId = ref('')
const headers = [
  { title: 'Họ tên', key: 'displayName' },
  { title: 'Email', key: 'email' },
  { title: 'Đơn vị', key: 'unitName' },
  { title: 'Vai trò', key: 'role' },
  { title: 'Trạng thái', key: 'status' },
  { title: '', key: 'actions', sortable: false },
]
const users = ref([])
const loading = ref(false)
const saving = ref(false)
const dialog = ref(false)
const error = ref('')
const success = ref('')
const form = reactive({ displayName: '', email: '', unitName: '', password: '' })

async function load() {
  loading.value = true
  error.value = ''
  try {
    const [result, profile] = await Promise.all([getList(), me()])
    users.value = result.data || []
    currentUserId.value = profile.id || ''
  } catch (e) {
    error.value = e.message || 'Không tải được danh sách người dùng.'
  } finally {
    loading.value = false
  }
}

function openCreate() {
  Object.assign(form, { displayName: '', email: '', unitName: '', password: '' })
  error.value = ''
  dialog.value = true
}

async function createUser() {
  saving.value = true
  error.value = ''
  success.value = ''
  try {
    await createLecturer({ ...form })
    dialog.value = false
    success.value = 'Đã tạo tài khoản giảng viên.'
    await load()
  } catch (e) {
    error.value = e.message || 'Không tạo được tài khoản giảng viên.'
  } finally {
    saving.value = false
  }
}

async function lockUser(user) {
  if (!confirm(`Khóa tài khoản "${user.email}"?`)) return
  error.value = ''
  success.value = ''
  try {
    await lock(user.id)
    success.value = `Đã khóa tài khoản ${user.email}.`
    await load()
  } catch (e) {
    error.value = e.message || 'Không khóa được tài khoản.'
  }
}

onMounted(load)
</script>
