import http from '../gateway/http'
import { endpoints } from '../endpoints'

export const loginApi = (payload) => http.post(endpoints.login, payload)
export const registerApi = (payload) => http.post(endpoints.register, payload)
export const meApi = () => http.get(endpoints.me)
export const lecturersApi = () => http.get(endpoints.lecturers)
