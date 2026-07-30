<template>
  <header class="entete-site">
    <div class="conteneur entete-inner">
      <router-link to="/dossiers" class="logo">
        <span class="logo-symbole">◈</span>
        <span class="logo-texte">Trajet <em>RH</em></span>
      </router-link>
      <nav v-if="estAuthentifie()" class="nav-header">
        <span class="repere">{{ auth.nomComplet }} · {{ auth.role }}</span>
        <button class="btn btn-outline btn-petit" @click="deconnexion">Déconnexion</button>
      </nav>
    </div>
  </header>

  <main class="site-main">
    <router-view />
  </main>

  <footer class="pied-site">
    <div class="conteneur">
      <span class="repere">© 2026 — Trajet RH · Suivi horodaté des dossiers de candidature</span>
    </div>
  </footer>
</template>

<script setup>
import { useRouter } from 'vue-router'
import { useAuth } from './services/auth'

const router = useRouter()
const { auth, estAuthentifie, deconnecter } = useAuth()

function deconnexion() {
  deconnecter()
  router.push('/connexion')
}
</script>

<style>
.entete-site { background: var(--ardoise); border-bottom: 1px solid #2E3B4A; }
.entete-inner {
  display: flex;
  align-items: center;
  justify-content: space-between;
  height: 68px;
}
.logo { display: flex; align-items: center; gap: 9px; color: #F2F0EA; }
.logo-symbole { color: var(--ambre); font-size: 1.15rem; }
.logo-texte { font-family: var(--font-affiche); font-size: 1.2rem; font-weight: 600; }
.logo-texte em { color: var(--ambre); font-style: normal; }

.nav-header { display: flex; align-items: center; gap: 14px; }
.nav-header .repere { color: #A9B4C0; }
.btn-petit { padding: 7px 15px; font-size: 0.82rem; color: #E7E9F5; border-color: #3E4C5E; }
.btn-petit:hover { border-color: var(--ambre); background: transparent; color: var(--ambre); }

.site-main { flex: 1; padding: 44px 0 70px; }
.pied-site { border-top: 1px solid var(--ligne); padding: 20px 0; }
</style>
