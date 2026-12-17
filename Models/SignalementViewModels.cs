using System.ComponentModel.DataAnnotations;

namespace e_JIRAMA.Models;

public class SignalementCreateViewModel
{
    [Required(ErrorMessage = "Écris le type de signalement.")]
    public string Type { get; set; } = string.Empty;

    [Required(ErrorMessage = "Indique le quartier du problème.")]
    public string Quartier { get; set; } = string.Empty;

    [Required(ErrorMessage = "Décris le problème.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Indique le lieu précis.")]
    public string Lieu { get; set; } = string.Empty;

    public IFormFile? Photo { get; set; }
}
