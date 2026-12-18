using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using e_JIRAMA.Data;

namespace e_JIRAMA.Controllers;

[Authorize(Roles = "Client")]
public class NotificationsController : Controller
{
    private readonly ApplicationDbContext _db;

    public NotificationsController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var utilisateurId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var notifications = await _db.Notifications
            .Where(x => x.UtilisateurId == utilisateurId)
            .OrderBy(x => x.Lue)
            .ThenByDescending(x => x.DateCreation)
            .ToListAsync();
        return View(notifications);
    }

    [HttpGet]
    public async Task<IActionResult> Compteur()
    {
        var utilisateurId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var nonLues = await _db.Notifications.CountAsync(x => x.UtilisateurId == utilisateurId && !x.Lue);
        var derniere = await _db.Notifications
            .Where(x => x.UtilisateurId == utilisateurId && !x.Lue)
            .OrderByDescending(x => x.Id)
            .FirstOrDefaultAsync();
        return Json(new
        {
            nonLues,
            derniereId = derniere?.Id ?? 0,
            dernierTitre = derniere?.Titre ?? "",
            dernierMessage = derniere?.Message ?? ""
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarquerLue(int id)
    {
        var utilisateurId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var notification = await _db.Notifications.FirstOrDefaultAsync(x => x.Id == id && x.UtilisateurId == utilisateurId);
        if (notification is null)
        {
            return NotFound();
        }
        notification.Lue = true;
        await _db.SaveChangesAsync();
        return LocalRedirect(string.IsNullOrWhiteSpace(notification.Lien) ? "/Notifications" : notification.Lien);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToutMarquerLu()
    {
        var utilisateurId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var nonLues = await _db.Notifications.Where(x => x.UtilisateurId == utilisateurId && !x.Lue).ToListAsync();
        foreach (var notification in nonLues)
        {
            notification.Lue = true;
        }
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
