namespace e_JIRAMA.Models;

public class ServiceJirama
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly? HeureDebut { get; set; }
    public TimeOnly? HeureFin { get; set; }
    public string Cause { get; set; } = string.Empty;
    public string Lieu { get; set; } = string.Empty;
    public string Equipe { get; set; } = string.Empty;
    public string Statut { get; set; } = string.Empty;
}