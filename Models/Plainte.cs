namespace e_JIRAMA.Models;

public class Plainte
{
    public int Id {get; set;}
    public string Ticket { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool Anonyme { get; set; }
    public string? Email { get; set; }
    public string? Telephone { get; set; }
    public string Statut { get; set; } = "Reçu";
    public string? Reponse { get; set; }
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
    public string? UtilisateurId { get; set; }
    public ApplicationUser? Utilisateur { get; set; }

}