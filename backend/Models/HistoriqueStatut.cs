namespace TrajetRH.Models;

/// <summary>
/// Une ligne d'historique horodatée : trace chaque changement d'état
/// d'un dossier de candidature, pour en garder l'évolution complète.
/// </summary>
public class HistoriqueStatut
{
    public int Id { get; set; }

    public int CandidatureId { get; set; }
    public Candidature? Candidature { get; set; }

    public StatutCandidature? AncienStatut { get; set; } // null pour la toute première entrée (création du dossier)
    public StatutCandidature NouveauStatut { get; set; }

    public DateTime DateChangement { get; set; } = DateTime.UtcNow;

    /// <summary>Nom du membre RH ayant effectué le changement (traçabilité).</summary>
    public string ModifiePar { get; set; } = string.Empty;
}
