using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using e_JIRAMA.Data;

namespace e_JIRAMA.ViewComponents;

public class NotificationsViewComponent : ViewComponent
{
    private readonly ApplicationDbContext _db;

    public NotificationsViewComponent(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var utilisateurId = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
        var nombre = utilisateurId is null
            ? 0
            : await _db.Notifications.CountAsync(x => x.UtilisateurId == utilisateurId && !x.Lue);
        return View(nombre);
    }
}
