namespace e_JIRAMA.Models;

public class Equipe
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public bool Disponible { get; set; }
    public string? Lieu { get; set; }
}