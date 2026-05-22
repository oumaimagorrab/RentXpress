using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RentXpress.Models;

namespace RentXpress.Controllers
{
    public class PenalitesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PenalitesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Penalites
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Penalites.Include(p => p.Reservation);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Penalites/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var penalite = await _context.Penalites
                .Include(p => p.Reservation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (penalite == null)
            {
                return NotFound();
            }

            return View(penalite);
        }

        // GET: Penalites/Create
        public IActionResult Create()
        {
            ViewData["ReservationId"] = new SelectList(_context.Reservations, "Id", "Id");
            return View();
        }

        // POST: Penalites/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Montant,NbJoursRetard,ReservationId")] Penalite penalite)
        {
            if (ModelState.IsValid)
            {
                _context.Add(penalite);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ReservationId"] = new SelectList(_context.Reservations, "Id", "Id", penalite.ReservationId);
            return View(penalite);
        }

        // GET: Penalites/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var penalite = await _context.Penalites.FindAsync(id);
            if (penalite == null)
            {
                return NotFound();
            }
            ViewData["ReservationId"] = new SelectList(_context.Reservations, "Id", "Id", penalite.ReservationId);
            return View(penalite);
        }

        // POST: Penalites/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Montant,NbJoursRetard,ReservationId")] Penalite penalite)
        {
            if (id != penalite.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(penalite);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PenaliteExists(penalite.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ReservationId"] = new SelectList(_context.Reservations, "Id", "Id", penalite.ReservationId);
            return View(penalite);
        }

        // GET: Penalites/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var penalite = await _context.Penalites
                .Include(p => p.Reservation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (penalite == null)
            {
                return NotFound();
            }

            return View(penalite);
        }

        // POST: Penalites/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var penalite = await _context.Penalites.FindAsync(id);
            if (penalite != null)
            {
                _context.Penalites.Remove(penalite);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PenaliteExists(int id)
        {
            return _context.Penalites.Any(e => e.Id == id);
        }
    }
}
