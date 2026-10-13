import http from './http'

export function toHttpPath(url) {
  const base = import.meta.env.VITE_API_BASE || '/api'
  if (base.endsWith('/api') && url.startsWith('/api/')) return url.slice('/api'.length)
  return url
}

export const $GET = (url, params) => http.get(toHttpPath(url), { params })
export const $POST = (url, body) => http.post(toHttpPath(url), body)
export const $DELETE = (url) => http.delete(toHttpPath(url))
