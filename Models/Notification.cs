namespace e_JIRAMA.Models;

public class Notification
{
    public int Id { get; set; }
    public string UtilisateurId { get; set; } = string.Empty;
    public ApplicationUser? Utilisateur { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Titre { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Lien { get; set; } = "/";
    public bool Lue { get; set; }
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
}
