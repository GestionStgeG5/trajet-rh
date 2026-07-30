<template>
  <div class="conteneur">
    <span class="repere">{{ candidatures.length }} dossier(s)</span>
    <h1>Dossiers de candidature</h1>
    <p class="intro">Sélectionnez un dossier pour consulter son détail et faire évoluer son état.</p>

    <p v-if="chargement" class="etat">Chargement…</p>
    <p v-else-if="erreur" class="etat etat-erreur">{{ erreur }}</p>

    <div v-else class="carte tableau-wrapper">
      <table class="tableau-dossiers">
        <thead>
          <tr>
            <th>Candidat</th>
            <th>Poste</th>
            <th>Déposé le</th>
            <th>État actuel</th>
          </tr>
        </thead>
        <tbody>
          <tr
            v-for="c in candidatures" :key="c.id"
            class="ligne-cliquable"
            @click="$router.push(`/dossiers/${c.id}`)"
          >
            <td class="cell-nom">{{ c.prenom }} {{ c.nom }}</td>
            <td>{{ c.poste }}</td>
            <td class="repere">{{ formatDate(c.dateSoumission) }}</td>
            <td><StatutBadge :statut="c.statutActuel" /></td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { getCandidatures } from '../services/api'
import StatutBadge from '../components/StatutBadge.vue'

const candidatures = ref([])
const chargement = ref(true)
const erreur = ref('')

onMounted(async () => {
  try {
    candidatures.value = await getCandidatures()
  } catch (e) {
    erreur.value = "Impossible de charger les dossiers. Vérifiez que l'API backend est démarrée."
  } finally {
    chargement.value = false
  }
})

function formatDate(iso) {
  return new Date(iso).toLocaleDateString('fr-FR', { day: '2-digit', month: 'short', year: 'numeric' })
}
</script>

<style scoped>
.conteneur h1 { font-size: 1.9rem; margin: 8px 0 8px; }
.intro { color: var(--ardoise-doux); margin: 0 0 30px; }
.etat { color: var(--ardoise-doux); }
.etat-erreur { color: var(--danger); }

.tableau-wrapper { overflow-x: auto; }
.tableau-dossiers { width: 100%; border-collapse: collapse; font-size: 0.9rem; }
.tableau-dossiers th {
  text-align: left;
  font-family: var(--font-mono);
  font-size: 0.72rem;
  letter-spacing: 0.05em;
  text-transform: uppercase;
  color: var(--ardoise-doux);
  padding: 14px 18px;
  border-bottom: 1px solid var(--ligne);
}
.tableau-dossiers td { padding: 14px 18px; border-bottom: 1px solid var(--ligne); }
.tableau-dossiers tr:last-child td { border-bottom: none; }
.ligne-cliquable { cursor: pointer; transition: background 0.12s ease; }
.ligne-cliquable:hover { background: var(--fond); }
.cell-nom { font-weight: 600; }
</style>
