using HospitalManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.Web.Controllers
{
    public class VisitController : Controller
    {
        private readonly HospitalDbContext _context;

        public VisitController(HospitalDbContext context)
        {
            _context = context;
        }

        public IActionResult Search(string? searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                return RedirectToAction(nameof(Index));
            }

            var visits = _context.PatientVisits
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
            var patient = _context.Patients
                .FirstOrDefault(p => p.Uhid == visit.Uhid);

            if (patient == null)
            {
                ModelState.AddModelError(nameof(visit.Uhid), "Unknown patient.");
            }

            if (!string.IsNullOrEmpty(visit.DoctorName) &&
                !_context.Doctors.Any(d => d.DoctorName == visit.DoctorName))
            {
                ModelState.AddModelError(
                    nameof(visit.DoctorName),
                    "Please select a doctor from the list.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Doctors = _context.Doctors.ToList();

                return View(visit);
            }

            // Demographics are owned by the patient record, never by the request.
            visit.PatientName = patient!.Name;
            visit.Age = patient.Age;
            visit.Gender = patient.Gender;
            visit.PhoneNumber = patient.PhoneNumber;

            visit.VisitDate =
                DateOnly.FromDateTime(DateTime.Now);

            _context.PatientVisits.Add(visit);
            _context.SaveChanges();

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