import http from './http'
import { toHttpPath } from './gatewayMethods'

export const $UPLOAD = (url, formData) => http.post(toHttpPath(url), formData, {
  headers: { 'Content-Type': 'multipart/form-data' },
})
