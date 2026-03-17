using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventManagement.Data;
using EventManagement.Models;

namespace EventManagement.Controllers
{
    public class EventsController : Controller
    {
        private readonly ApplicationDBContext _context;

        public EventsController(ApplicationDBContext context)
        {
            _context = context;
        }

        // USER PAGE (Shows events as cards)
        public async Task<IActionResult> Index()
        {
            return View(await _context.Events.ToListAsync());
        }

        // ADMIN PAGE (Manage events)
        public async Task<IActionResult> Admin()
        {
            return View(await _context.Events.ToListAsync());
        }

        // DETAILS
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var events = await _context.Events
                .FirstOrDefaultAsync(m => m.EventID == id);

            if (events == null)
                return NotFound();

            return View(events);
        }

        // CREATE
        public IActionResult Create()
        {
            ViewBag.Venues = new SelectList(_context.Venue, "VenueID", "VenueName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Events events)
        {
            if (ModelState.IsValid)
            {
                _context.Add(events);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Admin));
            }

            ViewBag.Venues = new SelectList(_context.Venue, "VenueID", "VenueName", events.VenueID);
            return View(events);
        }

        // EDIT
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var events = await _context.Events.FindAsync(id);

            if (events == null)
                return NotFound();

            ViewBag.Venues = new SelectList(_context.Venue, "VenueID", "VenueName", events.VenueID);
            return View(events);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Events events)
        {
            if (id != events.EventID)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(events);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Admin));
            }

            ViewBag.Venues = new SelectList(_context.Venue, "VenueID", "VenueName", events.VenueID);
            return View(events);
        }

        // DELETE
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var events = await _context.Events
                .FirstOrDefaultAsync(m => m.EventID == id);

            if (events == null)
                return NotFound();

            return View(events);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var events = await _context.Events.FindAsync(id);

            if (events != null)
                _context.Events.Remove(events);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Admin));
        }
    }
}