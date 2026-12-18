using Microsoft.AspNetCore.Identity;

namespace e_JIRAMA.Models;

public class ApplicationUser : IdentityUser
{
    public string NomComplet { get; set; } = string.Empty;
    public string Quartier { get; set; } = string.Empty;
    public string? AvertissementMotif { get; set; }
    public DateTime? AvertissementDate { get; set; }
    public DateTime? AvertissementLimite { get; set; }
}
