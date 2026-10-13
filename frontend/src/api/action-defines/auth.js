import { URL } from '../endpoint-defines/auth'
import { $GET, $POST } from '../gateway/gatewayMethods'

export const login = (body) => $POST(URL.login, body)
export const register = (body) => $POST(URL.register, body)
export const me = () => $GET(URL.me)
export const lecturers = () => $GET(URL.lecturers)
