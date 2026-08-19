using System.Diagnostics;
using HospitalManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Web.Controllers
{
    public class HomeController : Controller
    {

        private readonly HospitalDbContext _context;

        public HomeController(HospitalDbContext context)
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

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
