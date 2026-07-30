using System.ComponentModel.DataAnnotations;

namespace TrajetRH.Models;

/// <summary>Un dossier de candidature suivi par le service RH.</summary>
public class Candidature
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Nom { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Prenom { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(30)]
    public string? Telephone { get; set; }

    [Required, MaxLength(150)]
    public string Poste { get; set; } = string.Empty;

    public DateTime DateSoumission { get; set; } = DateTime.UtcNow;

    /// <summary>État courant du dossier (dénormalisé pour un affichage rapide en liste).</summary>
    public StatutCandidature StatutActuel { get; set; } = StatutCandidature.EnCoursEtude;

    public List<HistoriqueStatut> Historique { get; set; } = new();
}
