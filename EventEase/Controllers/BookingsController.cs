using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventEase.Data;
using EventEase.Models;

namespace EventEase.Controllers
{
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Bookings - consolidated view with search (Part 2) and filters (Part 3)
        public async Task<IActionResult> Index(string searchString, int? venueId,
                                                int? eventTypeId, DateTime? startDate, DateTime? endDate)
        {
            var bookings = _context.Bookings
                .Include(b => b.Venue)
                .Include(b => b.Event)!
                    .ThenInclude(e => e!.EventType)
                .AsQueryable();

            // Search by Booking ID or Event Name
            if (!string.IsNullOrEmpty(searchString))
            {
                bookings = bookings.Where(b =>
                    b.Event!.EventName.Contains(searchString) ||
                    b.BookingId.ToString() == searchString);
            }

            // Filters
            if (venueId.HasValue)
                bookings = bookings.Where(b => b.VenueId == venueId.Value);
            if (eventTypeId.HasValue)
                bookings = bookings.Where(b => b.Event!.EventTypeId == eventTypeId.Value);
            if (startDate.HasValue)
                bookings = bookings.Where(b => b.BookingDate >= startDate.Value);
            if (endDate.HasValue)
                bookings = bookings.Where(b => b.BookingDate <= endDate.Value);

            ViewData["CurrentFilter"] = searchString;
            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "VenueName", venueId);
            ViewData["EventTypeId"] = new SelectList(_context.EventTypes, "EventTypeId", "Name", eventTypeId);
            ViewData["StartDate"] = startDate?.ToString("yyyy-MM-dd");
            ViewData["EndDate"] = endDate?.ToString("yyyy-MM-dd");

            return View(await bookings.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var booking = await _context.Bookings
                .Include(b => b.Venue).Include(b => b.Event)
                .FirstOrDefaultAsync(m => m.BookingId == id);
            if (booking == null) return NotFound();
            return View(booking);
        }

        public IActionResult Create()
        {
            PopulateDropDowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Booking booking)
        {
            // Part 2: prevent double booking (same venue + same date)
            bool doubleBooked = await _context.Bookings.AnyAsync(b =>
                b.VenueId == booking.VenueId && b.BookingDate == booking.BookingDate);
            if (doubleBooked)
                ModelState.AddModelError("", "This venue is already booked for the selected date. Please choose another date or venue.");

            if (ModelState.IsValid)
            {
                _context.Add(booking);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Booking created successfully.";
                return RedirectToAction(nameof(Index));
            }
            PopulateDropDowns(booking);
            return View(booking);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();
            PopulateDropDowns(booking);
            return View(booking);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Booking booking)
        {
            if (id != booking.BookingId) return NotFound();

            bool doubleBooked = await _context.Bookings.AnyAsync(b =>
                b.VenueId == booking.VenueId &&
                b.BookingDate == booking.BookingDate &&
                b.BookingId != booking.BookingId);
            if (doubleBooked)
                ModelState.AddModelError("", "This venue is already booked for the selected date.");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(booking);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Booking updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Bookings.Any(e => e.BookingId == booking.BookingId)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            PopulateDropDowns(booking);
            return View(booking);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var booking = await _context.Bookings
                .Include(b => b.Venue).Include(b => b.Event)
                .FirstOrDefaultAsync(m => m.BookingId == id);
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
                TempData["SuccessMessage"] = "Booking deleted.";
            }
            return RedirectToAction(nameof(Index));
        }

        private void PopulateDropDowns(Booking? booking = null)
        {
            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "VenueName", booking?.VenueId);
            ViewData["EventId"] = new SelectList(_context.Events, "EventId", "EventName", booking?.EventId);
        }
    }
}
