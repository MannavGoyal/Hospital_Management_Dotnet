    using HospitalManagement.Web.Models;
    using Microsoft.AspNetCore.Mvc;

    namespace HospitalManagement.Web.Controllers
    {
        public class LabBookingController : Controller
        {
            private readonly HospitalDbContext _context;

            public LabBookingController(HospitalDbContext context)
            {
                _context = context;
            }

            // Show all bookings
            public IActionResult Index()
            {
                var bookings = _context.LabBookings.ToList();
                return View(bookings);
            }

        // Open booking form
        // Open booking form
        public IActionResult Create(int visitId)
        {
            var visit = _context.PatientVisits
                .FirstOrDefault(v => v.VisitId == visitId);

            if (visit == null)
                return NotFound();

            var booking = new LabBookingViewModel
            {
                VisitId = visit.VisitId,
                Uhid = visit.Uhid,
                PatientName = visit.PatientName,
                BookingDate = DateOnly.FromDateTime(DateTime.Today)
            };

            return View(booking);
        }

        // Save booking
        [HttpPost]
        public IActionResult Create(LabBookingViewModel model)
        {
            if (model.BookingDate == null)
            {
                ModelState.AddModelError(
                    "BookingDate",
                    "Please select a booking date.");
            }
            else if (model.BookingDate <
                     DateOnly.FromDateTime(DateTime.Today))
            {
                ModelState.AddModelError(
                    "BookingDate",
                    "Booking date cannot be in the past.");
            }

            if (model.SelectedTests == null ||
            model.SelectedTests.Count == 0)
            {
                ModelState.AddModelError(
                    "",
                    "Please select at least one test.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var booking = _context.LabBookings
                .FirstOrDefault(b => b.VisitId == model.VisitId);

            if (booking == null)
            {
                booking = new LabBooking
                {
                    Uhid = model.Uhid,
                    PatientName = model.PatientName,
                    BookingDate = model.BookingDate,
                    VisitId = model.VisitId
                };

                _context.LabBookings.Add(booking);
                _context.SaveChanges();
            }

            foreach (var test in model.SelectedTests)
            {
                bool exists = _context.LabBookingTests.Any(t =>
                    t.BookingId == booking.BookingId &&
                    t.TestName == test);

                if (!exists)
                {
                    _context.LabBookingTests.Add(
                        new LabBookingTest
                        {
                            BookingId = booking.BookingId,
                            TestName = test
                        });
                }
            }

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // Edit booking
        public IActionResult Edit(int id)
            {
                var booking =
                    _context.LabBookings.Find(id);

                if (booking == null)
                    return NotFound();

                return View(booking);
            }

            [HttpPost]
            public IActionResult Edit(LabBooking booking, string[] selectedTests)
            {
                _context.LabBookings.Update(booking);
                _context.SaveChanges();

            foreach (var test in selectedTests)
            {
                LabBookingTest testEntry =
                    new LabBookingTest
                    {
                        BookingId = booking.BookingId,
                        TestName = test
                    };

                _context.LabBookingTests.Add(testEntry);
            }

            _context.SaveChanges();

            return RedirectToAction("ViewVisits", "Visit");
            }

        public IActionResult Print(int bookingId)
        {
            var booking = _context.LabBookings
                .FirstOrDefault(b => b.BookingId == bookingId);

            if (booking == null)
                return NotFound();

            var visit = _context.PatientVisits
            .FirstOrDefault(v => v.VisitId == booking.VisitId);

            ViewBag.Visit = visit;

            var tests = (from booked in _context.LabBookingTests
                         join master in _context.TestMasters
                         on booked.TestName equals master.TestName
                         where booked.BookingId == bookingId
                         select new
                         {
                             booked.TestName,
                             master.Price
                         }).ToList();

            ViewBag.Tests = tests;
            ViewBag.Total = tests.Sum(t => t.Price);

            return View(booking);
        }

        public IActionResult PrintReceipt(int visitId)
        {
            var booking = _context.LabBookings
                .FirstOrDefault(b => b.VisitId == visitId);

            if (booking == null)
            {
                TempData["Error"] = "No lab tests have been booked for this visit.";
                return RedirectToAction("ViewVisits", "Visit");
            }

            var visit = _context.PatientVisits
            .FirstOrDefault(v => v.VisitId == booking.VisitId);

            ViewBag.Visit = visit;

            var tests = (from booked in _context.LabBookingTests
                         join master in _context.TestMasters
                         on booked.TestName equals master.TestName
                         where booked.BookingId == booking.BookingId
                         select new
                         {
                             booked.TestName,
                             master.Price
                         }).ToList();

            ViewBag.Tests = tests;
            ViewBag.Total = tests.Sum(t => t.Price);

            return View("Print", booking);
        }

        // Delete booking
        public IActionResult Delete(int id)
            {
                var booking =
                    _context.LabBookings.Find(id);

                if (booking == null)
                    return NotFound();

                return View(booking);
            }

            [HttpPost, ActionName("Delete")]
            public IActionResult DeleteConfirmed(int id)
            {
                var booking =
                    _context.LabBookings.Find(id);

                if (booking != null)
                {
                    var tests = _context.LabBookingTests
                        .Where(t => t.BookingId == booking.BookingId)
                        .ToList();

                    _context.LabBookingTests.RemoveRange(tests);

                    _context.LabBookings.Remove(booking);

                    _context.SaveChanges();
                }

                return RedirectToAction(nameof(Index));
            }

            // View tests inside a booking
            public IActionResult Tests(int bookingId)
            {
                var tests = _context.LabBookingTests
                    .Where(t => t.BookingId == bookingId)
                    .ToList();

                return View(tests);
            }
        }
    }