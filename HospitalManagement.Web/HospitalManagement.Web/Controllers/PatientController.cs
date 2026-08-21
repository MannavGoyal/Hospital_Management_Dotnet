using HospitalManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Web.Controllers;

public class PatientController : Controller
{
    private readonly HospitalDbContext _context;

    public PatientController(HospitalDbContext context)
    {
        _context = context;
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
            return View(patient);
        }
        bool exists =
            _context.Patients.Any(p =>
                p.PhoneNumber == patient.PhoneNumber);

        if (exists)
        {
            ViewBag.Error =
                "Patient already exists.";
            return View(patient);
        }

        patient.Uhid =
            "UH" + DateTime.Now.ToString("yyyyMMddHHmmssfff");

        _context.Patients.Add(patient);
        _context.SaveChanges();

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

    public IActionResult Search(string? searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
        {
            return RedirectToAction(nameof(Index));
        }

        var patients = _context.Patients
            .Include(p => p.Doctor)
            .Where(p =>
                (p.Name != null &&
                 p.Name.Contains(searchText))
                ||
                (p.PhoneNumber != null &&
                 p.PhoneNumber.Contains(searchText)))
            .ToList();

        return View("Index", patients);
    }

    [HttpPost]
    public IActionResult Edit(Patient patient)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Doctors = _context.Doctors.ToList();
            return View(patient);
        }

        // Update Patient
        _context.Patients.Update(patient);
        _context.SaveChanges();

        // Update all Visits of this patient
        var visits = _context.PatientVisits
            .Where(v => v.Uhid == patient.Uhid)
            .ToList();

        foreach (var visit in visits)
        {
            visit.PatientName = patient.Name;
            visit.Age = patient.Age;
            visit.Gender = patient.Gender;
            visit.PhoneNumber = patient.PhoneNumber;
        }

        // Update Lab Bookings
        var bookings = _context.LabBookings
            .Where(b => b.Uhid == patient.Uhid)
            .ToList();

        foreach (var booking in bookings)
        {
            booking.PatientName = patient.Name;
        }

        _context.SaveChanges();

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

        if (patient != null)
        {
            _context.Patients.Remove(patient);
            _context.SaveChanges();
        }

        return RedirectToAction(nameof(Index));
    }
}