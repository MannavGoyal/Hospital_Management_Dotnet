using HospitalManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Web.Controllers
{
    public class VisitController : Controller
    {
        private readonly HospitalDbContext _context;
        private readonly ILogger<VisitController> _logger;

        public VisitController(
            HospitalDbContext context,
            ILogger<VisitController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Search(string searchText)
        {
            var visits = string.IsNullOrWhiteSpace(searchText)
                ? _context.PatientVisits.ToList()
                : _context.PatientVisits
                    .Where(v =>
                        (v.PatientName != null &&
                         v.PatientName.Contains(searchText))
                        ||
                        (v.PhoneNumber != null &&
                         v.PhoneNumber.Contains(searchText)))
                    .ToList();

            return View("ViewVisits", visits);
        }
        public IActionResult Index()
        {
            var visits = _context.PatientVisits.ToList();
            return View("ViewVisits", visits);
        }

        public IActionResult AddVisit(int patientId)
        {
            var patient = _context.Patients.Find(patientId);

            if (patient == null)
                return NotFound();

            var visit = new PatientVisit
            {
                Uhid = patient.Uhid,
                PatientName = patient.Name,
                Age = patient.Age,
                Gender = patient.Gender,
                PhoneNumber = patient.PhoneNumber,
                DoctorName = patient.DoctorName,
                VisitDate = DateOnly.FromDateTime(DateTime.Now)
            };
            ViewBag.Doctors = _context.Doctors.ToList();
            return View(visit);
        }

        [HttpPost]
        public IActionResult AddVisit(
    PatientVisit visit,
    string action)
        {
            if (!ModelState.IsValid)
            {
                var allErrors = ModelState
                    .Where(x => x.Value != null && x.Value.Errors.Count > 0)
                    .Select(x => new
                    {
                        Field = x.Key,
                        Errors = x.Value!.Errors.Select(e => e.ErrorMessage).ToList()
                    })
                    .ToList();
                var validationSummary = string.Join(
                    "; ",
                    allErrors.Select(error =>
                        error.Field + ": " + string.Join(", ", error.Errors)));

                ViewBag.Doctors = _context.Doctors.ToList();
                _logger.LogWarning(
                    "Validation failed while adding a visit: {ValidationErrors}",
                    validationSummary);

                return View(visit);
            }

            visit.VisitDate =
                DateOnly.FromDateTime(DateTime.Now);

            try
            {
                _context.PatientVisits.Add(visit);
                _context.SaveChanges();
            }
            catch (DbUpdateException exception)
            {
                _logger.LogError(exception, "Failed to add a visit for UHID {Uhid}.", visit.Uhid);
                ModelState.AddModelError(
                    string.Empty,
                    "The visit could not be saved. Please try again.");
                ViewBag.Doctors = _context.Doctors.ToList();
                return View(visit);
            }

            if (action == "BookTests")
            {
                return RedirectToAction(
                    "Create",
                    "LabBooking",
                    new { visitId = visit.VisitId });
            }

            return RedirectToAction(
                "Index",
                "Patient");
        }

        public IActionResult ViewVisits()
        {
            var visits = _context.PatientVisits.ToList();
            return View(visits);
        }
    }
}