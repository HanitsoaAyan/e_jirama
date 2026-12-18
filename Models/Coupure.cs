namespace e_JIRAMA.Models;

public class Coupure
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Annonce { get; set; } = string.Empty;
    public string Motif { get; set; } = "Non précisé";
    public DateOnly Date { get; set; }
    public TimeOnly? HeureDebut { get; set; }
    public TimeOnly? HeureFin { get; set; }
    public string Quartier { get; set; } = string.Empty;
    public string Endroit { get; set; } = string.Empty;
    public string Etat { get; set; } = string.Empty;
}