using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentXpress.Models;
using System.Linq;

namespace RentXpress.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("UserRole") == "Admin";
        }

        private int? GetCurrentUserId()
        {
            return HttpContext.Session.GetInt32("UserId");
        }

        // GET: /Admin/Dashboard 
        public IActionResult Dashboard()
        {
            if (!IsAdmin()) return RedirectToAction("AccessDenied", "Account");
            return RedirectToAction("Utilisateurs");
        }

        // GET: /Admin/Utilisateurs
        public IActionResult Utilisateurs()
        {
            if (!IsAdmin()) return RedirectToAction("AccessDenied", "Account");

            ViewBag.ActiveTab = "Utilisateurs";
            ViewBag.TotalUsers = _context.Utilisateurs.Count();
            ViewBag.TotalVoitures = _context.Voitures?.Count() ?? 0;
            ViewBag.TotalReservations = _context.Reservations?.Count() ?? 0;
            ViewBag.Clients = _context.Utilisateurs.ToList();
            ViewBag.CurrentUserId = GetCurrentUserId();

            return View("Dashboard");
        }

        // GET: /Admin/Vehicules
        public IActionResult Vehicules()
        {
            if (!IsAdmin()) return RedirectToAction("AccessDenied", "Account");

            ViewBag.ActiveTab = "Vehicules";
            ViewBag.TotalUsers = _context.Utilisateurs.Count();
            ViewBag.TotalVoitures = _context.Voitures?.Count() ?? 0;
            ViewBag.TotalReservations = _context.Reservations?.Count() ?? 0;
            ViewBag.Voitures = _context.Voitures?.ToList() ?? new List<Voiture>();

            return View("Dashboard");
        }

        // GET: /Admin/Reservations
        public IActionResult Reservations()
        {
            if (!IsAdmin()) return RedirectToAction("AccessDenied", "Account");

            ViewBag.ActiveTab = "Reservations";
            ViewBag.TotalUsers = _context.Utilisateurs.Count();
            ViewBag.TotalVoitures = _context.Voitures?.Count() ?? 0;
            ViewBag.TotalReservations = _context.Reservations?.Count() ?? 0;

            ViewBag.Reservations = _context.Reservations?
                .Include(r => r.Voiture)
                .Include(r => r.Utilisateur)
                .Include(r => r.Caution)
                .Include(r => r.Avis)
                .OrderByDescending(r => r.DateDebut)
                .ToList() ?? new List<Reservation>();

            return View("Dashboard");
        }

        // ===================== ACTIONS UTILISATEURS =====================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SupprimerUtilisateur(int id)
        {
            if (!IsAdmin()) return RedirectToAction("AccessDenied", "Account");

            if (id == GetCurrentUserId())
            {
                TempData["Error"] = "Vous ne pouvez pas supprimer votre propre compte !";
                return RedirectToAction("Utilisateurs");
            }

            var user = _context.Utilisateurs.Find(id);
            if (user != null)
            {
                if (user.Role == "Admin" && user.Id != GetCurrentUserId())
                {
                    TempData["Error"] = "Vous ne pouvez pas supprimer un autre administrateur !";
                    return RedirectToAction("Utilisateurs");
                }

                _context.Utilisateurs.Remove(user);
                _context.SaveChanges();
                TempData["Success"] = $"L'utilisateur {user.Nom} a été supprimé.";
            }

            return RedirectToAction("Utilisateurs");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult PromouvoirAdmin(int id)
        {
            if (!IsAdmin()) return RedirectToAction("AccessDenied", "Account");

            var user = _context.Utilisateurs.Find(id);
            if (user != null)
            {
                user.Role = "Admin";
                _context.SaveChanges();
                TempData["Success"] = $"{user.Nom} est maintenant administrateur.";
            }

            return RedirectToAction("Utilisateurs");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RetirerAdmin(int id)
        {
            if (!IsAdmin()) return RedirectToAction("AccessDenied", "Account");

            if (id == GetCurrentUserId())
            {
                TempData["Error"] = "Vous ne pouvez pas modifier votre propre rôle !";
                return RedirectToAction("Utilisateurs");
            }

            var user = _context.Utilisateurs.Find(id);
            if (user != null)
            {
                user.Role = "Client";
                _context.SaveChanges();
                TempData["Success"] = $"{user.Nom} est maintenant client.";
            }

            return RedirectToAction("Utilisateurs");
        }

        // ===================== ACTIONS VÉHICULES =====================

        // GET: /Admin/AjouterVoiture
        [HttpGet]
        public IActionResult AjouterVoiture()
        {
            if (!IsAdmin()) return RedirectToAction("AccessDenied", "Account");

            var voiture = new Voiture
            {
                ProchainMaintenance = DateTime.Now.AddMonths(3)
            };

            return View(voiture);
        }

        // POST: /Admin/AjouterVoiture
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AjouterVoiture(Voiture voiture, IFormFile ImageFile)
        {
            if (!IsAdmin()) return RedirectToAction("AccessDenied", "Account");

            var existing = _context.Voitures.FirstOrDefault(v => v.Immatriculation == voiture.Immatriculation);
            if (existing != null)
            {
                ViewBag.Error = "Cette immatriculation existe déjà";
                return View(voiture);
            }

            if (ImageFile != null && ImageFile.Length > 0)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var fileExtension = Path.GetExtension(ImageFile.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(fileExtension))
                {
                    ViewBag.Error = "Format d'image non valide. Utilisez JPG, PNG ou WEBP.";
                    return View(voiture);
                }

                if (ImageFile.Length > 5 * 1024 * 1024)
                {
                    ViewBag.Error = "L'image ne doit pas dépasser 5MB.";
                    return View(voiture);
                }

                var fileName = $"{Guid.NewGuid()}_{voiture.Immatriculation.Replace("-", "")}{fileExtension}";
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "voitures");

                // Créer le dossier s'il n'existe pas
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }

                voiture.ImageUrl = $"/uploads/voitures/{fileName}";
            }

            voiture.Status = "Disponible";

            if (voiture.ProchainMaintenance == default)
            {
                voiture.ProchainMaintenance = DateTime.Now.AddMonths(3);
            }

            _context.Voitures.Add(voiture);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Le véhicule {voiture.Marque} {voiture.Modele} a été ajouté avec succès !";
            return RedirectToAction("Vehicules");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SupprimerVoiture(int id)
        {
            if (!IsAdmin()) return RedirectToAction("AccessDenied", "Account");

            var voiture = _context.Voitures.Find(id);
            if (voiture != null)
            {
                _context.Voitures.Remove(voiture);
                _context.SaveChanges();
                TempData["Success"] = $"La voiture {voiture.Marque} {voiture.Modele} a été supprimée.";
            }

            return RedirectToAction("Vehicules");
        }

        // ===================== MODIFIER VÉHICULE =====================

        // GET: /Admin/ModifierVoiture/5
        [HttpGet]
        public IActionResult ModifierVoiture(int id)
        {
            if (!IsAdmin()) return RedirectToAction("AccessDenied", "Account");

            var voiture = _context.Voitures.Find(id);
            if (voiture == null)
            {
                TempData["Error"] = "Véhicule non trouvé";
                return RedirectToAction("Vehicules");
            }

            return View(voiture);
        }

        // POST: /Admin/ModifierVoiture/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ModifierVoiture(int id, Voiture voitureModifiee)
        {
            if (!IsAdmin()) return RedirectToAction("AccessDenied", "Account");

            var voiture = _context.Voitures.Find(id);
            if (voiture == null)
            {
                TempData["Error"] = "Véhicule non trouvé";
                return RedirectToAction("Vehicules");
            }

            // Vérifier si la nouvelle immatriculation existe déjà (sauf pour ce véhicule)
            var existing = _context.Voitures
                .FirstOrDefault(v => v.Immatriculation == voitureModifiee.Immatriculation && v.Id != id);

            if (existing != null)
            {
                ViewBag.Error = "Cette immatriculation est déjà utilisée par un autre véhicule";
                return View(voitureModifiee);
            }

            // Mettre à jour les champs
            voiture.Marque = voitureModifiee.Marque;
            voiture.Modele = voitureModifiee.Modele;
            voiture.Immatriculation = voitureModifiee.Immatriculation;
            voiture.PrixParJour = voitureModifiee.PrixParJour;
            voiture.Status = voitureModifiee.Status;
            voiture.ProchainMaintenance = voitureModifiee.ProchainMaintenance;

            _context.SaveChanges();

            TempData["Success"] = $"Le véhicule {voiture.Marque} {voiture.Modele} a été modifié avec succès !";
            return RedirectToAction("Vehicules");
        }

        // ===================== ACTIONS RÉSERVATIONS =====================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SupprimerReservation(int id)
        {
            if (!IsAdmin()) return RedirectToAction("AccessDenied", "Account");

            var reservation = _context.Reservations.Find(id);
            if (reservation != null)
            {
                _context.Reservations.Remove(reservation);
                _context.SaveChanges();
                TempData["Success"] = "La réservation a été supprimée.";
            }

            return RedirectToAction("Reservations");
        }

        // ===================== AJOUTER UTILISATEUR =====================

        [HttpGet]
        public IActionResult AjouterUtilisateur()
        {
            if (!IsAdmin()) return RedirectToAction("AccessDenied", "Account");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AjouterUtilisateur(string nom, string email, string password, string role)
        {
            if (!IsAdmin()) return RedirectToAction("AccessDenied", "Account");

            if (string.IsNullOrEmpty(nom) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Veuillez remplir tous les champs obligatoires";
                return View();
            }

            if (_context.Utilisateurs.Any(u => u.Email == email))
            {
                ViewBag.Error = "Cet email est déjà utilisé";
                return View();
            }

            if (password.Length < 6)
            {
                ViewBag.Error = "Le mot de passe doit contenir au moins 6 caractères";
                return View();
            }

            var user = new Utilisateur
            {
                Nom = nom,
                Email = email,
                Role = role ?? "Client",
                MotDePasse = BCrypt.Net.BCrypt.HashPassword(password)
            };

            _context.Utilisateurs.Add(user);
            _context.SaveChanges();

            TempData["Success"] = $"L'utilisateur {nom} a été créé avec succès !";
            return RedirectToAction("Utilisateurs");
        }
    }
}