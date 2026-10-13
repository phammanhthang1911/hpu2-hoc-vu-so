import { URL } from '../endpoint-defines/course'
import { $DELETE, $GET, $POST } from '../gateway/gatewayMethods'

export const getPublic = () => $GET(URL.public)
export const getList = (params) => $GET(URL.list, params)
export const getDetail = (id) => $GET(URL.detail(id))

export const create = (body) => {
  const payload = { ...body }
  delete payload.id
  return $POST(URL.save, payload)
}

export const update = (body) => $POST(URL.save, body)
export const remove = (id) => $DELETE(URL.remove(id))
export const submit = (id) => $POST(URL.submit(id))
export const approve = (id) => $POST(URL.approve(id))
export const reject = (id) => $POST(URL.reject(id))
