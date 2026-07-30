import { createRouter, createWebHistory } from 'vue-router'
import Connexion from '../views/Connexion.vue'
import ListeDossiers from '../views/ListeDossiers.vue'
import DetailDossier from '../views/DetailDossier.vue'
import { useAuth } from '../services/auth'

const routes = [
  { path: '/', redirect: '/dossiers' },
  { path: '/connexion', name: 'connexion', component: Connexion },
  {
    path: '/dossiers',
    name: 'liste-dossiers',
    component: ListeDossiers,
    meta: { requiertRoles: ['RH', 'Admin'] }
  },
  {
    path: '/dossiers/:id',
    name: 'detail-dossier',
    component: DetailDossier,
    props: true,
    meta: { requiertRoles: ['RH', 'Admin'] }
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes,
  scrollBehavior() {
    return { top: 0 }
  }
})

router.beforeEach((to) => {
  const rolesRequis = to.meta?.requiertRoles
  if (!rolesRequis) return true

  const { estAuthentifie, aLeRole } = useAuth()
  if (!estAuthentifie() || !aLeRole(...rolesRequis)) {
    return { path: '/connexion' }
  }
  return true
})

export default router
