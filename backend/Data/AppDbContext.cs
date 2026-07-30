using TrajetRH.Models;
using Microsoft.EntityFrameworkCore;

namespace TrajetRH.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Candidature> Candidatures => Set<Candidature>();
    public DbSet<HistoriqueStatut> HistoriqueStatuts => Set<HistoriqueStatut>();
    public DbSet<Utilisateur> Utilisateurs => Set<Utilisateur>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<HistoriqueStatut>()
            .HasOne(h => h.Candidature)
            .WithMany(c => c.Historique)
            .HasForeignKey(h => h.CandidatureId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Candidature>().HasData(
            new Candidature
            {
                Id = 1, Nom = "Ben Salah", Prenom = "Yassine", Email = "yassine.bensalah@example.com",
                Telephone = "+216 22 345 678", Poste = "Développeur Full-Stack Vue.js / .NET",
                DateSoumission = new DateTime(2026, 7, 10, 9, 30, 0, DateTimeKind.Utc),
                StatutActuel = StatutCandidature.EntretienPlanifie
            },
            new Candidature
            {
                Id = 2, Nom = "Trabelsi", Prenom = "Nour", Email = "nour.trabelsi@example.com",
                Telephone = "+216 55 987 321", Poste = "Ingénieur QA Automatisation",
                DateSoumission = new DateTime(2026, 7, 12, 14, 15, 0, DateTimeKind.Utc),
                StatutActuel = StatutCandidature.EnCoursEtude
            },
            new Candidature
            {
                Id = 3, Nom = "Gharbi", Prenom = "Mehdi", Email = "mehdi.gharbi@example.com",
                Telephone = null, Poste = "Développeur Full-Stack Vue.js / .NET",
                DateSoumission = new DateTime(2026, 7, 15, 11, 0, 0, DateTimeKind.Utc),
                StatutActuel = StatutCandidature.Acceptee
            },
            new Candidature
            {
                Id = 4, Nom = "Ayari", Prenom = "Salma", Email = "salma.ayari@example.com",
                Telephone = "+216 20 456 789", Poste = "Ingénieur QA Automatisation",
                DateSoumission = new DateTime(2026, 7, 18, 16, 45, 0, DateTimeKind.Utc),
                StatutActuel = StatutCandidature.Refusee
            }
        );

        // Historique horodaté de démonstration — montre l'évolution complète de chaque dossier.
        modelBuilder.Entity<HistoriqueStatut>().HasData(
            new HistoriqueStatut { Id = 1, CandidatureId = 1, AncienStatut = null, NouveauStatut = StatutCandidature.EnCoursEtude, DateChangement = new DateTime(2026, 7, 10, 9, 30, 0, DateTimeKind.Utc), ModifiePar = "Système (dépôt du dossier)" },
            new HistoriqueStatut { Id = 2, CandidatureId = 1, AncienStatut = StatutCandidature.EnCoursEtude, NouveauStatut = StatutCandidature.EntretienPlanifie, DateChangement = new DateTime(2026, 7, 14, 10, 5, 0, DateTimeKind.Utc), ModifiePar = "Sana Ben Youssef" },

            new HistoriqueStatut { Id = 3, CandidatureId = 2, AncienStatut = null, NouveauStatut = StatutCandidature.EnCoursEtude, DateChangement = new DateTime(2026, 7, 12, 14, 15, 0, DateTimeKind.Utc), ModifiePar = "Système (dépôt du dossier)" },

            new HistoriqueStatut { Id = 4, CandidatureId = 3, AncienStatut = null, NouveauStatut = StatutCandidature.EnCoursEtude, DateChangement = new DateTime(2026, 7, 15, 11, 0, 0, DateTimeKind.Utc), ModifiePar = "Système (dépôt du dossier)" },
            new HistoriqueStatut { Id = 5, CandidatureId = 3, AncienStatut = StatutCandidature.EnCoursEtude, NouveauStatut = StatutCandidature.EntretienPlanifie, DateChangement = new DateTime(2026, 7, 17, 9, 20, 0, DateTimeKind.Utc), ModifiePar = "Karim Trabelsi" },
            new HistoriqueStatut { Id = 6, CandidatureId = 3, AncienStatut = StatutCandidature.EntretienPlanifie, NouveauStatut = StatutCandidature.Acceptee, DateChangement = new DateTime(2026, 7, 22, 15, 40, 0, DateTimeKind.Utc), ModifiePar = "Sana Ben Youssef" },

            new HistoriqueStatut { Id = 7, CandidatureId = 4, AncienStatut = null, NouveauStatut = StatutCandidature.EnCoursEtude, DateChangement = new DateTime(2026, 7, 18, 16, 45, 0, DateTimeKind.Utc), ModifiePar = "Système (dépôt du dossier)" },
            new HistoriqueStatut { Id = 8, CandidatureId = 4, AncienStatut = StatutCandidature.EnCoursEtude, NouveauStatut = StatutCandidature.Refusee, DateChangement = new DateTime(2026, 7, 20, 11, 10, 0, DateTimeKind.Utc), ModifiePar = "Karim Trabelsi" }
        );

        // Comptes de démonstration RH / Admin.
        // Mots de passe : RH → "RH@2026"   |   Admin → "Admin@2026"
        modelBuilder.Entity<Utilisateur>().HasData(
            new Utilisateur
            {
                Id = 1, NomComplet = "Sana Ben Youssef", Email = "rh@technova.tn", Role = RoleUtilisateur.RH,
                MotDePasseHash = "DZlfVH+H4Qlnoofrdl9FCE44FsM12Uk/nEQRVHrlGps=",
                MotDePasseSel = "c2VlZC1yaC1zYWx0LTE2Yg=="
            },
            new Utilisateur
            {
                Id = 2, NomComplet = "Karim Trabelsi", Email = "admin@technova.tn", Role = RoleUtilisateur.Admin,
                MotDePasseHash = "36ESkD/y0q7fZLGVZ095WFVPNy7swzRp56U9EKHGa6Y=",
                MotDePasseSel = "c2VlZC1hZG1pbi1zYWx0MQ=="
            }
        );
    }
}
