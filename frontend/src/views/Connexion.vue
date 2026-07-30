<template>
  <div class="conteneur conteneur-connexion">
    <div class="carte carte-connexion">
      <span class="repere">Espace RH</span>
      <h1>Connexion</h1>
      <p class="sous-titre">Accédez au suivi des dossiers de candidature.</p>

      <form @submit.prevent="soumettre" class="formulaire-connexion">
        <div class="champ">
          <label for="email">Email</label>
          <input id="email" v-model.trim="email" type="email" required autocomplete="username" />
        </div>
        <div class="champ">
          <label for="mdp">Mot de passe</label>
          <input id="mdp" v-model="motDePasse" type="password" required autocomplete="current-password" />
        </div>

        <p v-if="erreur" class="msg-erreur">{{ erreur }}</p>

        <button type="submit" class="btn" :disabled="enCours" style="width: 100%;">
          {{ enCours ? 'Connexion…' : 'Se connecter' }}
        </button>
      </form>

      <div class="comptes-demo">
        <p class="repere">Comptes de démonstration</p>
        <p>RH — rh@technova.tn / RH@2026</p>
        <p>Admin — admin@technova.tn / Admin@2026</p>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { login } from '../services/api'
import { useAuth } from '../services/auth'

const router = useRouter()
const { connecter } = useAuth()

const email = ref('')
const motDePasse = ref('')
const erreur = ref('')
const enCours = ref(false)

async function soumettre() {
  erreur.value = ''
  enCours.value = true
  try {
    const reponse = await login(email.value, motDePasse.value)
    connecter(reponse)
    router.push('/dossiers')
  } catch (e) {
    erreur.value = e?.response?.data?.message || 'Connexion impossible. Vérifiez vos identifiants.'
  } finally {
    enCours.value = false
  }
}
</script>

<style scoped>
.conteneur-connexion { max-width: 440px; padding-top: 24px; }
.carte-connexion { padding: 36px; }
.carte-connexion h1 { font-size: 1.6rem; margin: 6px 0 6px; }
.sous-titre { color: var(--ardoise-doux); margin: 0 0 26px; }

.formulaire-connexion .champ { display: flex; flex-direction: column; gap: 6px; margin-bottom: 16px; }
.formulaire-connexion label { font-size: 0.85rem; font-weight: 600; }
.formulaire-connexion input {
  border: 1px solid var(--ligne);
  border-radius: var(--rayon);
  padding: 10px 12px;
  font-family: var(--font-texte);
  font-size: 0.95rem;
  background: var(--fond);
}
.formulaire-connexion input:focus { outline: 2px solid var(--indigo); outline-offset: 1px; }

.msg-erreur { color: var(--danger); font-size: 0.85rem; margin: -6px 0 14px; }

.comptes-demo {
  margin-top: 26px;
  padding-top: 18px;
  border-top: 1px dashed var(--ligne);
  font-family: var(--font-mono);
  font-size: 0.75rem;
  color: var(--ardoise-doux);
  line-height: 1.7;
}
</style>
