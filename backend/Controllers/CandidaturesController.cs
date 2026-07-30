using System.Security.Claims;
using TrajetRH.Data;
using TrajetRH.DTOs;
using TrajetRH.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace TrajetRH.Controllers;

/// <summary>
/// Gestion des dossiers de candidature par le service RH : consultation,
/// détail avec historique, et changement d'état (horodaté à chaque fois).
/// </summary>
[ApiController]
[Route("api/candidatures")]
[Authorize(Roles = "RH,Admin")]
public class CandidaturesController : ControllerBase
{
    private readonly AppDbContext _db;

    public CandidaturesController(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>GET /api/candidatures — liste de tous les dossiers.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CandidatureListeDto>>> ObtenirToutes()
    {
        var candidatures = await _db.Candidatures
            .OrderByDescending(c => c.DateSoumission)
            .Select(c => new CandidatureListeDto
            {
                Id = c.Id,
                Nom = c.Nom,
                Prenom = c.Prenom,
                Email = c.Email,
                Poste = c.Poste,
                DateSoumission = c.DateSoumission,
                StatutActuel = c.StatutActuel
            })
            .ToListAsync();

        return Ok(candidatures);
    }

    /// <summary>GET /api/candidatures/{id} — détail d'un dossier, avec son historique horodaté complet.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CandidatureDetailDto>> ObtenirDetail(int id)
    {
        var candidature = await _db.Candidatures
            .Include(c => c.Historique)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (candidature is null) return NotFound(new { message = "Dossier introuvable." });

        return Ok(VersDetailDto(candidature));
    }

    /// <summary>
    /// PUT /api/candidatures/{id}/statut — change l'état du dossier et ajoute
    /// automatiquement une ligne d'historique horodatée (traçabilité complète).
    /// </summary>
    [HttpPut("{id:int}/statut")]
    public async Task<ActionResult<CandidatureDetailDto>> ChangerStatut(int id, ChangerStatutDto dto)
    {
        var candidature = await _db.Candidatures
            .Include(c => c.Historique)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (candidature is null) return NotFound(new { message = "Dossier introuvable." });

        var nomUtilisateur = User.FindFirstValue(ClaimTypes.Name) ?? "Utilisateur inconnu";
        var ancienStatut = candidature.StatutActuel;

        candidature.StatutActuel = dto.Statut;

        var ligneHistorique = new HistoriqueStatut
        {
            CandidatureId = candidature.Id,
            AncienStatut = ancienStatut,
            NouveauStatut = dto.Statut,
            DateChangement = DateTime.UtcNow,
            ModifiePar = nomUtilisateur
        };
        _db.HistoriqueStatuts.Add(ligneHistorique);

        await _db.SaveChangesAsync();

        // Recharge propre pour renvoyer l'historique à jour, trié.
        var candidatureMiseAJour = await _db.Candidatures
            .Include(c => c.Historique)
            .FirstAsync(c => c.Id == id);

        return Ok(VersDetailDto(candidatureMiseAJour));
    }

    private static CandidatureDetailDto VersDetailDto(Candidature c) => new()
    {
        Id = c.Id,
        Nom = c.Nom,
        Prenom = c.Prenom,
        Email = c.Email,
        Telephone = c.Telephone,
        Poste = c.Poste,
        DateSoumission = c.DateSoumission,
        StatutActuel = c.StatutActuel,
        Historique = c.Historique
            .OrderByDescending(h => h.DateChangement)
            .Select(h => new HistoriqueStatutDto
            {
                Id = h.Id,
                AncienStatut = h.AncienStatut,
                NouveauStatut = h.NouveauStatut,
                DateChangement = h.DateChangement,
                ModifiePar = h.ModifiePar
            })
            .ToList()
    };
}
