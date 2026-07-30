<template>
  <span class="badge-statut" :class="`statut-${statut}`">{{ libelleStatut(statut) }}</span>
</template>

<script setup>
import { libelleStatut } from '../services/statuts'

defineProps({
  statut: { type: String, default: null }
})
</script>

<style scoped>
.badge-statut {
  display: inline-block;
  font-family: var(--font-mono);
  font-size: 0.72rem;
  letter-spacing: 0.02em;
  padding: 4px 10px;
  border-radius: 999px;
  white-space: nowrap;
  border: 1px solid transparent;
}
.statut-EnCoursEtude      { background: var(--indigo-doux); color: var(--indigo); border-color: #C7CCEA; }
.statut-EntretienPlanifie { background: var(--ambre-doux); color: #92600F; border-color: #E7CFA0; }
.statut-Acceptee          { background: var(--succes-doux); color: var(--succes); border-color: #BFDBC9; }
.statut-Refusee           { background: var(--danger-doux); color: var(--danger); border-color: #EFCBBF; }
</style>
