import { createRoot } from 'react-dom/client'
import { AppLayout } from './layouts/AppLayout'
import { createApi } from './services/http'
import './assets/theme.css'

const api = createApi(import.meta.env.VITE_API_BASE_URL || new URL('/api/v1', location.origin).href)
async function check() {
  const result = await api.get(new URL('/health/ready', api.defaults.baseURL).href)
  return result.data.ready === true
}

createRoot(document.getElementById('root')).render(<AppLayout check={check} />)
