using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using e_JIRAMA.Data;
using e_JIRAMA.Models;
using e_JIRAMA.Services;

namespace e_JIRAMA.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _users;
    private readonly ServiceNotifications _notifications;

    public AdminController(ApplicationDbContext db, UserManager<ApplicationUser> users, ServiceNotifications notifications)
    {
        _db = db;
        _users = users;
        _notifications = notifications;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var modele = new AdminDashboardViewModel
        {
            Coupures = await _db.Coupures.CountAsync(),
            Services = await _db.Services.CountAsync(),
            Equipes = await _db.Equipes.CountAsync(),
            EquipesDisponibles = await _db.Equipes.CountAsync(e => e.Disponible),
            Plaintes = await _db.Plaintes.CountAsync(),
            PlaintesRecues = await _db.Plaintes.CountAsync(p => p.Statut == "Reçu"),
            Signalements = await _db.Signalements.CountAsync(),
            SignalementsRecus = await _db.Signalements.CountAsync(s => s.Statut == "Reçu"),
            Factures = await _db.Factures.CountAsync(),
            FacturesAPayer = await _db.Factures.CountAsync(f => f.Statut == "À payer"),
            Utilisateurs = await _users.Users.CountAsync(),
            Clients = (await _users.GetUsersInRoleAsync("Client")).Count
        };
        return View(modele);
    }

    [HttpGet]
    public async Task<IActionResult> Coupures()
    {
        return View(await _db.Coupures.OrderByDescending(c => c.Date).ThenBy(c => c.Type).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> CoupureForm(int? id)
    {
        if (id is null)
        {
            return View(new Coupure { Date = DateOnly.FromDateTime(DateTime.Now), Type = "Électricité", Etat = "Intervention en cours" });
        }
        var coupure = await _db.Coupures.FindAsync(id.Value);
        return coupure is null ? NotFound() : View(coupure);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CoupureEnregistrer(Coupure model)
    {
        if (!ModelState.IsValid)
        {
            return View("CoupureForm", model);
        }
        var nouvelle = model.Id == 0;
        if (nouvelle)
        {
            _db.Coupures.Add(model);
        }
        else
        {
            var coupure = await _db.Coupures.FindAsync(model.Id);
            if (coupure is null)
            {
                return NotFound();
            }
            coupure.Type = model.Type;
            coupure.Annonce = model.Annonce;
            coupure.Motif = model.Motif;
            coupure.Date = model.Date;
            coupure.HeureDebut = model.HeureDebut;
            coupure.HeureFin = model.HeureFin;
            coupure.Quartier = model.Quartier;
            coupure.Endroit = model.Endroit;
            coupure.Etat = model.Etat;
        }
        await _db.SaveChangesAsync();
        await _notifications.CoupureAnnoncee(model, nouvelle);
        return RedirectToAction(nameof(Coupures));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CoupureSupprimer(int id)
    {
        var coupure = await _db.Coupures.FindAsync(id);
        if (coupure is not null)
        {
            _db.Coupures.Remove(coupure);
            await _db.SaveChangesAsync();
            await _notifications.CoupureAnnulee(coupure);
        }
        return RedirectToAction(nameof(Coupures));
    }

    [HttpGet]
    public async Task<IActionResult> Services()
    {
        return View(await _db.Services.OrderByDescending(s => s.Date).ThenBy(s => s.HeureDebut).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> ServiceForm(int? id)
    {
        if (id is null)
        {
            return View(new ServiceJirama { Date = DateOnly.FromDateTime(DateTime.Now), Statut = "Programmé" });
        }
        var service = await _db.Services.FindAsync(id.Value);
        return service is null ? NotFound() : View(service);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ServiceEnregistrer(ServiceJirama model)
    {
        if (!ModelState.IsValid)
        {
            return View("ServiceForm", model);
        }
        var nouvelle = model.Id == 0;
        if (nouvelle)
        {
            _db.Services.Add(model);
        }
        else
        {
            var service = await _db.Services.FindAsync(model.Id);
            if (service is null)
            {
                return NotFound();
            }
            service.Date = model.Date;
            service.HeureDebut = model.HeureDebut;
            service.HeureFin = model.HeureFin;
            service.Cause = model.Cause;
            service.Lieu = model.Lieu;
            service.Equipe = model.Equipe;
            service.Statut = model.Statut;
        }
        await _db.SaveChangesAsync();
        await _notifications.ReparationAnnoncee(model, nouvelle);
        return RedirectToAction(nameof(Services));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ServiceSupprimer(int id)
    {
        var service = await _db.Services.FindAsync(id);
        if (service is not null)
        {
            _db.Services.Remove(service);
            await _db.SaveChangesAsync();
            await _notifications.ReparationAnnulee(service);
        }
        return RedirectToAction(nameof(Services));
    }

    [HttpGet]
    public async Task<IActionResult> Equipes()
    {
        return View(await _db.Equipes.OrderBy(e => e.Nom).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> EquipeForm(int? id)
    {
        if (id is null)
        {
            return View(new Equipe { Disponible = true });
        }
        var equipe = await _db.Equipes.FindAsync(id.Value);
        return equipe is null ? NotFound() : View(equipe);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EquipeEnregistrer(Equipe model)
    {
        if (!ModelState.IsValid)
        {
            return View("EquipeForm", model);
        }
        var nouvelle = model.Id == 0;
        if (nouvelle)
        {
            _db.Equipes.Add(model);
        }
        else
        {
            var equipe = await _db.Equipes.FindAsync(model.Id);
            if (equipe is null)
            {
                return NotFound();
            }
            equipe.Nom = model.Nom;
            equipe.Disponible = model.Disponible;
            equipe.Lieu = model.Lieu;
            model = equipe;
        }
        await _db.SaveChangesAsync();
        await _notifications.EquipeAnnoncee(model, nouvelle);
        return RedirectToAction(nameof(Equipes));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EquipeSupprimer(int id)
    {
        var equipe = await _db.Equipes.FindAsync(id);
        if (equipe is not null)
        {
            _db.Equipes.Remove(equipe);
            await _db.SaveChangesAsync();
            await _notifications.EquipeSupprimee(equipe);
        }
        return RedirectToAction(nameof(Equipes));
    }

    [HttpGet]
    public async Task<IActionResult> Plaintes()
    {
        return View(await _db.Plaintes.Include(p => p.Utilisateur).OrderByDescending(p => p.DateCreation).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> PlainteModifier(int id)
    {
        var plainte = await _db.Plaintes.Include(p => p.Utilisateur).FirstOrDefaultAsync(p => p.Id == id);
        return plainte is null ? NotFound() : View(plainte);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PlainteModifier(int id, string statut, string? reponse)
    {
        var plainte = await _db.Plaintes.FindAsync(id);
        if (plainte is null)
        {
            return NotFound();
        }
        plainte.Statut = statut;
        plainte.Reponse = string.IsNullOrWhiteSpace(reponse) ? null : reponse.Trim();
        await _db.SaveChangesAsync();
        await _notifications.PlainteMiseAJour(plainte);
        return RedirectToAction(nameof(Plaintes));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PlainteSupprimer(int id)
    {
        var plainte = await _db.Plaintes.FindAsync(id);
        if (plainte is not null)
        {
            _db.Plaintes.Remove(plainte);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Plaintes));
    }

    [HttpGet]
    public async Task<IActionResult> Signalements()
    {
        return View(await _db.Signalements.Include(s => s.Utilisateur).OrderByDescending(s => s.DateCreation).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> SignalementModifier(int id)
    {
        var signalement = await _db.Signalements.Include(s => s.Utilisateur).FirstOrDefaultAsync(s => s.Id == id);
        return signalement is null ? NotFound() : View(signalement);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SignalementModifier(int id, string statut, string? reponse, DateOnly? dateReparationPrevue)
    {
        var signalement = await _db.Signalements.FindAsync(id);
        if (signalement is null)
        {
            return NotFound();
        }
        signalement.Statut = statut;
        signalement.Reponse = string.IsNullOrWhiteSpace(reponse) ? null : reponse.Trim();
        signalement.DateReparationPrevue = dateReparationPrevue;
        await _db.SaveChangesAsync();
        await _notifications.SignalementMisAJour(signalement);
        return RedirectToAction(nameof(Signalements));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SignalementSupprimer(int id)
    {
        var signalement = await _db.Signalements.FindAsync(id);
        if (signalement is not null)
        {
            _db.Signalements.Remove(signalement);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Signalements));
    }

    [HttpGet]
    public async Task<IActionResult> Factures()
    {
        return View(await _db.Factures.Include(f => f.Utilisateur)
            .OrderBy(f => f.Utilisateur!.NomComplet).ThenByDescending(f => f.Annee).ThenByDescending(f => f.Mois)
            .ToListAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> FactureRestaurer(int id)
    {
        var facture = await _db.Factures.FindAsync(id);
        if (facture is not null)
        {
            facture.SupprimeeJirama = false;
            facture.SupprimeeClient = false;
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Factures));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> FactureSupprimer(int id)
    {
        var facture = await _db.Factures.FindAsync(id);
        if (facture is not null)
        {
            _db.Factures.Remove(facture);
            await _db.SaveChangesAsync();
            await _notifications.FactureSupprimee(facture);
        }
        return RedirectToAction(nameof(Factures));
    }

    [HttpGet]
    public async Task<IActionResult> Utilisateurs()
    {
        foreach (var expire in await _users.Users.Where(x => x.AvertissementLimite != null && x.AvertissementLimite < DateTime.UtcNow).ToListAsync())
        {
            await SupprimerCompte(expire);
        }
        var utilisateurs = await _users.Users.OrderBy(u => u.NomComplet).ToListAsync();
        var modele = new List<AdminUtilisateurViewModel>();
        foreach (var utilisateur in utilisateurs)
        {
            modele.Add(new AdminUtilisateurViewModel
            {
                Utilisateur = utilisateur,
                Roles = (await _users.GetRolesAsync(utilisateur)).ToList(),
                Factures = await _db.Factures.CountAsync(f => f.UtilisateurId == utilisateur.Id),
                Signalements = await _db.Signalements.CountAsync(s => s.UtilisateurId == utilisateur.Id),
                Plaintes = await _db.Plaintes.CountAsync(p => p.UtilisateurId == utilisateur.Id)
            });
        }
        ViewData["MonId"] = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return View(modele);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UtilisateurAvertir(string id, string motif)
    {
        var utilisateur = await _users.FindByIdAsync(id);
        if (utilisateur is null || string.IsNullOrWhiteSpace(motif) || await _users.IsInRoleAsync(utilisateur, "Admin"))
        {
            return RedirectToAction(nameof(Utilisateurs));
        }
        utilisateur.AvertissementMotif = motif.Trim();
        utilisateur.AvertissementDate = DateTime.UtcNow;
        utilisateur.AvertissementLimite = DateTime.UtcNow.AddDays(3);
        await _users.UpdateAsync(utilisateur);
        await _notifications.Notifier(utilisateur.Id, "Avertissement",
            "Avertissement : corrigez votre compte sous 3 jours",
            $"L'administration e-JIRAMA vous avertit : {motif.Trim()}. Vous avez jusqu'au {utilisateur.AvertissementLimite.Value.ToLocalTime():dd/MM/yyyy à HH:mm} pour corriger cela. Sans correction, votre compte sera supprimé.",
            "/Notifications");
        return RedirectToAction(nameof(Utilisateurs));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UtilisateurPardonner(string id)
    {
        var utilisateur = await _users.FindByIdAsync(id);
        if (utilisateur is not null)
        {
            utilisateur.AvertissementMotif = null;
            utilisateur.AvertissementDate = null;
            utilisateur.AvertissementLimite = null;
            await _users.UpdateAsync(utilisateur);
            await _notifications.Notifier(utilisateur.Id, "Avertissement",
                "Avertissement retiré",
                "Merci d'avoir corrigé votre compte. L'avertissement a été retiré, votre compte ne sera pas supprimé.",
                "/Notifications");
        }
        return RedirectToAction(nameof(Utilisateurs));
    }

    private async Task SupprimerCompte(ApplicationUser utilisateur)
    {
        var id = utilisateur.Id;
        _db.Notifications.RemoveRange(await _db.Notifications.Where(x => x.UtilisateurId == id).ToListAsync());
        _db.Factures.RemoveRange(await _db.Factures.Where(f => f.UtilisateurId == id).ToListAsync());
        _db.Signalements.RemoveRange(await _db.Signalements.Where(s => s.UtilisateurId == id).ToListAsync());
        foreach (var plainte in await _db.Plaintes.Where(p => p.UtilisateurId == id).ToListAsync())
        {
            plainte.UtilisateurId = null;
            plainte.Anonyme = true;
            plainte.Email = null;
            plainte.Telephone = null;
        }
        await _db.SaveChangesAsync();
        await _users.DeleteAsync(utilisateur);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UtilisateurSupprimer(string id)
    {
        var monId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var utilisateur = await _users.FindByIdAsync(id);
        if (utilisateur is null || utilisateur.Id == monId || await _users.IsInRoleAsync(utilisateur, "Admin"))
        {
            return RedirectToAction(nameof(Utilisateurs));
        }
        if (await _users.IsInRoleAsync(utilisateur, "Client") && (utilisateur.AvertissementLimite is null || utilisateur.AvertissementLimite > DateTime.UtcNow))
        {
            return RedirectToAction(nameof(Utilisateurs));
        }
        await SupprimerCompte(utilisateur);
        return RedirectToAction(nameof(Utilisateurs));
    }
}
