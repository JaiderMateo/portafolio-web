import axios, { type AxiosError } from 'axios'

const baseURL = import.meta.env.VITE_API_URL || ''

export const api = axios.create({
  baseURL: baseURL ? `${baseURL}/api/v1` : '/api/v1',
  withCredentials: true,
})

let accessToken: string | null = null

export function setAccessToken(token: string | null) {
  accessToken = token
}

export function getAccessToken() {
  return accessToken
}

api.interceptors.request.use((config) => {
  if (accessToken) config.headers.Authorization = `Bearer ${accessToken}`
  return config
})

let refreshPromise: Promise<string | null> | null = null

async function refreshAccess(): Promise<string | null> {
  try {
    const { data } = await api.post<{ accessToken: string }>('/auth/refresh', {})
    accessToken = data.accessToken
    return data.accessToken
  } catch {
    accessToken = null
    return null
  }
}

api.interceptors.response.use(
  (r) => r,
  async (error: AxiosError) => {
    const original = error.config
    if (!original || original.url?.includes('/auth/')) return Promise.reject(error)
    if (error.response?.status === 401 && !(original as { _retry?: boolean })._retry) {
      ;(original as { _retry?: boolean })._retry = true
      refreshPromise ??= refreshAccess()
      const token = await refreshPromise
      refreshPromise = null
      if (token) {
        original.headers.Authorization = `Bearer ${token}`
        return api.request(original)
      }
    }
    return Promise.reject(error)
  },
)
