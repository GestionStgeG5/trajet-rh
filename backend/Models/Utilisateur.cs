namespace TrajetRH.Models;

public class Utilisateur
{
    public int Id { get; set; }
    public string NomComplet { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string MotDePasseHash { get; set; } = string.Empty;
    public string MotDePasseSel { get; set; } = string.Empty;
    public RoleUtilisateur Role { get; set; }
}
