using Microsoft.AspNetCore.Mvc;
using CarRental.Data.Repositories;
using CarRental.Data.Services;
using CarRental.Domain.Entities;
using CarRental.FrontOffice.Web.Models;

namespace CarRental.FrontOffice.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly ClientRepository _clientRepository;

        public AccountController(ClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (HttpContext.Session.GetInt32("ClientId") != null)
                return RedirectToAction("Index", "Home");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var existingClient = await _clientRepository.GetByEmailAsync(model.Email);
            if (existingClient != null)
            {
                ModelState.AddModelError("Email", "Cet email est déjà utilisé");
                return View(model);
            }

            var client = new Client
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                Phone = model.Phone,
                Address = model.Address,
                City = model.City,
                LicenseNumber = model.LicenseNumber,
                PasswordHash = PasswordHasher.HashPassword(model.Password),
                CreatedDate = DateTime.Now,
                IsActive = true
            };

            await _clientRepository.AddAsync(client);

            HttpContext.Session.SetInt32("ClientId", client.ClientId);
            HttpContext.Session.SetString("ClientName", client.FullName);
            HttpContext.Session.SetString("ClientEmail", client.Email);

            TempData["Success"] = "Compte créé avec succès! Bienvenue!";
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            if (HttpContext.Session.GetInt32("ClientId") != null)
                return RedirectToAction("Index", "Home");

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = await _clientRepository.GetByEmailAsync(model.Email);

            if (client == null || client.PasswordHash != PasswordHasher.HashPassword(model.Password))
            {
                ModelState.AddModelError("", "Email ou mot de passe incorrect");
                return View(model);
            }

            if (!client.IsActive)
            {
                ModelState.AddModelError("", "Votre compte est désactivé");
                return View(model);
            }

            HttpContext.Session.SetInt32("ClientId", client.ClientId);
            HttpContext.Session.SetString("ClientName", client.FullName);
            HttpContext.Session.SetString("ClientEmail", client.Email);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["Success"] = "Vous êtes déconnecté";
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Profile()
        {
            var clientId = HttpContext.Session.GetInt32("ClientId");
            if (clientId == null)
                return RedirectToAction("Login");

            var client = await _clientRepository.GetByIdAsync(clientId.Value);
            if (client == null)
                return RedirectToAction("Logout");

            return View(client);
        }
    }
}
