using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using e_JIRAMA.Data;
using e_JIRAMA.Models;

namespace e_JIRAMA.Controllers;

[Authorize(Roles = "JIRAMA")]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _db;

    public DashboardController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var modele = new DashboardViewModel
        {
            PlaintesTotal = await _db.Plaintes.CountAsync(),
            PlaintesRecues = await _db.Plaintes.CountAsync(p => p.Statut == "Reçu"),
            PlaintesEnCours = await _db.Plaintes.CountAsync(p => p.Statut == "En cours"),
            PlaintesResolues = await _db.Plaintes.CountAsync(p => p.Statut == "Résolu"),
            SignalementsTotal = await _db.Signalements.CountAsync(),
            SignalementsRecus = await _db.Signalements.CountAsync(s => s.Statut == "Reçu"),
            SignalementsEnCours = await _db.Signalements.CountAsync(s => s.Statut == "Repéré par la JIRAMA" || s.Statut == "En évaluation" || s.Statut == "En cours de réparation"),
            SignalementsRepares = await _db.Signalements.CountAsync(s => s.Statut == "Réparé"),
            FacturesTotal = await _db.Factures.CountAsync(),
            FacturesAPayer = await _db.Factures.CountAsync(f => f.Statut == "À payer"),
            FacturesPayees = await _db.Factures.CountAsync(f => f.Statut == "Payée"),
            MontantAPayer = await _db.Factures.Where(f => f.Statut == "À payer").SumAsync(f => f.NetAPayer),
            MontantPaye = await _db.Factures.Where(f => f.Statut == "Payée").SumAsync(f => f.Total),
            CoupuresTotal = await _db.Coupures.CountAsync(),
            ServicesTotal = await _db.Services.CountAsync(),
            EquipesDisponibles = await _db.Equipes.CountAsync(e => e.Disponible),
            EquipesEnService = await _db.Equipes.CountAsync(e => !e.Disponible),
            DernieresPlaintes = await _db.Plaintes.OrderByDescending(p => p.DateCreation).Take(5).ToListAsync(),
            DerniersSignalements = await _db.Signalements.OrderByDescending(s => s.DateCreation).Take(5).ToListAsync(),
            DernieresFactures = await _db.Factures.Include(f => f.Utilisateur).OrderByDescending(f => f.Annee).ThenByDescending(f => f.Mois).Take(5).ToListAsync()
        };

        modele.CoupuresElectricite = await _db.Coupures.CountAsync(x => x.Type == "Électricité");
        modele.CoupuresEau = await _db.Coupures.CountAsync(x => x.Type == "Eau");
        var factures = await _db.Factures.OrderBy(f => f.Annee).ThenBy(f => f.Mois).ToListAsync();
        var culture = new System.Globalization.CultureInfo("fr-FR");
        modele.FacturesParMois = factures
            .GroupBy(f => new { f.Annee, f.Mois })
            .Select(g => new StatistiqueMois
            {
                Libelle = new DateTime(g.Key.Annee, g.Key.Mois, 1).ToString("MMM yyyy", culture),
                Montant = g.Sum(f => f.Total),
                Nombre = g.Count(),
                Electricite = g.Sum(f => f.ElectriciteConsommation),
                Eau = g.Sum(f => f.EauConsommation)
            })
            .ToList();

        return View(modele);
    }
}
