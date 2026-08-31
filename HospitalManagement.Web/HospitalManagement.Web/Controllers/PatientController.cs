using HospitalManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Web.Controllers;

public class PatientController : Controller
{
    private readonly HospitalDbContext _context;
    private readonly ILogger<PatientController> _logger;

    public PatientController(
        HospitalDbContext context,
        ILogger<PatientController> logger)
    {
        _context = context;
        _logger = logger;
    }

    public IActionResult Index()
    {
        var patients = _context.Patients
            .Include(p => p.Doctor)
            .ToList();

        return View(patients);
    }

    public IActionResult Create()
    {
        ViewBag.Doctors = _context.Doctors.ToList();

        return View();
    }

    [HttpPost]
    public IActionResult Create(Patient patient)
    {
        if(!ModelState.IsValid)
        {
            ViewBag.Doctors = _context.Doctors.ToList();
            return View(patient);
        }
        bool exists =
            _context.Patients.Any(p =>
                p.PhoneNumber == patient.PhoneNumber);

        if (exists)
        {
            ViewBag.Error =
                "Patient already exists.";
            ViewBag.Doctors = _context.Doctors.ToList();
            return View(patient);
        }

        patient.Uhid =
            "UH" + DateTime.Now.ToString("yyyyMMddHHmmssfff");

        try
        {
            _context.Patients.Add(patient);
            _context.SaveChanges();
        }
        catch (DbUpdateException exception)
        {
            _logger.LogError(exception, "Failed to create patient with phone number {PhoneNumber}.", patient.PhoneNumber);
            ModelState.AddModelError(
                string.Empty,
                "The patient could not be saved. Please check the details and try again.");
            ViewBag.Doctors = _context.Doctors.ToList();
            return View(patient);
        }

        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(int id)
    {
        var patient =
            _context.Patients.Find(id);

        if (patient == null)
            return NotFound();

        ViewBag.Doctors =
            _context.Doctors.ToList();

        return View(patient);
    }

    public IActionResult Search(string searchText)
    {
        var patients = _context.Patients
            .Include(p => p.Doctor);

        var results = string.IsNullOrWhiteSpace(searchText)
            ? patients.ToList()
            : patients
                .Where(p =>
                    (p.Name != null &&
                     p.Name.Contains(searchText))
                    ||
                    (p.PhoneNumber != null &&
                     p.PhoneNumber.Contains(searchText)))
                .ToList();

        return View("Index", results);
    }

    [HttpPost]
    public IActionResult Edit(Patient patient)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Doctors = _context.Doctors.ToList();
            return View(patient);
        }

        var existingPatient = _context.Patients.FirstOrDefault(p => p.Id == patient.Id);
        if (existingPatient == null)
            return NotFound();

        using var transaction = _context.Database.BeginTransaction();
        try
        {
            existingPatient.Name = patient.Name;
            existingPatient.Age = patient.Age;
            existingPatient.Disease = patient.Disease;
            existingPatient.Gender = patient.Gender;
            existingPatient.PhoneNumber = patient.PhoneNumber;
            existingPatient.DoctorId = patient.DoctorId;
            existingPatient.DoctorName = patient.DoctorName;

            var visits = _context.PatientVisits
                .Where(v => v.Uhid == existingPatient.Uhid)
                .ToList();

            foreach (var visit in visits)
            {
                visit.PatientName = patient.Name;
                visit.Age = patient.Age;
                visit.Gender = patient.Gender;
                visit.PhoneNumber = patient.PhoneNumber;
            }

            var bookings = _context.LabBookings
                .Where(b => b.Uhid == existingPatient.Uhid)
                .ToList();

            foreach (var booking in bookings)
            {
                booking.PatientName = patient.Name;
            }

            _context.SaveChanges();
            transaction.Commit();
        }
        catch (DbUpdateConcurrencyException exception)
        {
            transaction.Rollback();
            _logger.LogError(exception, "Concurrency failure while editing patient {PatientId}.", patient.Id);
            ModelState.AddModelError(
                string.Empty,
                "The patient was changed by another request. Please reload and try again.");
            ViewBag.Doctors = _context.Doctors.ToList();
            return View(patient);
        }
        catch (DbUpdateException exception)
        {
            transaction.Rollback();
            _logger.LogError(exception, "Failed to edit patient {PatientId}.", patient.Id);
            ModelState.AddModelError(
                string.Empty,
                "The patient and related records could not be saved. Please try again.");
            ViewBag.Doctors = _context.Doctors.ToList();
            return View(patient);
        }

        return RedirectToAction(nameof(Index));
    }

    public IActionResult History(int id)
    {
        var patient = _context.Patients.FirstOrDefault(p => p.Id == id);

        if (patient == null)
            return NotFound();

        var visits = _context.PatientVisits
            .Where(v => v.Uhid == patient.Uhid)
            .OrderByDescending(v => v.VisitDate)
            .ToList();

        ViewBag.Patient = patient;

        return View(visits);
    }

    public IActionResult Delete(int id)
    {
        var patient =
            _context.Patients.Find(id);

        if (patient == null)
            return NotFound();

        return View(patient);
    }

    [HttpPost, ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        var patient =
            _context.Patients.Find(id);

        if (patient == null)
            return NotFound();

        _context.Patients.Remove(patient);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }
}