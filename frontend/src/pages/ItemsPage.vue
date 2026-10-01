<template>
  <div>
    <div class="d-flex align-center mb-4">
      <h1 class="text-h5">{{ $t('items') }}</h1>
      <v-spacer />
      <v-text-field
        v-model="keyword"
        density="compact"
        hide-details
        label="Tìm"
        style="max-width: 240px"
        class="mr-3"
        @keyup.enter="load"
      />
      <v-btn color="primary" @click="openForm()">{{ $t('add') }}</v-btn>
    </div>

    <v-data-table :headers="headers" :items="rows" :loading="loading" item-value="id">
      <template #item.isActive="{ item }">
        <v-chip size="small" :color="item.isActive ? 'success' : 'default'">
          {{ item.isActive ? 'on' : 'off' }}
        </v-chip>
      </template>
      <template #item.actions="{ item }">
        <v-btn icon="mdi-pencil" variant="text" size="small" @click="openForm(item)" />
        <v-btn icon="mdi-delete" variant="text" size="small" @click="remove(item)" />
      </template>
    </v-data-table>

    <v-dialog v-model="dialog" max-width="520">
      <v-card>
        <v-card-title>{{ form.id ? 'Sửa' : 'Thêm' }}</v-card-title>
        <v-card-text>
          <v-text-field v-model="form.code" label="Code" />
          <v-text-field v-model="form.name" label="Name" />
          <v-textarea v-model="form.description" label="Mô tả" rows="3" />
          <v-switch v-model="form.isActive" label="Active" />
        </v-card-text>
        <v-card-actions>
          <v-spacer />
          <v-btn @click="dialog = false">Hủy</v-btn>
          <v-btn color="primary" :loading="saving" @click="save">{{ $t('save') }}</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
  </div>
</template>

<script setup>
import { onMounted, reactive, ref } from 'vue'
import { deleteItem, listItems, upsertItem } from '../api/actions/items'

const headers = [
  { title: 'Code', key: 'code' },
  { title: 'Name', key: 'name' },
  { title: 'Active', key: 'isActive' },
  { title: '', key: 'actions', sortable: false },
]

const rows = ref([])
const keyword = ref('')
const loading = ref(false)
const saving = ref(false)
const dialog = ref(false)
const form = reactive({ id: null, code: '', name: '', description: '', isActive: true })

async function load() {
  loading.value = true
  try {
    const res = await listItems({ keyword: keyword.value, page: 1, pageSize: 50 })
    rows.value = res.data?.items || []
  } finally {
    loading.value = false
  }
}

function openForm(item) {
  Object.assign(form, item
    ? { id: item.id, code: item.code, name: item.name, description: item.description, isActive: item.isActive }
    : { id: null, code: '', name: '', description: '', isActive: true })
  dialog.value = true
}

async function save() {
  saving.value = true
  try {
    await upsertItem({ ...form })
    dialog.value = false
    await load()
  } finally {
    saving.value = false
  }
}

async function remove(item) {
  if (!confirm(`Xóa ${item.code}?`)) return
  await deleteItem(item.id)
  await load()
}

onMounted(load)
</script>
