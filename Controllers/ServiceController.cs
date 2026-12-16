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

    public async Task<IActionResult> Index()
    {
        var modele = new ServicesViewModel
        {
            Coupures = await _db.Coupures
                .OrderByDescending(c => c.Date)
                .ToListAsync(),
            Services = await _db.Services
                .OrderBy(s => s.Id)
                .ToListAsync(),
            Equipes = await _db.Equipes
                .OrderBy(e => e.Id)
                .ToListAsync()
        };

        return View(modele);
    }
}