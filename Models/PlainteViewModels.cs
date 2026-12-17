using System.ComponentModel.DataAnnotations;

namespace e_JIRAMA.Models;

public class PlainteCreateViewModel
{
    [Required(ErrorMessage = "Choisis le type de plainte.")]
    public string Type { get; set; } = string.Empty;

    [Required(ErrorMessage = "Décris le problème.")]
    public string Description { get; set; } = string.Empty;

    public bool Anonyme { get; set; }
}
