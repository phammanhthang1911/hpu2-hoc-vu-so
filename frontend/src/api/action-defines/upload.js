import { URL } from '../endpoint-defines/upload'
import { $UPLOAD } from '../gateway/gatewayFormData'

export const uploadVideo = (file) => {
  const data = new FormData()
  data.append('file', file)
  return $UPLOAD(URL.video, data)
}
