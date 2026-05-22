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
    public class CautionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CautionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Cautions
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Cautions.Include(c => c.Reservation);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Cautions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var caution = await _context.Cautions
                .Include(c => c.Reservation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (caution == null)
            {
                return NotFound();
            }

            return View(caution);
        }

        // GET: Cautions/Create
        public IActionResult Create()
        {
            ViewData["ReservationId"] = new SelectList(_context.Reservations, "Id", "Id");
            return View();
        }

        // POST: Cautions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Montant,EstRemboursee,ReservationId")] Caution caution)
        {
            if (ModelState.IsValid)
            {
                _context.Add(caution);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ReservationId"] = new SelectList(_context.Reservations, "Id", "Id", caution.ReservationId);
            return View(caution);
        }

        // GET: Cautions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var caution = await _context.Cautions.FindAsync(id);
            if (caution == null)
            {
                return NotFound();
            }
            ViewData["ReservationId"] = new SelectList(_context.Reservations, "Id", "Id", caution.ReservationId);
            return View(caution);
        }

        // POST: Cautions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Montant,EstRemboursee,ReservationId")] Caution caution)
        {
            if (id != caution.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(caution);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CautionExists(caution.Id))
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
            ViewData["ReservationId"] = new SelectList(_context.Reservations, "Id", "Id", caution.ReservationId);
            return View(caution);
        }

        // GET: Cautions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var caution = await _context.Cautions
                .Include(c => c.Reservation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (caution == null)
            {
                return NotFound();
            }

            return View(caution);
        }

        // POST: Cautions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var caution = await _context.Cautions.FindAsync(id);
            if (caution != null)
            {
                _context.Cautions.Remove(caution);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CautionExists(int id)
        {
            return _context.Cautions.Any(e => e.Id == id);
        }
    }
}
