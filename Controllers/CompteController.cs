using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using e_JIRAMA.Models;

namespace e_JIRAMA.Controllers;

public class CompteController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public CompteController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [HttpGet]
    public IActionResult Inscription()
    {
        return View(new InscriptionViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Inscription(InscriptionViewModel modele)
    {
        if (!ModelState.IsValid)
        {
            return View(modele);
        }

        var utilisateur = new ApplicationUser
        {
            UserName = modele.Email,
            Email = modele.Email,
            NomComplet = modele.NomComplet,
            PhoneNumber = modele.Telephone,
            Quartier = modele.Quartier
        };

        var resultat = await _userManager.CreateAsync(utilisateur, modele.MotDePasse);
        if (!resultat.Succeeded)
        {
            foreach (var erreur in resultat.Errors)
            {
                ModelState.AddModelError(string.Empty, erreur.Description);
            }
            return View(modele);
        }

        await _userManager.AddToRoleAsync(utilisateur, "Client");
        await _signInManager.SignInAsync(utilisateur, isPersistent: false);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Connexion()
    {
        return View(new ConnexionViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Connexion(ConnexionViewModel modele)
    {
        if (!ModelState.IsValid)
        {
            return View(modele);
        }

        var resultat = await _signInManager.PasswordSignInAsync(
            modele.Email,
            modele.MotDePasse,
            modele.SeSouvenir,
            lockoutOnFailure: false);

        if (!resultat.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "Email ou mot de passe incorrect.");
            return View(modele);
        }

        var utilisateur = await _userManager.FindByEmailAsync(modele.Email);
        if (utilisateur is not null && await _userManager.IsInRoleAsync(utilisateur, "JIRAMA"))
        {
            return RedirectToAction("Index", "Service");
        }

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deconnexion()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }
}
