using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventManagement.Data;
using EventManagement.Models;

namespace EventManagement.Controllers
{
    public class BookingsController : Controller
    {
        private readonly ApplicationDBContext _context;

        public BookingsController(ApplicationDBContext context)
        {
            _context = context;
        }

        // ======================
        // USER VIEWS
        // ======================

        // Display all bookings for user (read-only)
        public async Task<IActionResult> UserView()
        {
            var bookings = await _context.Bookings
                .Join(_context.Events,
                      b => b.EventID,
                      e => e.EventID,
                      (b, e) => new { b, e })
                .Join(_context.Venue,
                      be => be.b.VenueID,
                      v => v.VenueID,
                      (be, v) => new BookingUserViewModel
                      {
                          BookingID = be.b.BookingID,
                          BookingDate = be.b.BookingDate,
                          EventName = be.e.EventName,
                          VenueName = v.VenueName
                      })
                .ToListAsync();

            return View(bookings);
        }

        // Show booking form to user
        public IActionResult Create()
        {
            ViewBag.Events = new SelectList(_context.Events, "EventID", "EventName");
            ViewBag.Venues = new SelectList(_context.Venue, "VenueID", "VenueName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Bookings bookings)
        {
            var conflict = _context.Bookings
                .Any(b => b.VenueID == bookings.VenueID &&
                          b.BookingDate == bookings.BookingDate);

            if (conflict)
            {
                ModelState.AddModelError("", "This venue is already booked for that date.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(bookings);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(UserView)); // user redirected to their view
            }

            ViewBag.Events = new SelectList(_context.Events, "EventID", "EventName", bookings.EventID);
            ViewBag.Venues = new SelectList(_context.Venue, "VenueID", "VenueName", bookings.VenueID);
            return View(bookings);
        }

        // ======================
        // ADMIN VIEWS
        // ======================

        // Display all bookings for admin (CRUD)
        public async Task<IActionResult> Admin()
        {
            var bookings = await _context.Bookings
                .Join(_context.Events,
                      b => b.EventID,
                      e => e.EventID,
                      (b, e) => new { b, e })
                .Join(_context.Venue,
                      be => be.b.VenueID,
                      v => v.VenueID,
                      (be, v) => new BookingUserViewModel
                      {
                          BookingID = be.b.BookingID,
                          BookingDate = be.b.BookingDate,
                          EventName = be.e.EventName,
                          VenueName = v.VenueName
                      })
                .ToListAsync();

            return View(bookings);
        }

        // ADMIN EDIT
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();

            ViewBag.Events = new SelectList(_context.Events, "EventID", "EventName", booking.EventID);
            ViewBag.Venues = new SelectList(_context.Venue, "VenueID", "VenueName", booking.VenueID);

            return View(booking);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Bookings bookings)
        {
            if (id != bookings.BookingID) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(bookings);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Admin)); // admin redirected to admin view
            }

            ViewBag.Events = new SelectList(_context.Events, "EventID", "EventName", bookings.EventID);
            ViewBag.Venues = new SelectList(_context.Venue, "VenueID", "VenueName", bookings.VenueID);
            return View(bookings);
        }

        // ADMIN DELETE
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();

            return View(booking);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Admin));
        }
    }
}