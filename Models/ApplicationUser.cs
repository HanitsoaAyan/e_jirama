using Microsoft.AspNetCore.Identity;

namespace e_JIRAMA.Models;

public class ApplicationUser : IdentityUser
{
    public string NomComplet { get; set; } = string.Empty;
    public string Quartier { get; set; } = string.Empty;
}