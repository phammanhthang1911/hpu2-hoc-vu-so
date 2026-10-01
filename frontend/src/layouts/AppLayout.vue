<template>
  <v-app>
    <v-navigation-drawer v-model="drawer" app>
      <v-list-item :title="$t('app')" :subtitle="auth.profile?.email" class="py-4" />
      <v-divider />
      <v-list nav>
        <v-list-item to="/" :title="$t('dashboard')" prepend-icon="mdi-view-dashboard-outline" />
        <v-list-item to="/items" :title="$t('items')" prepend-icon="mdi-format-list-bulleted" />
      </v-list>
    </v-navigation-drawer>

    <v-app-bar color="primary" density="comfortable">
      <v-app-bar-nav-icon @click="drawer = !drawer" />
      <v-toolbar-title>{{ $t('app') }}</v-toolbar-title>
      <v-spacer />
      <v-btn variant="text" @click="toggleLocale">{{ localeLabel }}</v-btn>
      <v-btn variant="text" @click="onLogout">{{ $t('logout') }}</v-btn>
    </v-app-bar>

    <v-main>
      <v-container class="py-6" fluid>
        <RouterView />
      </v-container>
    </v-main>
  </v-app>
</template>

<script setup>
import { ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../store/auth'

const drawer = ref(true)
const auth = useAuthStore()
const router = useRouter()
const { locale } = useI18n()
const localeLabel = ref(locale.value === 'vi' ? 'EN' : 'VI')

function toggleLocale() {
  locale.value = locale.value === 'vi' ? 'en' : 'vi'
  localeLabel.value = locale.value === 'vi' ? 'EN' : 'VI'
}

function onLogout() {
  auth.logout()
  router.push('/login')
}
</script>
