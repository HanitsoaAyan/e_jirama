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
public class FacturesController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _users;
    private readonly ServiceNotifications _notifications;

    public FacturesController(ApplicationDbContext db, UserManager<ApplicationUser> users, ServiceNotifications notifications)
    {
        _db = db;
        _users = users;
        _notifications = notifications;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var utilisateur = await _users.GetUserAsync(User);
        if (utilisateur is null)
        {
            return Challenge();
        }

        if (User.IsInRole("JIRAMA"))
        {
            var toutes = await _db.Factures
                .Include(f => f.Utilisateur)
                .Where(f => !f.SupprimeeJirama)
                .OrderByDescending(f => f.Annee)
                .ThenByDescending(f => f.Mois)
                .ToListAsync();
            ViewData["NomClient"] = "JIRAMA";
            ViewData["QuartierClient"] = "Toutes les factures envoyées aux clients";
            ViewData["EmailClient"] = utilisateur.Email;
            return View(toutes);
        }

        await CreerFacturesDemo(utilisateur.Id);

        var factures = await _db.Factures
            .Where(f => f.UtilisateurId == utilisateur.Id && !f.SupprimeeClient)
            .OrderByDescending(f => f.Annee)
            .ThenByDescending(f => f.Mois)
            .ToListAsync();

        ViewData["NomClient"] = utilisateur.NomComplet;
        ViewData["QuartierClient"] = utilisateur.Quartier;
        ViewData["EmailClient"] = utilisateur.Email;
        return View(factures);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var facture = await TrouverFacture(id);
        if (facture is null)
        {
            return NotFound();
        }

        var utilisateur = await _users.GetUserAsync(User);
        ViewData["NomClient"] = utilisateur?.NomComplet;
        ViewData["QuartierClient"] = utilisateur?.Quartier;
        ViewData["EmailClient"] = utilisateur?.Email;
        return View(facture);
    }

    [Authorize(Roles = "JIRAMA")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await ChargerClients();
        return View(new FactureCreateViewModel());
    }

    [Authorize(Roles = "JIRAMA")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FactureCreateViewModel model)
    {
        if (model.ElectriciteNouvelIndex < model.ElectriciteAncienIndex)
        {
            ModelState.AddModelError(nameof(model.ElectriciteNouvelIndex), "Le nouvel index électricité doit être supérieur ou égal à l'ancien.");
        }
        if (model.EauNouvelIndex < model.EauAncienIndex)
        {
            ModelState.AddModelError(nameof(model.EauNouvelIndex), "Le nouvel index eau doit être supérieur ou égal à l'ancien.");
        }
        if (!ModelState.IsValid)
        {
            await ChargerClients();
            return View(model);
        }

        var electriciteConsommation = model.ElectriciteNouvelIndex - model.ElectriciteAncienIndex;
        var eauConsommation = model.EauNouvelIndex - model.EauAncienIndex;
        var electriciteMontant = electriciteConsommation * model.ElectricitePrixUnitaire;
        var eauMontant = eauConsommation * model.EauPrixUnitaire;
        var total = electriciteMontant + eauMontant + model.Redevance + model.Taxes;
        var dateEdition = DateOnly.FromDateTime(DateTime.Now);

        var facture = new Facture
        {
            Numero = $"EJ-{model.Annee}-{model.Mois:D2}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
            Mois = model.Mois,
            Annee = model.Annee,
            DateEdition = dateEdition,
            DateLimitePaiement = dateEdition.AddDays(24),
            ElectriciteAncienIndex = model.ElectriciteAncienIndex,
            ElectriciteNouvelIndex = model.ElectriciteNouvelIndex,
            ElectriciteConsommation = electriciteConsommation,
            ElectricitePrixUnitaire = model.ElectricitePrixUnitaire,
            ElectriciteMontant = electriciteMontant,
            EauAncienIndex = model.EauAncienIndex,
            EauNouvelIndex = model.EauNouvelIndex,
            EauConsommation = eauConsommation,
            EauPrixUnitaire = model.EauPrixUnitaire,
            EauMontant = eauMontant,
            Redevance = model.Redevance,
            Taxes = model.Taxes,
            Total = total,
            DejaPaye = 0,
            NetAPayer = total,
            Statut = "À payer",
            UtilisateurId = model.UtilisateurId
        };

        _db.Factures.Add(facture);
        await _db.SaveChangesAsync();
        await _notifications.FactureEnvoyee(facture);
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Client")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Payer(int id, string moyenPaiement)
    {
        var facture = await TrouverFacture(id);
        if (facture is null)
        {
            return NotFound();
        }

        if (facture.Statut != "Payée")
        {
            facture.Statut = "Payée";
            facture.MoyenPaiement = moyenPaiement;
            facture.DatePaiement = DateTime.UtcNow;
            facture.DejaPaye = facture.Total;
            facture.NetAPayer = 0;
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Details), new { id = facture.Id });
    }


    [Authorize(Roles = "JIRAMA")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Supprimer(int id)
    {
        var facture = await _db.Factures.FirstOrDefaultAsync(f => f.Id == id);
        if (facture is null)
        {
            return NotFound();
        }
        if (facture.Statut == "Payée")
        {
            facture.SupprimeeJirama = true;
            await _db.SaveChangesAsync();
        }
        else
        {
            _db.Factures.Remove(facture);
            await _db.SaveChangesAsync();
            await _notifications.FactureSupprimee(facture);
        }
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "JIRAMA")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SupprimerPayees()
    {
        var payees = await _db.Factures.Where(f => f.Statut == "Payée" && !f.SupprimeeJirama).ToListAsync();
        foreach (var facture in payees)
        {
            facture.SupprimeeJirama = true;
        }
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Client")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SupprimerClient(int id)
    {
        var facture = await TrouverFacture(id);
        if (facture is null)
        {
            return NotFound();
        }
        if (facture.Statut == "Payée")
        {
            facture.SupprimeeClient = true;
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Pdf(int id)
    {
        var facture = await TrouverFacture(id);
        if (facture is null)
        {
            return NotFound();
        }

        var utilisateur = await _users.GetUserAsync(User);
        QuestPDF.Settings.License = LicenseType.Community;
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(36);
                page.Content().Column(column =>
                {
                    column.Spacing(10);
                    column.Item().AlignCenter().Text("JIRO SY RANO MALAGASY").FontSize(20).Bold();
                    column.Item().AlignCenter().Text($"Votre facture mois de : {NomMois(facture.Mois)} {facture.Annee}").FontSize(14).Bold();
                    column.Item().Text($"Numéro : {facture.Numero}");
                    column.Item().Text($"Titulaire du compte : {utilisateur?.NomComplet}");
                    column.Item().Text($"Quartier : {utilisateur?.Quartier}");
                    column.Item().Text($"Date d'édition : {facture.DateEdition:dd/MM/yyyy}    Date limite de paiement : {facture.DateLimitePaiement:dd/MM/yyyy}");
                    column.Item().PaddingVertical(6).LineHorizontal(1);
                    column.Item().Text("ÉLECTRICITÉ").Bold();
                    column.Item().Text($"Ancien index : {facture.ElectriciteAncienIndex:0}    Nouvel index : {facture.ElectriciteNouvelIndex:0}");
                    column.Item().Text($"Consommation : {facture.ElectriciteConsommation:0} kWh    Prix unitaire : {facture.ElectricitePrixUnitaire:0} Ar    Montant : {facture.ElectriciteMontant:0} Ar");
                    column.Item().Text("EAU").Bold();
                    column.Item().Text($"Ancien index : {facture.EauAncienIndex:0}    Nouvel index : {facture.EauNouvelIndex:0}");
                    column.Item().Text($"Consommation : {facture.EauConsommation:0} m3    Prix unitaire : {facture.EauPrixUnitaire:0} Ar    Montant : {facture.EauMontant:0} Ar");
                    column.Item().PaddingVertical(6).LineHorizontal(1);
                    column.Item().Text($"Redevance : {facture.Redevance:0} Ar");
                    column.Item().Text($"Taxes et redevances : {facture.Taxes:0} Ar");
                    column.Item().Text($"TOTAL : {facture.Total:0} Ar").Bold();
                    column.Item().Text($"Montant déjà payé : {facture.DejaPaye:0} Ar");
                    column.Item().Text($"NET À PAYER : {facture.NetAPayer:0} Ar").FontSize(15).Bold();
                    column.Item().Text($"Statut : {facture.Statut}");
                    if (facture.Statut == "Payée")
                    {
                        column.Item().Text($"Payée par {facture.MoyenPaiement} le {facture.DatePaiement?.ToLocalTime():dd/MM/yyyy HH:mm}");
                    }
                });
            });
        });

        return File(document.GeneratePdf(), "application/pdf", $"facture-{facture.Numero}.pdf");
    }

    private async Task<Facture?> TrouverFacture(int id)
    {
        var utilisateurId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return await _db.Factures.FirstOrDefaultAsync(f =>
            f.Id == id && (f.UtilisateurId == utilisateurId || User.IsInRole("JIRAMA")));
    }

    private async Task ChargerClients()
    {
        var clients = await _users.GetUsersInRoleAsync("Client");
        ViewData["Clients"] = clients.OrderBy(c => c.NomComplet).ToList();
    }

    private async Task CreerFacturesDemo(string utilisateurId)
    {
        if (await _db.Factures.AnyAsync(f => f.UtilisateurId == utilisateurId))
        {
            return;
        }

        var donnees = new[]
        {
            new { Mois = 9, ElecAncien = 6900m, ElecConso = 42m, EauAncien = 900m, EauConso = 8m },
            new { Mois = 10, ElecAncien = 6942m, ElecConso = 48m, EauAncien = 908m, EauConso = 9m },
            new { Mois = 11, ElecAncien = 6990m, ElecConso = 25m, EauAncien = 917m, EauConso = 6m },
            new { Mois = 12, ElecAncien = 7015m, ElecConso = 37m, EauAncien = 923m, EauConso = 7m }
        };

        foreach (var donnee in donnees)
        {
            var electriciteMontant = donnee.ElecConso * 130m;
            var eauMontant = donnee.EauConso * 360m;
            var redevance = 1000m;
            var taxes = 325m;
            var total = electriciteMontant + eauMontant + redevance + taxes;
            var payee = donnee.Mois < 12;

            _db.Factures.Add(new Facture
            {
                Numero = $"EJ-2026-{donnee.Mois:D2}-{utilisateurId[..6].ToUpperInvariant()}",
                Mois = donnee.Mois,
                Annee = 2026,
                DateEdition = new DateOnly(2026, donnee.Mois, 22),
                DateLimitePaiement = new DateOnly(2026, donnee.Mois, 22).AddDays(24),
                ElectriciteAncienIndex = donnee.ElecAncien,
                ElectriciteNouvelIndex = donnee.ElecAncien + donnee.ElecConso,
                ElectriciteConsommation = donnee.ElecConso,
                ElectricitePrixUnitaire = 130m,
                ElectriciteMontant = electriciteMontant,
                EauAncienIndex = donnee.EauAncien,
                EauNouvelIndex = donnee.EauAncien + donnee.EauConso,
                EauConsommation = donnee.EauConso,
                EauPrixUnitaire = 360m,
                EauMontant = eauMontant,
                Redevance = redevance,
                Taxes = taxes,
                Total = total,
                DejaPaye = payee ? total : 0,
                NetAPayer = payee ? 0 : total,
                Statut = payee ? "Payée" : "À payer",
                MoyenPaiement = payee ? "MVola" : null,
                DatePaiement = payee ? new DateTime(2026, donnee.Mois, 25, 10, 0, 0, DateTimeKind.Utc) : null,
                UtilisateurId = utilisateurId
            });
        }

        await _db.SaveChangesAsync();
    }

    private static string NomMois(int mois)
    {
        return new[] { "", "Janvier", "Février", "Mars", "Avril", "Mai", "Juin", "Juillet", "Août", "Septembre", "Octobre", "Novembre", "Décembre" }[mois];
    }
}
