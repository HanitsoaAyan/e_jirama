using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using e_JIRAMA.Data;
using e_JIRAMA.Models;
using e_JIRAMA.Services;

namespace e_JIRAMA.Controllers;

[Authorize(Roles = "Client,JIRAMA")]
public class PlaintesController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _users;
    private readonly ServiceNotifications _notifications;

    public PlaintesController(ApplicationDbContext db, UserManager<ApplicationUser> users, ServiceNotifications notifications)
    {
        _db = db;
        _users = users;
        _notifications = notifications;
    }

    [Authorize(Roles = "Client")]
    [HttpGet]
    public IActionResult Create()
    {
        return View(new PlainteCreateViewModel());
    }

    [Authorize(Roles = "Client")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PlainteCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var utilisateur = await _users.GetUserAsync(User);
        var plainte = new Plainte
        {
            Type = model.Type,
            Description = model.Description,
            Anonyme = model.Anonyme,
            Email = model.Anonyme ? null : utilisateur?.Email,
            Telephone = model.Anonyme ? null : utilisateur?.PhoneNumber,
            UtilisateurId = utilisateur?.Id,
            Statut = "Reçu",
            DateCreation = DateTime.UtcNow
        };

        _db.Plaintes.Add(plainte);
        await _db.SaveChangesAsync();

        plainte.Ticket = $"EJ-{plainte.DateCreation.Year}-{plainte.Id:D4}";
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Confirmation), new { ticket = plainte.Ticket });
    }

    [HttpGet]
    public async Task<IActionResult> Confirmation(string ticket)
    {
        var plainte = await TrouverPlainte(ticket);
        if (plainte is null)
        {
            return NotFound();
        }
        return View(plainte);
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? ticket, string? statut)
    {
        if (User.IsInRole("JIRAMA"))
        {
            var requete = _db.Plaintes.Include(p => p.Utilisateur).AsQueryable();
            if (!string.IsNullOrWhiteSpace(statut))
            {
                requete = requete.Where(p => p.Statut == statut);
            }
            if (!string.IsNullOrWhiteSpace(ticket))
            {
                requete = requete.Where(p => p.Ticket.Contains(ticket.Trim()));
            }
            var toutes = await requete.OrderByDescending(p => p.DateCreation).ToListAsync();
            ViewData["TicketRecherche"] = ticket;
            ViewData["StatutRecherche"] = statut;
            return View(toutes);
        }

        var utilisateurId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var plaintes = await _db.Plaintes
            .Where(p => p.UtilisateurId == utilisateurId)
            .OrderByDescending(p => p.DateCreation)
            .ToListAsync();

        if (!string.IsNullOrWhiteSpace(ticket))
        {
            var trouvee = await _db.Plaintes.FirstOrDefaultAsync(p => p.Ticket == ticket.Trim());
            if (trouvee is not null && plaintes.All(p => p.Id != trouvee.Id))
            {
                plaintes.Insert(0, trouvee);
            }
            ViewData["TicketRecherche"] = ticket;
            ViewData["TicketTrouve"] = trouvee is not null;
        }

        return View(plaintes);
    }

    [Authorize(Roles = "JIRAMA")]
    [HttpGet]
    public async Task<IActionResult> Repondre(int id)
    {
        var plainte = await _db.Plaintes.Include(p => p.Utilisateur).FirstOrDefaultAsync(p => p.Id == id);
        if (plainte is null)
        {
            return NotFound();
        }
        return View(plainte);
    }

    [Authorize(Roles = "JIRAMA")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Repondre(int id, string statut, string? reponse)
    {
        var plainte = await _db.Plaintes.FirstOrDefaultAsync(p => p.Id == id);
        if (plainte is null)
        {
            return NotFound();
        }

        plainte.Statut = statut;
        if (!string.IsNullOrWhiteSpace(reponse))
        {
            plainte.Reponse = reponse.Trim();
        }
        await _db.SaveChangesAsync();
        await _notifications.PlainteMiseAJour(plainte);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Pdf(string ticket)
    {
        var plainte = await TrouverPlainte(ticket);
        if (plainte is null)
        {
            return NotFound();
        }

        QuestPDF.Settings.License = LicenseType.Community;
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.Content().Column(column =>
                {
                    column.Spacing(14);
                    column.Item().Text("e-JIRAMA").FontSize(24).Bold();
                    column.Item().Text("Reçu de plainte").FontSize(18).Bold();
                    column.Item().Text($"Numéro de ticket : {plainte.Ticket}").FontSize(14).Bold();
                    column.Item().Text($"Date : {plainte.DateCreation.ToLocalTime():dd/MM/yyyy HH:mm}");
                    column.Item().Text($"Type de plainte : {plainte.Type}");
                    column.Item().Text(plainte.Anonyme ? "Plainte anonyme" : $"Email : {plainte.Email}    Téléphone : {plainte.Telephone ?? "Non précisé"}");
                    column.Item().Text("Description").Bold();
                    column.Item().Text(plainte.Description);
                    column.Item().Text($"Statut : {plainte.Statut}");
                    column.Item().Text("Conserve ce numéro de ticket pour suivre ta plainte.");
                });
            });
        });

        return File(document.GeneratePdf(), "application/pdf", $"plainte-{plainte.Ticket}.pdf");
    }

    private async Task<Plainte?> TrouverPlainte(string ticket)
    {
        var utilisateurId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return await _db.Plaintes.FirstOrDefaultAsync(p =>
            p.Ticket == ticket && (p.UtilisateurId == utilisateurId || p.Anonyme || User.IsInRole("JIRAMA")));
    }
}
