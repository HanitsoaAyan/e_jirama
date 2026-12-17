using System.ComponentModel.DataAnnotations;

namespace e_JIRAMA.Models;

public class FactureCreateViewModel
{
    [Required(ErrorMessage = "Choisis le client.")]
    public string UtilisateurId { get; set; } = string.Empty;

    [Range(1, 12)]
    public int Mois { get; set; } = DateTime.Now.Month;

    public int Annee { get; set; } = DateTime.Now.Year;
    public decimal ElectriciteAncienIndex { get; set; }
    public decimal ElectriciteNouvelIndex { get; set; }
    public decimal ElectricitePrixUnitaire { get; set; } = 130;
    public decimal EauAncienIndex { get; set; }
    public decimal EauNouvelIndex { get; set; }
    public decimal EauPrixUnitaire { get; set; } = 360;
    public decimal Redevance { get; set; } = 1000;
    public decimal Taxes { get; set; } = 325;
}
