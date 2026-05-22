using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentXpress.Models;

namespace RentXpress.Controllers
{
    public class ReservationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReservationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ===================== CLIENT : RÉSERVER =====================

        public IActionResult Reserver(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Reserver", "Reservations", new { id = id }) });
            }

            var voiture = _context.Voitures
                .Include(v => v.Reservations)
                .ThenInclude(r => r.Caution)
                .FirstOrDefault(v => v.Id == id);

            if (voiture == null)
            {
                TempData["Error"] = "Véhicule non trouvé";
                return RedirectToAction("Index", "Home");
            }

            var reservationsActives = voiture.Reservations?
                .Where(r => r.DateFin >= DateTime.Now.Date && r.Statut != "Annulée")
                .OrderBy(r => r.DateDebut)
                .ToList();

            var periodesIndisponibles = new List< Dictionary<string, string> > ();
            if (reservationsActives != null)
            {
                foreach (var res in reservationsActives)
                {
                    periodesIndisponibles.Add(new Dictionary<string, string>
                    {
                        { "Debut", res.DateDebut.ToString("yyyy-MM-dd") },
                        { "Fin", res.DateFin.ToString("yyyy-MM-dd") },
                        { "DebutAffiche", res.DateDebut.ToShortDateString() },
                        { "FinAffiche", res.DateFin.ToShortDateString() }
                    });
                }
            }

            ViewBag.PeriodesIndisponibles = periodesIndisponibles;
            ViewBag.DateMaintenance = voiture.ProchainMaintenance.ToString("yyyy-MM-dd");
            ViewBag.DateMaintenanceAffiche = voiture.ProchainMaintenance.ToShortDateString();
            ViewBag.EstEnMaintenance = voiture.ProchainMaintenance <= DateTime.Now.Date.AddDays(7)
                && voiture.ProchainMaintenance >= DateTime.Now.Date;

            return View(voiture);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ConfirmerReservation(int VoitureId, DateTime DateDebut, DateTime DateFin)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var voiture = _context.Voitures.Find(VoitureId);
            if (voiture == null)
            {
                TempData["Error"] = "Véhicule non trouvé";
                return RedirectToAction("Index", "Home");
            }

            var reservationsExistantes = _context.Reservations
                .Where(r => r.VoitureId == VoitureId && r.DateFin >= DateTime.Now.Date && r.Statut != "Annulée")
                .ToList();

            foreach (var res in reservationsExistantes)
            {
                if (DateDebut <= res.DateFin && DateFin >= res.DateDebut)
                {
                    TempData["Error"] = $"Le véhicule est déjà réservé du {res.DateDebut.ToShortDateString()} au {res.DateFin.ToShortDateString()}. Veuillez choisir d'autres dates.";
                    return RedirectToAction("Reserver", new { id = VoitureId });
                }
            }

            if (DateDebut <= voiture.ProchainMaintenance && DateFin >= voiture.ProchainMaintenance)
            {
                TempData["Error"] = $"Le véhicule est en maintenance prévue le {voiture.ProchainMaintenance.ToShortDateString()}. Veuillez choisir d'autres dates.";
                return RedirectToAction("Reserver", new { id = VoitureId });
            }

            if (DateFin <= DateDebut)
            {
                TempData["Error"] = "La date de fin doit être supérieure à la date de début";
                return RedirectToAction("Reserver", new { id = VoitureId });
            }

            var reservation = new Reservation
            {
                DateDebut = DateDebut,
                DateFin = DateFin,
                DateReservation = DateTime.Now,
                VoitureId = VoitureId,
                UtilisateurId = userId.Value,
                MontantLocation = (float)((DateFin - DateDebut).Days * voiture.PrixParJour),
                Statut = "Active"
            };

            _context.Reservations.Add(reservation);
            _context.SaveChanges();

            var caution = new Caution
            {
                Montant = 5000,
                EstRemboursee = false,
                ReservationId = reservation.Id
            };

            _context.Cautions.Add(caution);
            voiture.Status = "Réservé";
            _context.SaveChanges();

            var montantTotal = reservation.MontantLocation + caution.Montant;

            TempData["Success"] = $"Votre réservation a été confirmée ! Montant total : {montantTotal} D (dont {caution.Montant} D de cautionnement)";
            return RedirectToAction("MesReservations");
        }

        // ===================== CLIENT : MES RÉSERVATIONS =====================

        public IActionResult MesReservations()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("MesReservations", "Reservations") });
            }

            var reservations = _context.Reservations
                .Where(r => r.UtilisateurId == userId)
                .Include(r => r.Voiture)
                .Include(r => r.Caution)
                .OrderByDescending(r => r.DateReservation)
                .ToList();

            return View(reservations);
        }

        // ===================== CLIENT : ANNULER RÉSERVATION =====================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AnnulerReservation(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var reservation = _context.Reservations
                .Include(r => r.Voiture)
                .Include(r => r.Caution)
                .FirstOrDefault(r => r.Id == id && r.UtilisateurId == userId);

            if (reservation == null)
            {
                TempData["Error"] = "Réservation non trouvée";
                return RedirectToAction("MesReservations");
            }

            if (reservation.Statut == "Annulée")
            {
                TempData["Error"] = "Cette réservation est déjà annulée";
                return RedirectToAction("MesReservations");
            }

            if (reservation.Statut == "Terminée")
            {
                TempData["Error"] = "Cette réservation est déjà terminée";
                return RedirectToAction("MesReservations");
            }

            var heuresDepuisReservation = (DateTime.Now - reservation.DateReservation).TotalHours;

            if (heuresDepuisReservation >= 24)
            {
                TempData["Error"] = $"Annulation impossible. Votre réservation date de {Math.Floor(heuresDepuisReservation)} heure(s). L'annulation doit se faire dans les 24h suivant la réservation.";
                return RedirectToAction("MesReservations");
            }

            reservation.Statut = "Annulée";

            if (reservation.DateDebut > DateTime.Now.Date)
            {
                var voiture = reservation.Voiture;
                if (voiture != null)
                {
                    voiture.Status = "Disponible";
                }
            }

            if (reservation.Caution != null)
            {
                reservation.Caution.EstRemboursee = true;
            }

            _context.SaveChanges();

            TempData["Success"] = "Votre réservation a été annulée avec succès. Le cautionnement vous sera remboursé sous 48h.";
            return RedirectToAction("MesReservations");
        }

        // ═══════════════════════════════════════════════════════════════════
        // ===================== RETOURNER VOITURE =====================
        // ═══════════════════════════════════════════════════════════════════
        // PAS DE VÉRIFICATION DE RÔLE — Tout le monde peut retourner

        // GET: /Reservations/Retourner/5
        public IActionResult Retourner(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var reservation = _context.Reservations
                .Include(r => r.Voiture)
                .Include(r => r.Utilisateur)
                .Include(r => r.Caution)
                .FirstOrDefault(r => r.Id == id);

            if (reservation == null)
            {
                TempData["Error"] = "Réservation non trouvée";
                return RedirectToAction(nameof(MesReservations));
            }

            if (reservation.UtilisateurId != userId)
            {
                TempData["Error"] = "Vous ne pouvez pas retourner cette réservation";
                return RedirectToAction(nameof(MesReservations));
            }

            if (reservation.Statut != "Active")
            {
                TempData["Error"] = "Cette réservation n'est pas active";
                return RedirectToAction(nameof(MesReservations));
            }

            return View(reservation);
        }

        // POST: /Reservations/Retourner
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Retourner(int id, DateTime dateRetourEffective, int? note)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var reservation = await _context.Reservations
                .Include(r => r.Voiture)
                .Include(r => r.Caution)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reservation == null)
            {
                TempData["Error"] = "Réservation non trouvée";
                return RedirectToAction(nameof(MesReservations));
            }

            // Vérifier propriétaire
            if (reservation.UtilisateurId != userId)
            {
                TempData["Error"] = "Accès non autorisé";
                return RedirectToAction(nameof(MesReservations));
            }

            if (reservation.Statut != "Active")
            {
                TempData["Error"] = "Réservation déjà traitée";
                return RedirectToAction(nameof(MesReservations));
            }

            // 1. Enregistrer la date de retour effective
            reservation.DateRetour = dateRetourEffective;

            // «include» 1 : CALCULER RETARD
            bool estEnRetard = reservation.DateRetour.Value > reservation.DateFin;
            int joursRetard = estEnRetard ? (reservation.DateRetour.Value - reservation.DateFin).Days : 0;

            // «include» 2 : CALCULER PENALITE (si retard)
            if (estEnRetard)
            {
                int nbJoursLocation = (reservation.DateFin - reservation.DateDebut).Days;
                if (nbJoursLocation == 0) nbJoursLocation = 1;

                float tarifJournalier = reservation.MontantLocation / nbJoursLocation;
                float montantRetard = joursRetard * tarifJournalier;
                float montantPenalite = montantRetard * 1.20f; // +20%

                var penalite = new Penalite
                {
                    ReservationId = reservation.Id,
                    NbJoursRetard = joursRetard,
                    Montant = montantPenalite
                };

                _context.Penalites.Add(penalite);
            }

            if (reservation.Caution != null)
            {
                reservation.Caution.EstRemboursee = true;
            }

            if (note.HasValue)
            {
                var avis = new Avis
                {
                    ReservationId = reservation.Id,
                    note = note.Value
                };
                _context.Avis.Add(avis);
            }

            reservation.Statut = "Terminée";
            reservation.Voiture.Status = "Disponible";

            await _context.SaveChangesAsync();

            var message = new System.Text.StringBuilder();
            message.Append("Retour traité avec succès ! ");

            if (estEnRetard)
            {
                var pen = await _context.Penalites.FirstOrDefaultAsync(p => p.ReservationId == id);
                float rembourse = (reservation.Caution?.Montant ?? 0) - (pen?.Montant ?? 0);
                message.Append($"| Retard: {joursRetard}j | Pénalité: {pen?.Montant}D | Remboursé: {rembourse}D");
            }
            else
            {
                message.Append($"| Remboursé: {reservation.Caution?.Montant}D");
            }

            TempData["Success"] = message.ToString();
            return RedirectToAction(nameof(RecapRetour), new { id = reservation.Id });
        }

        // GET: /Reservations/RecapRetour/5
        public async Task<IActionResult> RecapRetour(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var reservation = await _context.Reservations
                .Include(r => r.Voiture)
                .Include(r => r.Utilisateur)
                .Include(r => r.Caution)
                .Include(r => r.Penalite)
                .Include(r => r.Avis)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reservation == null)
                return NotFound();

            if (reservation.UtilisateurId != userId)
            {
                return RedirectToAction(nameof(MesReservations));
            }

            return View(reservation);
        }

        // ===================== ADMIN : LISTE TOUTES RÉSERVATIONS =====================

        public async Task<IActionResult> Index()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (userRole != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            var reservations = _context.Reservations
                .Include(r => r.Voiture)
                .Include(r => r.Utilisateur)
                .Include(r => r.Caution)
                .OrderByDescending(r => r.DateReservation);

            return View(await reservations.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (userRole != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            if (id == null)
            {
                return NotFound();
            }

            var reservation = await _context.Reservations
                .Include(r => r.Utilisateur)
                .Include(r => r.Voiture)
                .Include(r => r.Caution)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (reservation == null)
            {
                return NotFound();
            }

            return View(reservation);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (userRole != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation != null)
            {
                var voiture = await _context.Voitures.FindAsync(reservation.VoitureId);
                if (voiture != null)
                {
                    voiture.Status = "Disponible";
                }

                _context.Reservations.Remove(reservation);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Réservation supprimée avec succès";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ReservationExists(int id)
        {
            return _context.Reservations.Any(e => e.Id == id);
        }
    }
}