import axios from 'axios'

export function createApi(baseURL) {
  const base = new URL(baseURL)
  if (base.protocol !== 'https:' || base.username || base.password) {
    throw new Error('An HTTPS API origin is required')
  }
  const client = axios.create({ baseURL, timeout: 10000, withCredentials: false })
  client.interceptors.request.use(config => {
    if (config.baseURL !== baseURL || new URL(config.url, base).origin !== base.origin) {
      throw new Error('Untrusted request destination')
    }
    if (config.itemVersion !== undefined) {
      const version = String(config.itemVersion)
      if (!/^\d+$/.test(version)) throw new Error('Invalid version')
      config.headers.set('If-Match', '"' + version + '"')
    }
    return config
  })
  client.interceptors.response.use(undefined, async error => {
    const problem = error.response?.data
    const status = error.response?.status
    error.problem = problem
    if (status === 428 || (status === 409 && problem?.code === 'stale_version')) {
      error.requiresConfirmation = true
      await error.config?.refreshItem?.()
    }
    throw error
  })
  return client
}
