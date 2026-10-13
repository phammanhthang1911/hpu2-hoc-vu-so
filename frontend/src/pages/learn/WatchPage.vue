<template>
  <div v-if="course">
    <v-btn variant="text" to="/hoc" class="mb-2">← Catalog</v-btn>
    <h1 class="text-h5">{{ course.title }}</h1>
    <p class="text-medium-emphasis mb-4">{{ course.description }}</p>

    <v-row>
      <v-col cols="12" md="8">
        <div v-if="current">
          <h2 class="text-h6 mb-3">{{ current.title }}</h2>
          <video
            v-if="fileSrc"
            :src="fileSrc"
            controls
            style="width: 100%; background: #000"
          />
          <div v-else-if="youtubeId" class="youtube-wrap">
            <iframe
              :src="`https://www.youtube.com/embed/${youtubeId}`"
              allowfullscreen
              style="width: 100%; aspect-ratio: 16/9; border: 0"
            />
          </div>
          <v-alert v-else type="warning">Bài này chưa có video.</v-alert>
        </div>
      </v-col>
      <v-col cols="12" md="4">
        <v-list selectable>
          <v-list-item
            v-for="ls in course.lessons"
            :key="ls.id"
            :active="current?.id === ls.id"
            @click="current = ls"
          >
            <v-list-item-title>{{ ls.sortOrder }}. {{ ls.title }}</v-list-item-title>
          </v-list-item>
        </v-list>
      </v-col>
    </v-row>
  </div>
</template>

<script setup>
import { computed, onMounted, ref } from 'vue'
import { useRoute } from 'vue-router'
import { getDetail } from '../../api/action-defines/course'

const route = useRoute()
const course = ref(null)
const current = ref(null)

const fileSrc = computed(() => {
  if (!current.value) return ''
  if (current.value.videoPath) return current.value.videoPath
  const u = current.value.videoUrl || ''
  if (u && !u.includes('youtube') && !u.includes('youtu.be')) return u
  return ''
})

const youtubeId = computed(() => {
  const u = current.value?.videoUrl || ''
  const m = u.match(/(?:v=|youtu\.be\/)([A-Za-z0-9_-]{6,})/)
  return m ? m[1] : ''
})

onMounted(async () => {
  const res = await getDetail(route.params.id)
  course.value = res.data
  current.value = course.value?.lessons?.[0] || null
})
</script>
