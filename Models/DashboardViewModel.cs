namespace e_JIRAMA.Models;

public class DashboardViewModel
{
    public int PlaintesTotal { get; set; }
    public int PlaintesRecues { get; set; }
    public int PlaintesEnCours { get; set; }
    public int PlaintesResolues { get; set; }
    public int SignalementsTotal { get; set; }
    public int SignalementsRecus { get; set; }
    public int SignalementsEnCours { get; set; }
    public int SignalementsRepares { get; set; }
    public int FacturesTotal { get; set; }
    public int FacturesAPayer { get; set; }
    public int FacturesPayees { get; set; }
    public decimal MontantAPayer { get; set; }
    public decimal MontantPaye { get; set; }
    public int CoupuresTotal { get; set; }
    public int ServicesTotal { get; set; }
    public int EquipesDisponibles { get; set; }
    public int EquipesEnService { get; set; }
    public List<Plainte> DernieresPlaintes { get; set; } = new();
    public List<Signalement> DerniersSignalements { get; set; } = new();
    public List<Facture> DernieresFactures { get; set; } = new();
    public int CoupuresElectricite { get; set; }
    public int CoupuresEau { get; set; }
    public List<StatistiqueMois> FacturesParMois { get; set; } = new();
}

public class StatistiqueMois
{
    public string Libelle { get; set; } = string.Empty;
    public decimal Montant { get; set; }
    public int Nombre { get; set; }
    public decimal Electricite { get; set; }
    public decimal Eau { get; set; }
}
