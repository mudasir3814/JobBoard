import { createRoot } from 'react-dom/client'
import { BrowserRouter } from 'react-router'
import { Application } from './routes/authentication'
import { createApi } from './services/http'
import './assets/theme.css'

const api = createApi(import.meta.env.VITE_API_BASE_URL || new URL('/api/v1', location.origin).href)
async function check() {
  const result = await api.get(new URL('/health/ready', api.defaults.baseURL).href)
  return result.data.ready === true
}

createRoot(document.getElementById('root')).render(<BrowserRouter><Application check={check}/></BrowserRouter>)
