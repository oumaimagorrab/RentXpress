using Microsoft.AspNetCore.Mvc;
using RentXpress.Models;
using System.Linq;

namespace RentXpress.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ===================== LOGIN =====================

        // GET: /Account/Login
        public IActionResult Login(string returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;

            var userRole = HttpContext.Session.GetString("UserRole");
            if (!string.IsNullOrEmpty(userRole))
            {
                return RedirectToRoleDashboard(userRole);
            }
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string email, string password, string returnUrl = null)
        {
            var user = _context.Utilisateurs
                .FirstOrDefault(u => u.Email == email);

            if (user != null && BCrypt.Net.BCrypt.Verify(password, user.MotDePasse))
            {
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("UserName", user.Nom);
                HttpContext.Session.SetString("UserRole", user.Role);

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToRoleDashboard(user.Role);
            }

            ViewBag.Error = "Email ou mot de passe incorrect";
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        private IActionResult RedirectToRoleDashboard(string role)
        {
            return role switch
            {
                "Admin" => RedirectToAction("Dashboard", "Admin"),
                "Client" => RedirectToAction("Index", "Home"),
                _ => RedirectToAction("Index", "Home")
            };
        }

        // ===================== REGISTER =====================

        // GET: /Account/Register
        public IActionResult Register()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (!string.IsNullOrEmpty(userRole))
            {
                return RedirectToRoleDashboard(userRole);
            }
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(string nom, string email, string password, string telephone)
        {
            // Validation du téléphone
            if (string.IsNullOrWhiteSpace(telephone))
            {
                ViewBag.Error = "Le numéro de téléphone est obligatoire.";
                return View();
            }

            // ========== CRÉATION ADMIN ==========
            if (email == "admin@rentxpress.com")
            {
                var oldAdmin = _context.Utilisateurs.FirstOrDefault(u => u.Email == "admin@rentxpress.com");
                if (oldAdmin != null)
                {
                    _context.Utilisateurs.Remove(oldAdmin);
                    _context.SaveChanges();
                }

                var admin = new Utilisateur
                {
                    Nom = "Administrateur",
                    Email = "admin@rentxpress.com",
                    MotDePasse = BCrypt.Net.BCrypt.HashPassword(password),
                    Role = "Admin",
                    Telephone = string.IsNullOrWhiteSpace(telephone) ? "000000000" : telephone
                };

                _context.Utilisateurs.Add(admin);
                _context.SaveChanges();

                HttpContext.Session.SetInt32("UserId", admin.Id);
                HttpContext.Session.SetString("UserName", admin.Nom);
                HttpContext.Session.SetString("UserRole", admin.Role);

                return RedirectToAction("Dashboard", "Admin");
            }
            // ========== FIN ADMIN ==========

            // Validation des champs
            if (string.IsNullOrEmpty(nom) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Veuillez remplir tous les champs";
                return View();
            }

            var existingUser = _context.Utilisateurs.FirstOrDefault(u => u.Email == email);
            if (existingUser != null)
            {
                ViewBag.Error = "Cet email est déjà utilisé";
                return View();
            }

            if (password.Length < 6)
            {
                ViewBag.Error = "Le mot de passe doit contenir au moins 6 caractères";
                return View();
            }

            // Créer l'utilisateur client avec téléphone
            var user = new Utilisateur
            {
                Nom = nom,
                Email = email,
                Role = "Client",
                MotDePasse = BCrypt.Net.BCrypt.HashPassword(password),
                Telephone = telephone  
            };

            _context.Utilisateurs.Add(user);
            _context.SaveChanges();

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.Nom);
            HttpContext.Session.SetString("UserRole", user.Role);

            return RedirectToAction("Index", "Home");
        }

        // ===================== LOGOUT =====================

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // ===================== ACCESS DENIED =====================

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}