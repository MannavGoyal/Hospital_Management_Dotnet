using HospitalManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Web.Controllers
{
    public class LabBookingController : Controller
    {
        private readonly HospitalDbContext _context;
        private readonly ILogger<LabBookingController> _logger;

        public LabBookingController(HospitalDbContext context, ILogger<LabBookingController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // Show all bookings
        public IActionResult Index()
        {
            var bookings = _context.LabBookings.ToList();
            return View(bookings);
        }

        public IActionResult Create(int visitId)
        {
            var visit = _context.PatientVisits.FirstOrDefault(v => v.VisitId == visitId);

            if (visit == null)
                return NotFound();

            var booking = new LabBookingViewModel
            {
                VisitId = visit.VisitId,
                Uhid = visit.Uhid,
                PatientName = visit.PatientName,
                BookingDate = DateOnly.FromDateTime(DateTime.Today),
            };

            return View(booking);
        }

        // Save booking
        [HttpPost]
        public IActionResult Create(LabBookingViewModel model)
        {
            if (model.BookingDate == null)
            {
                ModelState.AddModelError("BookingDate", "Please select a booking date.");
            }
            else if (model.BookingDate < DateOnly.FromDateTime(DateTime.Today))
            {
                ModelState.AddModelError("BookingDate", "Booking date cannot be in the past.");
            }

            var selectedTests = model.SelectedTests;
            if (selectedTests == null || selectedTests.Count == 0)
            {
                ModelState.AddModelError("", "Please select at least one test.");
            }

            if (!ModelState.IsValid)
                return View(model);

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var booking = _context.LabBookings.FirstOrDefault(b => b.VisitId == model.VisitId);

                if (booking == null)
                {
                    booking = new LabBooking
                    {
                        Uhid = model.Uhid,
                        PatientName = model.PatientName,
                        BookingDate = model.BookingDate,
                        VisitId = model.VisitId,
                    };

                    _context.LabBookings.Add(booking);
                    _context.SaveChanges();
                }

                foreach (var test in selectedTests!)
                {
                    bool exists = _context.LabBookingTests.Any(t =>
                        t.BookingId == booking.BookingId && t.TestName == test
                    );

                    if (!exists)
                    {
                        _context.LabBookingTests.Add(
                            new LabBookingTest { BookingId = booking.BookingId, TestName = test }
                        );
                    }
                }

                _context.SaveChanges();
                transaction.Commit();
            }
            catch (DbUpdateException exception)
            {
                transaction.Rollback();
                _logger.LogError(
                    exception,
                    "Failed to create lab booking for visit {VisitId}.",
                    model.VisitId
                );
                ModelState.AddModelError(
                    string.Empty,
                    "The lab booking could not be saved. Please try again."
                );
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        // Edit booking
        public IActionResult Edit(int id)
        {
            var booking = _context.LabBookings.Find(id);

            if (booking == null)
                return NotFound();

            return View(booking);
        }

        [HttpPost]
        public IActionResult Edit(LabBooking booking, string[]? selectedTests)
        {
            if (!ModelState.IsValid)
                return View(booking);

            if (selectedTests == null)
            {
                ModelState.AddModelError(string.Empty, "Please select at least one test.");
                return View(booking);
            }

            var existingBooking = _context.LabBookings.FirstOrDefault(b =>
                b.BookingId == booking.BookingId
            );
            if (existingBooking == null)
                return NotFound();

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                existingBooking.Uhid = booking.Uhid;
                existingBooking.PatientName = booking.PatientName;
                existingBooking.BookingDate = booking.BookingDate;
                existingBooking.VisitId = booking.VisitId;

                foreach (var test in selectedTests)
                {
                    _context.LabBookingTests.Add(
                        new LabBookingTest
                        {
                            BookingId = existingBooking.BookingId,
                            TestName = test,
                        }
                    );
                }

                _context.SaveChanges();
                transaction.Commit();
            }
            catch (DbUpdateConcurrencyException exception)
            {
                transaction.Rollback();
                _logger.LogError(
                    exception,
                    "Concurrency failure while editing lab booking {BookingId}.",
                    booking.BookingId
                );
                ModelState.AddModelError(
                    string.Empty,
                    "The lab booking was changed by another request. Please reload and try again."
                );
                return View(booking);
            }
            catch (DbUpdateException exception)
            {
                transaction.Rollback();
                _logger.LogError(
                    exception,
                    "Failed to edit lab booking {BookingId}.",
                    booking.BookingId
                );
                ModelState.AddModelError(
                    string.Empty,
                    "The lab booking could not be saved. Please try again."
                );
                return View(booking);
            }

            return RedirectToAction("ViewVisits", "Visit");
        }

        public IActionResult Print(int bookingId)
        {
            var booking = _context.LabBookings.FirstOrDefault(b => b.BookingId == bookingId);

            if (booking == null)
                return NotFound();

            var visit = _context.PatientVisits.FirstOrDefault(v => v.VisitId == booking.VisitId);

            if (visit == null)
            {
                TempData["Error"] = "The visit for this booking could not be found.";
                return RedirectToAction("ViewVisits", "Visit");
            }

            ViewBag.Visit = visit;

            var tests = (
                from booked in _context.LabBookingTests
                join master in _context.TestMasters on booked.TestName equals master.TestName
                where booked.BookingId == bookingId
                select new { booked.TestName, master.Price }
            ).ToList();

            ViewBag.Tests = tests;
            ViewBag.Total = tests.Sum(t => t.Price);

            return View(booking);
        }

        public IActionResult PrintReceipt(int visitId)
        {
            var booking = _context.LabBookings.FirstOrDefault(b => b.VisitId == visitId);

            if (booking == null)
            {
                TempData["Error"] = "No lab tests have been booked for this visit.";
                return RedirectToAction("ViewVisits", "Visit");
            }

            var visit = _context.PatientVisits.FirstOrDefault(v => v.VisitId == booking.VisitId);

            if (visit == null)
            {
                TempData["Error"] = "The visit for this booking could not be found.";
                return RedirectToAction("ViewVisits", "Visit");
            }

            ViewBag.Visit = visit;

            var tests = (
                from booked in _context.LabBookingTests
                join master in _context.TestMasters on booked.TestName equals master.TestName
                where booked.BookingId == booking.BookingId
                select new { booked.TestName, master.Price }
            ).ToList();

            ViewBag.Tests = tests;
            ViewBag.Total = tests.Sum(t => t.Price);

            return View("Print", booking);
        }

        // Delete booking
        public IActionResult Delete(int id)
        {
            var booking = _context.LabBookings.Find(id);

            if (booking == null)
                return NotFound();

            return View(booking);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var booking = _context.LabBookings.Find(id);

            if (booking == null)
                return NotFound();

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var tests = _context
                    .LabBookingTests.Where(t => t.BookingId == booking.BookingId)
                    .ToList();

                _context.LabBookingTests.RemoveRange(tests);
                _context.LabBookings.Remove(booking);

                _context.SaveChanges();
                transaction.Commit();
            }
            catch (DbUpdateException exception)
            {
                transaction.Rollback();
                _logger.LogError(exception, "Failed to delete lab booking {BookingId}.", id);
                TempData["Error"] = "The lab booking could not be deleted. Please try again.";
            }

            return RedirectToAction(nameof(Index));
        }

        // View tests inside a booking
        public IActionResult Tests(int bookingId)
        {
            var tests = _context.LabBookingTests.Where(t => t.BookingId == bookingId).ToList();

            return View(tests);
        }
    }
}
