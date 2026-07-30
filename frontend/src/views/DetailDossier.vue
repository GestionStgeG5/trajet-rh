<template>
  <div class="conteneur page-detail">
    <router-link to="/dossiers" class="retour">← Tous les dossiers</router-link>

    <p v-if="chargement" class="etat">Chargement…</p>
    <p v-else-if="erreurChargement" class="etat etat-erreur">{{ erreurChargement }}</p>

    <template v-else-if="dossier">
      <div class="entete-dossier">
        <div>
          <span class="repere">{{ dossier.poste }}</span>
          <h1>{{ dossier.prenom }} {{ dossier.nom }}</h1>
          <p class="contact">{{ dossier.email }}<span v-if="dossier.telephone"> · {{ dossier.telephone }}</span></p>
        </div>
        <StatutBadge :statut="dossier.statutActuel" />
      </div>

      <div class="mise-en-page">
        <!-- Changement d'état -->
        <div class="carte bloc-changement">
          <h2>Changer l'état du dossier</h2>
          <p class="repere">Déposé le {{ formatDateHeure(dossier.dateSoumission) }}</p>

          <div class="champ">
            <label for="statut">Nouvel état</label>
            <select id="statut" v-model="nouveauStatutChoisi" :disabled="enCoursChangement">
              <option v-for="s in STATUTS" :key="s.valeur" :value="s.valeur">{{ s.libelle }}</option>
            </select>
          </div>

          <p v-if="erreurChangement" class="msg-erreur">{{ erreurChangement }}</p>

          <button
            class="btn"
            style="width: 100%;"
            :disabled="nouveauStatutChoisi === dossier.statutActuel || enCoursChangement"
            @click="appliquerChangement"
          >
            {{ enCoursChangement ? 'Enregistrement…' : "Enregistrer l'évolution" }}
          </button>
        </div>

        <!-- Historique horodaté -->
        <div class="carte bloc-historique">
          <h2>Historique du dossier</h2>
          <ol class="chronologie">
            <li v-for="h in dossier.historique" :key="h.id" class="etape-chronologie">
              <span class="point-chronologie"></span>
              <div class="contenu-etape">
                <div class="ligne-etape">
                  <StatutBadge :statut="h.nouveauStatut" />
                  <span v-if="h.ancienStatut" class="repere fleche">
                    depuis « {{ libelleStatut(h.ancienStatut) }} »
                  </span>
                </div>
                <p class="repere date-etape">{{ formatDateHeure(h.dateChangement) }} · {{ h.modifiePar }}</p>
              </div>
            </li>
          </ol>
        </div>
      </div>
    </template>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { getCandidatureDetail, changerStatut } from '../services/api'
import { STATUTS, libelleStatut } from '../services/statuts'
import StatutBadge from '../components/StatutBadge.vue'

const route = useRoute()

const dossier = ref(null)
const chargement = ref(true)
const erreurChargement = ref('')

const nouveauStatutChoisi = ref('')
const enCoursChangement = ref(false)
const erreurChangement = ref('')

onMounted(chargerDossier)

async function chargerDossier() {
  chargement.value = true
  erreurChargement.value = ''
  try {
    dossier.value = await getCandidatureDetail(route.params.id)
    nouveauStatutChoisi.value = dossier.value.statutActuel
  } catch (e) {
    if (e?.response?.status === 401 || e?.response?.status === 403) {
      erreurChargement.value = 'Accès réservé au service RH. Veuillez vous reconnecter.'
    } else {
      erreurChargement.value = "Dossier introuvable ou API backend non démarrée."
    }
  } finally {
    chargement.value = false
  }
}

async function appliquerChangement() {
  erreurChangement.value = ''
  enCoursChangement.value = true
  try {
    dossier.value = await changerStatut(route.params.id, nouveauStatutChoisi.value)
  } catch (e) {
    erreurChangement.value = "Le changement d'état n'a pas pu être enregistré."
  } finally {
    enCoursChangement.value = false
  }
}

function formatDateHeure(iso) {
  return new Date(iso).toLocaleString('fr-FR', { day: '2-digit', month: 'short', year: 'numeric', hour: '2-digit', minute: '2-digit' })
}
</script>

<style scoped>
.page-detail { max-width: 900px; }
.retour { font-family: var(--font-mono); font-size: 0.8rem; color: var(--ardoise-doux); }

.entete-dossier {
  display: flex;
  align-items: flex-start;
  justify-content: space-between;
  margin: 14px 0 34px;
  gap: 16px;
}
.entete-dossier h1 { font-size: 1.9rem; margin: 6px 0 6px; }
.contact { color: var(--ardoise-doux); margin: 0; }

.mise-en-page {
  display: grid;
  grid-template-columns: 1fr 1.3fr;
  gap: 22px;
  align-items: start;
}
@media (max-width: 780px) { .mise-en-page { grid-template-columns: 1fr; } }

.bloc-changement, .bloc-historique { padding: 26px; }
.bloc-changement h2, .bloc-historique h2 { font-size: 1.15rem; margin-bottom: 6px; }

.champ { display: flex; flex-direction: column; gap: 6px; margin: 18px 0 16px; }
.champ label { font-size: 0.85rem; font-weight: 600; }
select {
  border: 1px solid var(--ligne);
  border-radius: var(--rayon);
  padding: 10px 12px;
  font-family: var(--font-texte);
  font-size: 0.95rem;
  background: var(--fond);
  color: var(--ardoise);
}
select:focus { outline: 2px solid var(--indigo); outline-offset: 1px; }

.msg-erreur { color: var(--danger); font-size: 0.82rem; margin: 0 0 12px; }

.etat { color: var(--ardoise-doux); }
.etat-erreur { color: var(--danger); }

/* Chronologie */
.chronologie { list-style: none; margin: 20px 0 0; padding: 0; position: relative; }
.etape-chronologie {
  position: relative;
  padding-left: 24px;
  padding-bottom: 22px;
  border-left: 2px solid var(--ligne);
  margin-left: 5px;
}
.etape-chronologie:last-child { border-color: transparent; padding-bottom: 0; }
.point-chronologie {
  position: absolute;
  left: -7px;
  top: 2px;
  width: 12px; height: 12px;
  border-radius: 50%;
  background: var(--indigo);
  border: 2px solid var(--papier);
}
.ligne-etape { display: flex; align-items: center; gap: 10px; margin-bottom: 6px; flex-wrap: wrap; }
.fleche { font-style: italic; }
.date-etape { margin: 0; }
</style>
