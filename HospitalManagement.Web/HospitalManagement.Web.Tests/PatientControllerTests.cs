using HospitalManagement.Web.Controllers;
using HospitalManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.Web.Tests;

public class PatientControllerTests
{
    private static Patient MakePatient(
        string uhid,
        string name = "John Doe",
        string phone = "9876543210",
        int age = 30)
        => new()
        {
            Uhid = uhid,
            Name = name,
            PhoneNumber = phone,
            Age = age,
            Gender = "Male"
        };

    [Fact]
    public void Index_ReturnsViewWithAllPatients()
    {
        using var context = TestHelpers.CreateContext();
        context.Patients.Add(MakePatient("UH1"));
        context.Patients.Add(MakePatient("UH2", phone: "9876543211"));
        context.SaveChanges();

        var controller = new PatientController(context);

        var result = Assert.IsType<ViewResult>(controller.Index());
        var model = Assert.IsAssignableFrom<List<Patient>>(result.Model);
        Assert.Equal(2, model.Count);
    }

    [Fact]
    public void Create_Get_ReturnsViewWithDoctorsInViewBag()
    {
        using var context = TestHelpers.CreateContext();
        context.Doctors.Add(new Doctor { DoctorName = "Dr. Smith" });
        context.SaveChanges();

        var controller = new PatientController(context);

        var result = Assert.IsType<ViewResult>(controller.Create());
        var doctors = Assert.IsAssignableFrom<List<Doctor>>(controller.ViewBag.Doctors);
        Assert.Single(doctors);
    }

    [Fact]
    public void Create_Post_AddsPatientAndAssignsUhid()
    {
        using var context = TestHelpers.CreateContext();
        var controller = new PatientController(context);
        var patient = MakePatient(null!);

        var result = controller.Create(patient);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        var saved = Assert.Single(context.Patients);
        Assert.StartsWith("UH", saved.Uhid);
    }

    [Fact]
    public void Create_Post_InvalidModelState_ReturnsViewWithoutSaving()
    {
        using var context = TestHelpers.CreateContext();
        var controller = new PatientController(context);
        controller.ModelState.AddModelError("Name", "Name is required");
        var patient = MakePatient(null!, name: null!);

        var result = Assert.IsType<ViewResult>(controller.Create(patient));

        Assert.Same(patient, result.Model);
        Assert.Empty(context.Patients);
    }

    [Fact]
    public void Create_Post_DuplicatePhoneNumber_ReturnsViewWithError()
    {
        using var context = TestHelpers.CreateContext();
        context.Patients.Add(MakePatient("UH1"));
        context.SaveChanges();

        var controller = new PatientController(context);
        var duplicate = MakePatient(null!, name: "Jane Doe");

        var result = Assert.IsType<ViewResult>(controller.Create(duplicate));

        Assert.Equal("Patient already exists.", controller.ViewBag.Error);
        Assert.Single(context.Patients);
    }

    [Fact]
    public void Edit_Get_ExistingPatient_ReturnsView()
    {
        using var context = TestHelpers.CreateContext();
        var patient = MakePatient("UH1");
        context.Patients.Add(patient);
        context.SaveChanges();

        var controller = new PatientController(context);

        var result = Assert.IsType<ViewResult>(controller.Edit(patient.Id));
        Assert.Same(patient, result.Model);
    }

    [Fact]
    public void Edit_Get_MissingPatient_ReturnsNotFound()
    {
        using var context = TestHelpers.CreateContext();
        var controller = new PatientController(context);

        Assert.IsType<NotFoundResult>(controller.Edit(999));
    }

    [Fact]
    public void Edit_Post_UpdatesPatientVisitsAndBookings()
    {
        using var context = TestHelpers.CreateContext();
        var patient = MakePatient("UH1", name: "Old Name");
        context.Patients.Add(patient);
        context.PatientVisits.Add(new PatientVisit
        {
            Uhid = "UH1",
            PatientName = "Old Name",
            Tests = "Fever",
            DoctorName = "Dr. Smith"
        });
        context.LabBookings.Add(new LabBooking
        {
            Uhid = "UH1",
            PatientName = "Old Name"
        });
        context.SaveChanges();

        var controller = new PatientController(context);
        patient.Name = "New Name";

        var result = controller.Edit(patient);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.Equal("New Name", context.PatientVisits.Single().PatientName);
        Assert.Equal("New Name", context.LabBookings.Single().PatientName);
    }

    [Fact]
    public void Edit_Post_InvalidModelState_ReturnsViewWithDoctors()
    {
        using var context = TestHelpers.CreateContext();
        context.Doctors.Add(new Doctor { DoctorName = "Dr. Smith" });
        context.SaveChanges();

        var controller = new PatientController(context);
        controller.ModelState.AddModelError("Age", "Invalid age");
        var patient = MakePatient("UH1");

        var result = Assert.IsType<ViewResult>(controller.Edit(patient));

        Assert.Same(patient, result.Model);
        var doctors = Assert.IsAssignableFrom<List<Doctor>>(controller.ViewBag.Doctors);
        Assert.Single(doctors);
    }

    [Fact]
    public void Search_MatchesNameOrPhone()
    {
        using var context = TestHelpers.CreateContext();
        context.Patients.Add(MakePatient("UH1", name: "Alice"));
        context.Patients.Add(MakePatient("UH2", name: "Bob", phone: "1234567890"));
        context.Patients.Add(MakePatient("UH3", name: "Charlie", phone: "5551234567"));
        context.SaveChanges();

        var controller = new PatientController(context);

        var result = Assert.IsType<ViewResult>(controller.Search("123"));

        Assert.Equal("Index", result.ViewName);
        var model = Assert.IsAssignableFrom<List<Patient>>(result.Model);
        Assert.Equal(2, model.Count);
        Assert.DoesNotContain(model, p => p.Name == "Alice");
    }

    [Fact]
    public void History_ExistingPatient_ReturnsVisitsNewestFirst()
    {
        using var context = TestHelpers.CreateContext();
        var patient = MakePatient("UH1");
        context.Patients.Add(patient);
        context.PatientVisits.Add(new PatientVisit
        {
            Uhid = "UH1",
            VisitDate = new DateOnly(2024, 1, 1),
            Tests = "Checkup",
            DoctorName = "Dr. Smith"
        });
        context.PatientVisits.Add(new PatientVisit
        {
            Uhid = "UH1",
            VisitDate = new DateOnly(2025, 1, 1),
            Tests = "Follow-up",
            DoctorName = "Dr. Smith"
        });
        context.SaveChanges();

        var controller = new PatientController(context);

        var result = Assert.IsType<ViewResult>(controller.History(patient.Id));
        var model = Assert.IsAssignableFrom<List<PatientVisit>>(result.Model);
        Assert.Equal(2, model.Count);
        Assert.Equal(new DateOnly(2025, 1, 1), model[0].VisitDate);
        Assert.Same(patient, controller.ViewBag.Patient);
    }

    [Fact]
    public void History_MissingPatient_ReturnsNotFound()
    {
        using var context = TestHelpers.CreateContext();
        var controller = new PatientController(context);

        Assert.IsType<NotFoundResult>(controller.History(999));
    }

    [Fact]
    public void Delete_Get_ExistingPatient_ReturnsView()
    {
        using var context = TestHelpers.CreateContext();
        var patient = MakePatient("UH1");
        context.Patients.Add(patient);
        context.SaveChanges();

        var controller = new PatientController(context);

        var result = Assert.IsType<ViewResult>(controller.Delete(patient.Id));
        Assert.Same(patient, result.Model);
    }

    [Fact]
    public void Delete_Get_MissingPatient_ReturnsNotFound()
    {
        using var context = TestHelpers.CreateContext();
        var controller = new PatientController(context);

        Assert.IsType<NotFoundResult>(controller.Delete(999));
    }

    [Fact]
    public void DeleteConfirmed_RemovesPatient()
    {
        using var context = TestHelpers.CreateContext();
        var patient = MakePatient("UH1");
        context.Patients.Add(patient);
        context.SaveChanges();

        var controller = new PatientController(context);

        var result = controller.DeleteConfirmed(patient.Id);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.Empty(context.Patients);
    }

    [Fact]
    public void DeleteConfirmed_MissingPatient_StillRedirects()
    {
        using var context = TestHelpers.CreateContext();
        var controller = new PatientController(context);

        var redirect = Assert.IsType<RedirectToActionResult>(controller.DeleteConfirmed(999));
        Assert.Equal("Index", redirect.ActionName);
    }
}
