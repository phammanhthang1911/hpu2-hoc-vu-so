<template>
  <div>
    <v-row>
      <v-col v-for="c in rows" :key="c.id" cols="12" md="4">
        <v-card class="course-card pa-4" min-height="240" variant="outlined">
          <v-chip size="small" color="primary" variant="tonal">{{ c.code }}</v-chip>
          <div class="text-h6 mt-3">{{ c.title }}</div>
          <p class="text-medium-emphasis mt-2">{{ c.description }}</p>
          <div class="text-caption mt-auto">{{ c.lessons?.length || 0 }} bài giảng</div>
          <v-btn color="primary" class="mt-4" :to="`/hoc/${c.id}`">Vào học</v-btn>
        </v-card>
      </v-col>
    </v-row>
    <v-alert v-if="!loading && !rows.length" type="info" class="mt-4" variant="tonal">
      Chưa có khóa học nào.
    </v-alert>
  </div>
</template>
<script setup>
import { onMounted, ref } from 'vue'
import { listCourses } from '../../api/actions/courses'
const rows = ref([])
const loading = ref(false)
onMounted(async () => {
  loading.value = true
  try {
    const res = await listCourses()
    rows.value = res.data || []
  } finally {
    loading.value = false
  }
})
</script>
