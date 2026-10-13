import { URL } from '../endpoint-defines/lesson'
import { $DELETE, $POST } from '../gateway/gatewayMethods'

export const create = (body) => {
  const payload = { ...body }
  delete payload.id
  return $POST(URL.save, payload)
}

export const update = (body) => $POST(URL.save, body)
export const remove = (id) => $DELETE(URL.remove(id))
