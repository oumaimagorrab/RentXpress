using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentXpress.Models;

namespace RentXpress.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string search)
        {
            var voitures = _context.Voitures
                .Include(v => v.Reservations.Where(r => r.Statut != "Annulée"))
                .ThenInclude(r => r.Caution)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchLower = search.ToLower();
                voitures = voitures.Where(v =>
                    v.Marque.ToLower().Contains(searchLower) ||
                    v.Modele.ToLower().Contains(searchLower) ||
                    v.Immatriculation.ToLower().Contains(searchLower)
                );
            }

            ViewBag.SearchTerm = search;
            return View(voitures.OrderBy(v => v.Marque).ThenBy(v => v.Modele).ToList());
        }
    }
}