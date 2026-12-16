using System.ComponentModel.DataAnnotations;

namespace e_JIRAMA.Models;

public class InscriptionViewModel
{
    [Required(ErrorMessage = "Le nom complet est obligatoire.")]
    public string NomComplet { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'email est obligatoire.")]
    [EmailAddress(ErrorMessage = "Email invalide.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le téléphone est obligatoire.")]
    public string Telephone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le quartier est obligatoire.")]
    public string Quartier { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
    [DataType(DataType.Password)]
    public string MotDePasse { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirme le mot de passe.")]
    [DataType(DataType.Password)]
    [Compare(nameof(MotDePasse), ErrorMessage = "Les mots de passe ne correspondent pas.")]
    public string Confirmation { get; set; } = string.Empty;
}

public class ConnexionViewModel
{
    [Required(ErrorMessage = "L'email est obligatoire.")]
    [EmailAddress(ErrorMessage = "Email invalide.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
    [DataType(DataType.Password)]
    public string MotDePasse { get; set; } = string.Empty;

    public bool SeSouvenir { get; set; }
}
