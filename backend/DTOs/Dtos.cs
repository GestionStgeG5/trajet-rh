using TrajetRH.Models;

namespace TrajetRH.DTOs;

public class LoginDto
{
    public string Email { get; set; } = string.Empty;
    public string MotDePasse { get; set; } = string.Empty;
}

public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string NomComplet { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

public class ChangerStatutDto
{
    public StatutCandidature Statut { get; set; }
}

public class CandidatureListeDto
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Poste { get; set; } = string.Empty;
    public DateTime DateSoumission { get; set; }
    public StatutCandidature StatutActuel { get; set; }
}

public class HistoriqueStatutDto
{
    public int Id { get; set; }
    public StatutCandidature? AncienStatut { get; set; }
    public StatutCandidature NouveauStatut { get; set; }
    public DateTime DateChangement { get; set; }
    public string ModifiePar { get; set; } = string.Empty;
}

/// <summary>Détail complet d'un dossier, avec son historique horodaté.</summary>
public class CandidatureDetailDto
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telephone { get; set; }
    public string Poste { get; set; } = string.Empty;
    public DateTime DateSoumission { get; set; }
    public StatutCandidature StatutActuel { get; set; }
    public List<HistoriqueStatutDto> Historique { get; set; } = new();
}
