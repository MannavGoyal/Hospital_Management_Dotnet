using HospitalManagement.Web.Models;
using HospitalManagement.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.Web.Controllers;

public static class HospitalControllerExtensions
{
    public static void LoadDoctors(this Controller controller, HospitalDbContext context)
    {
        controller.ViewBag.Doctors = context.Doctors.ToList();
    }

    public static void LoadReceipt(
        this Controller controller,
        LabBookingReceiptService receipts,
        HospitalDbContext context,
        LabBooking booking)
    {
        controller.ViewBag.Visit = context.PatientVisits
            .FirstOrDefault(v => v.VisitId == booking.VisitId);

        var receipt = receipts.BuildReceipt(booking.BookingId);

        controller.ViewBag.Tests = receipt.Tests;
        controller.ViewBag.Total = receipt.Total;
    }
}
