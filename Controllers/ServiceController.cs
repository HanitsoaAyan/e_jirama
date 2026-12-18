using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using e_JIRAMA.Data;
using e_JIRAMA.Models;

namespace e_JIRAMA.Controllers;

public class ServiceController : Controller
{
    private readonly ApplicationDbContext _db;

    public ServiceController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? type, string? recherche)
    {
        var coupures = _db.Coupures.AsQueryable();
        var services = _db.Services.AsQueryable();

        if (type == "electricite")
        {
            coupures = coupures.Where(c => c.Type == "Électricité");
        }
        else if (type == "eau")
        {
            coupures = coupures.Where(c => c.Type == "Eau");
        }

        if (!string.IsNullOrWhiteSpace(recherche))
        {
            var mot = recherche.Trim();
            coupures = coupures.Where(c =>
                EF.Functions.ILike(c.Quartier, $"%{mot}%") ||
                EF.Functions.ILike(c.Endroit, $"%{mot}%"));
            services = services.Where(s =>
                EF.Functions.ILike(s.Lieu, $"%{mot}%") ||
                EF.Functions.ILike(s.Cause, $"%{mot}%"));
        }

        var modele = new ServicesViewModel
        {
            Coupures = type is "reparations" or "equipes"
                ? new List<Coupure>()
                : await coupures.OrderByDescending(c => c.Date).ToListAsync(),
            Services = type is "electricite" or "eau" or "equipes"
                ? new List<ServiceJirama>()
                : await services.OrderBy(s => s.Date).ThenBy(s => s.HeureDebut).ToListAsync(),
            Equipes = string.IsNullOrWhiteSpace(recherche)
                ? await _db.Equipes.OrderBy(e => e.Id).ToListAsync()
                : await _db.Equipes
                    .Where(e => EF.Functions.ILike(e.Nom, $"%{recherche.Trim()}%") || (e.Lieu != null && EF.Functions.ILike(e.Lieu, $"%{recherche.Trim()}%")))
                    .OrderBy(e => e.Id).ToListAsync()
        };

        ViewData["TypeFiltre"] = type;
        ViewData["Recherche"] = recherche;
        return View(modele);
    }
}
