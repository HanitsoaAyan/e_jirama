using Microsoft.AspNetCore.Mvc;

namespace e_JIRAMA.Controllers;

public class PlaintesController : Controller
{
    public IActionResult Create()
    {
        return View();
    }

    public IActionResult Suivi()
    {
        return View();
    }
}