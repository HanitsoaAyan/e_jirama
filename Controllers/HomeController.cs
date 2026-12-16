using Microsoft.AspNetCore.Mvc;

namespace e_JIRAMA.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}