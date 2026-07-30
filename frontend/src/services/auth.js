import { reactive, readonly } from 'vue'

const STORAGE_KEY = 'trajet_rh_auth'

function chargerDepuisStorage() {
  try {
    const brut = localStorage.getItem(STORAGE_KEY)
    return brut ? JSON.parse(brut) : null
  } catch {
    return null
  }
}

const sauvegarde = chargerDepuisStorage()

const state = reactive({
  token: sauvegarde?.token || null,
  nomComplet: sauvegarde?.nomComplet || null,
  email: sauvegarde?.email || null,
  role: sauvegarde?.role || null
})

export function useAuth() {
  function connecter(reponseLogin) {
    state.token = reponseLogin.token
    state.nomComplet = reponseLogin.nomComplet
    state.email = reponseLogin.email
    state.role = reponseLogin.role
    localStorage.setItem(STORAGE_KEY, JSON.stringify(reponseLogin))
  }

  function deconnecter() {
    state.token = null
    state.nomComplet = null
    state.email = null
    state.role = null
    localStorage.removeItem(STORAGE_KEY)
  }

  function estAuthentifie() {
    return !!state.token
  }

  function aLeRole(...roles) {
    return !!state.role && roles.includes(state.role)
  }

  return { auth: readonly(state), connecter, deconnecter, estAuthentifie, aLeRole }
}
