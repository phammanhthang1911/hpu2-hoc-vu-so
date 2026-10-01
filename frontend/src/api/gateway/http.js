import axios from 'axios'

const http = axios.create({
  baseURL: import.meta.env.VITE_API_BASE || '/api',
})

http.interceptors.request.use((config) => {
  const token = localStorage.getItem('ws_token')
  if (token) config.headers.Authorization = `Bearer ${token}`
  return config
})

http.interceptors.response.use(
  (res) => res.data,
  (err) => {
    const status = err.response?.status
    const path = location.pathname
    const publicPath = path === '/' || path.startsWith('/login') || path.startsWith('/dang-ky')
    if (status === 401 && !publicPath) {
      localStorage.removeItem('ws_token')
      localStorage.removeItem('ws_profile')
      localStorage.setItem('ws_logout_at', String(Date.now()))
      const next = encodeURIComponent(path + location.search)
      location.replace(`/login?next=${next}`)
    }
    const body = err.response?.data
    if (body?.message) return Promise.reject(new Error(body.message))
    return Promise.reject(err)
  },
)

export default http
