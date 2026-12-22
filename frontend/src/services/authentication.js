import { createApi } from './http'

export function sessionClient(token, invalidate) {
  const api = createApi(import.meta.env.VITE_API_BASE_URL || new URL('/api/v1', location.origin).href)
  if (token) {
    api.defaults.headers.common.Authorization = 'Bearer ' + token
    api.interceptors.response.use(null, error => {
      if (error.response?.status === 401) invalidate()
      return Promise.reject(error)
    })
  }
  return api
}

export const register = (api, input) => api.post('/auth/register', input)
export const login = (api, input) => api.post('/auth/login', input)
export const current = api => api.get('/auth/me')
export const logout = api => api.post('/auth/logout')
