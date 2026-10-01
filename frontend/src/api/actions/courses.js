import http from '../gateway/http'
import { endpoints } from '../endpoints'

export const listPublicCourses = () => http.get(endpoints.coursesPublic)
export const listCourses = (params) => http.get(endpoints.courses, { params })
export const getCourse = (id) => http.get(`${endpoints.courses}/${id}`)
export const upsertCourse = (payload) => http.post(endpoints.courses, payload)
export const deleteCourse = (id) => http.delete(`${endpoints.courses}/${id}`)
export const upsertLesson = (payload) => http.post(endpoints.lessons, payload)
export const deleteLesson = (id) => http.delete(`${endpoints.lessons}/${id}`)

export const uploadVideo = (file) => {
  const data = new FormData()
  data.append('file', file)
  return http.post(endpoints.uploadVideo, data, {
    headers: { 'Content-Type': 'multipart/form-data' },
  })
}
