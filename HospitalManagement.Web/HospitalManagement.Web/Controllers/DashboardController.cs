using HospitalManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.Web.Controllers;

public class DashboardController : Controller
{
    private readonly HospitalDbContext _context;

    public DashboardController(HospitalDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        ViewBag.TotalPatients =
            _context.Patients.Count();

        ViewBag.TotalDoctors =
            _context.Doctors.Count();

        ViewBag.TodayVisits =
            _context.PatientVisits.Count(v =>
                v.VisitDate ==
                DateOnly.FromDateTime(DateTime.Today));

        ViewBag.TodayBookings =
            _context.LabBookings.Count(b =>
                b.BookingDate ==
                DateOnly.FromDateTime(DateTime.Today));

        return View();
    }
}