using HospitalManagement.Web.Controllers;
using HospitalManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.Web.Tests;

public class VisitControllerTests
{
    private static Patient MakePatient(string uhid = "UH1")
        => new()
        {
            Uhid = uhid,
            Name = "John Doe",
            Age = 30,
            Gender = "Male",
            PhoneNumber = "9876543210",
            DoctorName = "Dr. Smith"
        };

    private static PatientVisit MakeVisit(
        string uhid = "UH1",
        string name = "John Doe",
        string phone = "9876543210")
        => new()
        {
            Uhid = uhid,
            PatientName = name,
            PhoneNumber = phone,
            Tests = "Fever",
            DoctorName = "Dr. Smith"
        };

    [Fact]
    public void Index_ReturnsViewVisitsWithAllVisits()
    {
        using var context = TestHelpers.CreateContext();
        context.Patients.Add(MakePatient());
        context.PatientVisits.Add(MakeVisit());
        context.PatientVisits.Add(MakeVisit());
        context.SaveChanges();

        var controller = new VisitController(context);

        var result = Assert.IsType<ViewResult>(controller.Index());
        Assert.Equal("ViewVisits", result.ViewName);
        var model = Assert.IsAssignableFrom<List<PatientVisit>>(result.Model);
        Assert.Equal(2, model.Count);
    }

    [Fact]
    public void Search_MatchesPatientNameOrPhone()
    {
        using var context = TestHelpers.CreateContext();
        context.Patients.Add(MakePatient());
        context.PatientVisits.Add(MakeVisit(name: "Alice", phone: "1112223333"));
        context.PatientVisits.Add(MakeVisit(name: "Bob", phone: "4445556666"));
        context.SaveChanges();

        var controller = new VisitController(context);

        var result = Assert.IsType<ViewResult>(controller.Search("Alice"));
        Assert.Equal("ViewVisits", result.ViewName);
        var model = Assert.IsAssignableFrom<List<PatientVisit>>(result.Model);
        var visit = Assert.Single(model);
        Assert.Equal("Alice", visit.PatientName);
    }

    [Fact]
    public void AddVisit_Get_PrefillsVisitFromPatient()
    {
        using var context = TestHelpers.CreateContext();
        var patient = MakePatient();
        context.Patients.Add(patient);
        context.Doctors.Add(new Doctor { DoctorName = "Dr. Smith" });
        context.SaveChanges();

        var controller = new VisitController(context);

        var result = Assert.IsType<ViewResult>(controller.AddVisit(patient.Id));
        var model = Assert.IsType<PatientVisit>(result.Model);
        Assert.Equal(patient.Uhid, model.Uhid);
        Assert.Equal(patient.Name, model.PatientName);
        Assert.Equal(DateOnly.FromDateTime(DateTime.Now), model.VisitDate);
        var doctors = Assert.IsAssignableFrom<List<Doctor>>(controller.ViewBag.Doctors);
        Assert.Single(doctors);
    }

    [Fact]
    public void AddVisit_Get_MissingPatient_ReturnsNotFound()
    {
        using var context = TestHelpers.CreateContext();
        var controller = new VisitController(context);

        Assert.IsType<NotFoundResult>(controller.AddVisit(999));
    }

    [Fact]
    public void AddVisit_Post_SavesVisitAndRedirectsToPatientIndex()
    {
        using var context = TestHelpers.CreateContext();
        context.Patients.Add(MakePatient());
        context.SaveChanges();

        var controller = new VisitController(context);

        var result = controller.AddVisit(MakeVisit(), "Save");

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.Equal("Patient", redirect.ControllerName);
        var saved = Assert.Single(context.PatientVisits);
        Assert.Equal(DateOnly.FromDateTime(DateTime.Now), saved.VisitDate);
    }

    [Fact]
    public void AddVisit_Post_BookTests_RedirectsToLabBookingCreate()
    {
        using var context = TestHelpers.CreateContext();
        context.Patients.Add(MakePatient());
        context.SaveChanges();

        var controller = new VisitController(context);
        var visit = MakeVisit();

        var result = controller.AddVisit(visit, "BookTests");

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Create", redirect.ActionName);
        Assert.Equal("LabBooking", redirect.ControllerName);
        Assert.Equal(visit.VisitId, redirect.RouteValues!["visitId"]);
    }

    [Fact]
    public void AddVisit_Post_InvalidModelState_ReturnsViewWithDoctors()
    {
        using var context = TestHelpers.CreateContext();
        context.Doctors.Add(new Doctor { DoctorName = "Dr. Smith" });
        context.SaveChanges();

        var controller = new VisitController(context);
        controller.ModelState.AddModelError("Tests", "Please enter the reason for visit.");
        var visit = MakeVisit();

        var result = Assert.IsType<ViewResult>(controller.AddVisit(visit, "Save"));

        Assert.Same(visit, result.Model);
        Assert.Empty(context.PatientVisits);
    }

    [Fact]
    public void ViewVisits_ReturnsAllVisits()
    {
        using var context = TestHelpers.CreateContext();
        context.Patients.Add(MakePatient());
        context.PatientVisits.Add(MakeVisit());
        context.SaveChanges();

        var controller = new VisitController(context);

        var result = Assert.IsType<ViewResult>(controller.ViewVisits());
        var model = Assert.IsAssignableFrom<List<PatientVisit>>(result.Model);
        Assert.Single(model);
    }
}
