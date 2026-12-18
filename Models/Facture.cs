namespace e_JIRAMA.Models;

public class Facture
{
    public int Id { get; set; }
    public string Numero { get; set; } = string.Empty;
    public int Mois { get; set; }
    public int Annee { get; set; }
    public DateOnly DateEdition { get; set; }
    public DateOnly DateLimitePaiement { get; set; }
    public decimal ElectriciteAncienIndex { get; set; }
    public decimal ElectriciteNouvelIndex { get; set; }
    public decimal ElectriciteConsommation { get; set; }
    public decimal ElectricitePrixUnitaire { get; set; }
    public decimal ElectriciteMontant { get; set; }
    public decimal EauAncienIndex { get; set; }
    public decimal EauNouvelIndex { get; set; }
    public decimal EauConsommation { get; set; }
    public decimal EauPrixUnitaire { get; set; }
    public decimal EauMontant { get; set; }
    public decimal Redevance { get; set; }
    public decimal Taxes { get; set; }
    public decimal Total { get; set; }
    public decimal DejaPaye { get; set; }
    public decimal NetAPayer { get; set; }
    public string Statut { get; set; } = "À payer";
    public string? MoyenPaiement { get; set; }
    public DateTime? DatePaiement { get; set; }
    public bool SupprimeeJirama { get; set; }
    public bool SupprimeeClient { get; set; }
    public string UtilisateurId { get; set; } = string.Empty;
    public ApplicationUser? Utilisateur { get; set; }
}
