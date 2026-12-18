using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using e_JIRAMA.Data;
using e_JIRAMA.Models;
using e_JIRAMA.Services;

namespace e_JIRAMA.Controllers;

[Authorize(Roles = "Client,JIRAMA")]
public class SignalementsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _environnement;
    private readonly ServiceNotifications _notifications;

    public SignalementsController(ApplicationDbContext db, IWebHostEnvironment environnement, ServiceNotifications notifications)
    {
        _db = db;
        _environnement = environnement;
        _notifications = notifications;
    }

    [Authorize(Roles = "Client")]
    [HttpGet]
    public IActionResult Create()
    {
        return View(new SignalementCreateViewModel());
    }

    [Authorize(Roles = "Client")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SignalementCreateViewModel model)
    {
        string? cheminPhoto = null;

        if (model.Photo is not null && model.Photo.Length > 0)
        {
            var extensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var extension = Path.GetExtension(model.Photo.FileName).ToLowerInvariant();
            if (!extensions.Contains(extension))
            {
                ModelState.AddModelError(nameof(model.Photo), "La photo doit être en JPG, PNG ou WebP.");
            }
            else if (model.Photo.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError(nameof(model.Photo), "La photo ne doit pas dépasser 5 Mo.");
            }
            else
            {
                var dossier = Path.Combine(_environnement.WebRootPath, "uploads", "signalements");
                Directory.CreateDirectory(dossier);
                var nomFichier = $"{Guid.NewGuid():N}{extension}";
                var cheminComplet = Path.Combine(dossier, nomFichier);
                await using var flux = new FileStream(cheminComplet, FileMode.Create);
                await model.Photo.CopyToAsync(flux);
                var projet = Directory.GetParent(_environnement.ContentRootPath)?.FullName;
                if (projet is not null && Directory.Exists(Path.Combine(projet, "wwwroot")))
                {
                    var dossierSource = Path.Combine(projet, "wwwroot", "uploads", "signalements");
                    Directory.CreateDirectory(dossierSource);
                    System.IO.File.Copy(Path.Combine(dossier, nomFichier), Path.Combine(dossierSource, nomFichier), true);
                }
                cheminPhoto = $"/uploads/signalements/{nomFichier}";
            }
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var signalement = new Signalement
        {
            Type = model.Type,
            Quartier = model.Quartier,
            Description = model.Description,
            Lieu = model.Lieu,
            Photo = cheminPhoto,
            Statut = "Reçu",
            DateCreation = DateTime.UtcNow,
            UtilisateurId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty
        };

        _db.Signalements.Add(signalement);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? statut)
    {
        if (User.IsInRole("JIRAMA"))
        {
            var requete = _db.Signalements.Include(s => s.Utilisateur).AsQueryable();
            if (!string.IsNullOrWhiteSpace(statut))
            {
                requete = requete.Where(s => s.Statut == statut);
            }
            var tous = await requete.OrderByDescending(s => s.DateCreation).ToListAsync();
            ViewData["StatutRecherche"] = statut;
            return View(tous);
        }

        var utilisateurId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var signalements = await _db.Signalements
            .Where(s => s.UtilisateurId == utilisateurId)
            .OrderByDescending(s => s.DateCreation)
            .ToListAsync();
        return View(signalements);
    }

    [Authorize(Roles = "JIRAMA")]
    [HttpGet]
    public async Task<IActionResult> Repondre(int id)
    {
        var signalement = await _db.Signalements.Include(s => s.Utilisateur).FirstOrDefaultAsync(s => s.Id == id);
        if (signalement is null)
        {
            return NotFound();
        }
        return View(signalement);
    }

    [Authorize(Roles = "JIRAMA")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Repondre(int id, string statut, string? reponse, DateOnly? dateReparationPrevue)
    {
        var signalement = await _db.Signalements.FirstOrDefaultAsync(s => s.Id == id);
        if (signalement is null)
        {
            return NotFound();
        }

        signalement.Statut = statut;
        if (!string.IsNullOrWhiteSpace(reponse))
        {
            signalement.Reponse = reponse.Trim();
        }
        signalement.DateReparationPrevue = dateReparationPrevue;
        await _db.SaveChangesAsync();
        await _notifications.SignalementMisAJour(signalement);
        return RedirectToAction(nameof(Index));
    }
}
