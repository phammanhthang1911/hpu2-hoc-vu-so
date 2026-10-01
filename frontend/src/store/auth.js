import { defineStore } from 'pinia'
import { loginApi, registerApi } from '../api/actions/auth'

const TOKEN_KEY = 'ws_token'
const PROFILE_KEY = 'ws_profile'

function tokenAlive(token) {
  if (!token) return false
  try {
    const payload = JSON.parse(atob(token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/')))
    if (!payload.exp) return true
    return payload.exp * 1000 > Date.now() + 5000
  } catch {
    return false
  }
}

export const useAuthStore = defineStore('auth', {
  state: () => ({
    token: localStorage.getItem(TOKEN_KEY) || '',
    profile: JSON.parse(localStorage.getItem(PROFILE_KEY) || 'null'),
  }),
  getters: {
    isAuthed: (s) => Boolean(s.token) && tokenAlive(s.token),
    isStaff: (s) => s.profile?.role === 'Admin' || s.profile?.role === 'Lecturer',
    isAdmin: (s) => s.profile?.role === 'Admin',
    homePath() {
      return this.isStaff ? '/admin' : '/hoc'
    },
  },
  actions: {
    persist(res) {
      this.token = res.data.accessToken
      this.profile = res.data
      localStorage.setItem(TOKEN_KEY, this.token)
      localStorage.setItem(PROFILE_KEY, JSON.stringify(this.profile))
    },
    async login(email, password) {
      const res = await loginApi({ email, password })
      if (!res.success) throw new Error(res.message || 'Login failed')
      this.persist(res)
    },
    async register(payload) {
      const res = await registerApi(payload)
      if (!res.success) throw new Error(res.message || 'Register failed')
      this.persist(res)
    },
    logout() {
      this.token = ''
      this.profile = null
      localStorage.removeItem(TOKEN_KEY)
      localStorage.removeItem(PROFILE_KEY)
      localStorage.setItem('ws_logout_at', String(Date.now()))
    },
    syncFromStorage() {
      const token = localStorage.getItem(TOKEN_KEY) || ''
      this.token = token
      this.profile = JSON.parse(localStorage.getItem(PROFILE_KEY) || 'null')
      if (token && !tokenAlive(token)) this.logout()
    },
  },
})
