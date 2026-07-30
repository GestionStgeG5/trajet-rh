// Alignés avec l'enum StatutCandidature du backend (.NET), sérialisé en texte.
export const STATUTS = [
  { valeur: 'EnCoursEtude', libelle: "En cours d'étude" },
  { valeur: 'EntretienPlanifie', libelle: 'Entretien planifié' },
  { valeur: 'Acceptee', libelle: 'Acceptée' },
  { valeur: 'Refusee', libelle: 'Refusée' }
]

export function libelleStatut(valeur) {
  if (!valeur) return '—'
  return STATUTS.find(s => s.valeur === valeur)?.libelle || valeur
}
