namespace e_JIRAMA.Models;

public class Signalement
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Quartier { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Lieu { get; set; } = string.Empty;
    public string? Photo { get; set; }
    public string Statut { get; set; } = "Reçu";
    public string? Reponse { get; set; }
    public DateOnly? DateReparationPrevue { get; set; }
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
    public string UtilisateurId { get; set; } = string.Empty;
    public ApplicationUser? Utilisateur { get; set; }
}
