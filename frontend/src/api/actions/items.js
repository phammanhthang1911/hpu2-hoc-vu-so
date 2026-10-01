import http from '../gateway/http'
import { endpoints } from '../endpoints'

export const listItems = (params) => http.get(endpoints.items, { params })
export const getItem = (id) => http.get(`${endpoints.items}/${id}`)
export const upsertItem = (payload) => http.post(endpoints.items, payload)
export const deleteItem = (id) => http.delete(`${endpoints.items}/${id}`)
