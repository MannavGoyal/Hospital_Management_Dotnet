using System.Diagnostics;
using HospitalManagement.Web.Models;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.Web.Controllers
{
    public class HomeController : Controller
    {

        private readonly HospitalDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(
            HospitalDbContext context,
            ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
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
        public IActionResult Error(int? statusCode)
        {
            var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            var exceptionFeature =
                HttpContext.Features.Get<IExceptionHandlerPathFeature>();
            var statusCodeFeature =
                HttpContext.Features.Get<IStatusCodeReExecuteFeature>();
            var requestPath =
                statusCodeFeature?.OriginalPath ?? HttpContext.Request.Path.ToString();

            if (exceptionFeature?.Error is Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Unhandled exception for request {RequestPath} with RequestId {RequestId}.",
                    requestPath,
                    requestId);
            }
            else if (statusCode.HasValue)
            {
                _logger.LogWarning(
                    "Request {RequestPath} returned status code {StatusCode} with RequestId {RequestId}.",
                    requestPath,
                    statusCode.Value,
                    requestId);
            }

            return View(new ErrorViewModel { RequestId = requestId });
        }
    }
}
