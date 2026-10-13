import { URL } from '../endpoint-defines/user'
import { $GET, $POST } from '../gateway/gatewayMethods'

export const getList = () => $GET(URL.list)
export const createLecturer = (body) => $POST(URL.createLecturer, body)
export const lock = (id) => $POST(URL.lock(id))
