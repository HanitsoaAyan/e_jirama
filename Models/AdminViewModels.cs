namespace e_JIRAMA.Models;

public class AdminDashboardViewModel
{
    public int Coupures { get; set; }
    public int Services { get; set; }
    public int Equipes { get; set; }
    public int EquipesDisponibles { get; set; }
    public int Plaintes { get; set; }
    public int PlaintesRecues { get; set; }
    public int Signalements { get; set; }
    public int SignalementsRecus { get; set; }
    public int Factures { get; set; }
    public int FacturesAPayer { get; set; }
    public int Utilisateurs { get; set; }
    public int Clients { get; set; }
}

public class AdminUtilisateurViewModel
{
    public ApplicationUser Utilisateur { get; set; } = new();
    public List<string> Roles { get; set; } = new();
    public int Factures { get; set; }
    public int Signalements { get; set; }
    public int Plaintes { get; set; }
}
