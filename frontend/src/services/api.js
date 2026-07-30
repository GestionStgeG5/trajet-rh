import axios from 'axios'

const STORAGE_KEY = 'trajet_rh_auth'

const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL || 'http://localhost:5240/api'
})

api.interceptors.request.use(config => {
  try {
    const sauvegarde = JSON.parse(localStorage.getItem(STORAGE_KEY) || 'null')
    if (sauvegarde?.token) {
      config.headers.Authorization = `Bearer ${sauvegarde.token}`
    }
  } catch {
    // pas de session valide
  }
  return config
})

export function login(email, motDePasse) {
  return api.post('/auth/login', { email, motDePasse }).then(res => res.data)
}

export function getCandidatures() {
  return api.get('/candidatures').then(res => res.data)
}

export function getCandidatureDetail(id) {
  return api.get(`/candidatures/${id}`).then(res => res.data)
}

export function changerStatut(id, statut) {
  return api.put(`/candidatures/${id}/statut`, { statut }).then(res => res.data)
}

export default api
