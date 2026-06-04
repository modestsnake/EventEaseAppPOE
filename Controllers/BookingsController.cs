using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventEaseApp.Data;
using EventEaseApp.Models;

namespace EventEaseApp.Controllers
{
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Bookings
        // Part 3 Requirement: Advanced filtering and consolidated search view
        public async Task<IActionResult> Index(SearchViewModel searchModel)
        {
            var bookingsQuery = _context.Bookings
                .Include(b => b.Event)
                    .ThenInclude(e => e.EventType)
                .Include(b => b.Venue)
                .AsQueryable();

            // 1. Text Search (Case-insensitive)
            if (!string.IsNullOrEmpty(searchModel.SearchString))
            {
                string search = searchModel.SearchString.ToLower();
                bookingsQuery = bookingsQuery.Where(b => 
                    b.Event.Name.ToLower().Contains(search) || 
                    b.Venue.Name.ToLower().Contains(search) ||
                    (b.Event.Description != null && b.Event.Description.ToLower().Contains(search)));
            }

            // 2. Event Type Filter
            if (searchModel.EventTypeID.HasValue)
            {
                bookingsQuery = bookingsQuery.Where(b => b.Event.EventTypeID == searchModel.EventTypeID);
            }

            // 3. Venue Filter
            if (searchModel.VenueID.HasValue)
            {
                bookingsQuery = bookingsQuery.Where(b => b.VenueID == searchModel.VenueID);
            }

            // 4. Date Range Filter
            if (searchModel.StartDate.HasValue)
            {
                bookingsQuery = bookingsQuery.Where(b => b.BookingDate >= searchModel.StartDate.Value);
            }
            if (searchModel.EndDate.HasValue)
            {
                bookingsQuery = bookingsQuery.Where(b => b.BookingDate <= searchModel.EndDate.Value);
            }

            // 5. Availability Filter (Simplified for Part 3)
            // Only show bookings that are "Confirmed"
            if (searchModel.OnlyAvailable)
            {
                bookingsQuery = bookingsQuery.Where(b => b.Status == "Confirmed");
            }

            searchModel.Bookings = await bookingsQuery.OrderByDescending(b => b.BookingDate).ToListAsync();
            
            // Populate Dropdowns
            searchModel.EventTypes = new SelectList(await _context.EventTypes.ToListAsync(), "EventTypeID", "Name", searchModel.EventTypeID);
            searchModel.Venues = new SelectList(await _context.Venues.ToListAsync(), "VenueID", "Name", searchModel.VenueID);

            return View(searchModel);
        }

        // GET: Bookings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .FirstOrDefaultAsync(m => m.BookingID == id);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        // GET: Bookings/Create
        public IActionResult Create()
        {
            ViewData["EventID"] = new SelectList(_context.Events, "EventID", "Name");
            ViewData["VenueID"] = new SelectList(_context.Venues, "VenueID", "Name");
            return View();
        }

        // POST: Bookings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BookingID,VenueID,EventID,BookingDate,Status")] Booking booking)
        {
            if (ModelState.IsValid)
            {
                // Double Booking Validation
                var existingBooking = await _context.Bookings
                    .AnyAsync(b => b.VenueID == booking.VenueID && b.BookingDate.Date == booking.BookingDate.Date);

                if (existingBooking)
                {
                    ModelState.AddModelError("", "This venue is already booked for the selected date.");
                    ViewData["EventID"] = new SelectList(_context.Events, "EventID", "Name", booking.EventID);
                    ViewData["VenueID"] = new SelectList(_context.Venues, "VenueID", "Name", booking.VenueID);
                    return View(booking);
                }

                _context.Add(booking);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["EventID"] = new SelectList(_context.Events, "EventID", "Name", booking.EventID);
            ViewData["VenueID"] = new SelectList(_context.Venues, "VenueID", "Name", booking.VenueID);
            return View(booking);
        }

        // GET: Bookings/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
            {
                return NotFound();
            }
            ViewData["EventID"] = new SelectList(_context.Events, "EventID", "Name", booking.EventID);
            ViewData["VenueID"] = new SelectList(_context.Venues, "VenueID", "Name", booking.VenueID);
            return View(booking);
        }

        // POST: Bookings/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BookingID,VenueID,EventID,BookingDate,Status")] Booking booking)
        {
            if (id != booking.BookingID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Double Booking Validation for Edit
                    var existingBooking = await _context.Bookings
                        .AnyAsync(b => b.VenueID == booking.VenueID 
                                    && b.BookingDate.Date == booking.BookingDate.Date 
                                    && b.BookingID != booking.BookingID);

                    if (existingBooking)
                    {
                        ModelState.AddModelError("", "This venue is already booked for the selected date.");
                        ViewData["EventID"] = new SelectList(_context.Events, "EventID", "Name", booking.EventID);
                        ViewData["VenueID"] = new SelectList(_context.Venues, "VenueID", "Name", booking.VenueID);
                        return View(booking);
                    }

                    _context.Update(booking);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookingExists(booking.BookingID))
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
            ViewData["EventID"] = new SelectList(_context.Events, "EventID", "Name", booking.EventID);
            ViewData["VenueID"] = new SelectList(_context.Venues, "VenueID", "Name", booking.VenueID);
            return View(booking);
        }

        // GET: Bookings/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .FirstOrDefaultAsync(m => m.BookingID == id);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        // POST: Bookings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BookingExists(int id)
        {
            return _context.Bookings.Any(e => e.BookingID == id);
        }
    }
}
