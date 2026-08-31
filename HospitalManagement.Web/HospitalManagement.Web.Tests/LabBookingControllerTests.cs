using HospitalManagement.Web.Controllers;
using HospitalManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.Web.Tests;

public class LabBookingControllerTests
{
    private static Patient MakePatient(string uhid = "UH1")
        => new()
        {
            Uhid = uhid,
            Name = "John Doe",
            Age = 30,
            Gender = "Male",
            PhoneNumber = "9876543210"
        };

    private static PatientVisit MakeVisit(string uhid = "UH1")
        => new()
        {
            Uhid = uhid,
            PatientName = "John Doe",
            Tests = "Fever",
            DoctorName = "Dr. Smith"
        };

    private static LabBookingViewModel MakeModel(int visitId)
        => new()
        {
            VisitId = visitId,
            Uhid = "UH1",
            PatientName = "John Doe",
            BookingDate = DateOnly.FromDateTime(DateTime.Today),
            SelectedTests = new List<string> { "CBC" }
        };

    private static (HospitalDbContext Context, PatientVisit Visit) SeedVisit()
    {
        var context = TestHelpers.CreateContext();
        context.Patients.Add(MakePatient());
        var visit = MakeVisit();
        context.PatientVisits.Add(visit);
        context.SaveChanges();
        return (context, visit);
    }

    [Fact]
    public void Index_ReturnsViewWithAllBookings()
    {
        using var context = TestHelpers.CreateContext();
        context.LabBookings.Add(new LabBooking { Uhid = "UH1" });
        context.LabBookings.Add(new LabBooking { Uhid = "UH2" });
        context.SaveChanges();

        var controller = new LabBookingController(context);

        var result = Assert.IsType<ViewResult>(controller.Index());
        var model = Assert.IsAssignableFrom<List<LabBooking>>(result.Model);
        Assert.Equal(2, model.Count);
    }

    [Fact]
    public void Create_Get_ExistingVisit_PrefillsViewModel()
    {
        var (context, visit) = SeedVisit();
        using var _ = context;

        var controller = new LabBookingController(context);

        var result = Assert.IsType<ViewResult>(controller.Create(visit.VisitId));
        var model = Assert.IsType<LabBookingViewModel>(result.Model);
        Assert.Equal(visit.VisitId, model.VisitId);
        Assert.Equal(visit.Uhid, model.Uhid);
        Assert.Equal(DateOnly.FromDateTime(DateTime.Today), model.BookingDate);
    }

    [Fact]
    public void Create_Get_MissingVisit_ReturnsNotFound()
    {
        using var context = TestHelpers.CreateContext();
        var controller = new LabBookingController(context);

        Assert.IsType<NotFoundResult>(controller.Create(999));
    }

    [Fact]
    public void Create_Post_SavesBookingAndTests()
    {
        var (context, visit) = SeedVisit();
        using var _ = context;

        var controller = new LabBookingController(context);
        var model = MakeModel(visit.VisitId);
        model.SelectedTests = new List<string> { "CBC", "LFT" };

        var result = controller.Create(model);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        var booking = Assert.Single(context.LabBookings);
        Assert.Equal(visit.VisitId, booking.VisitId);
        Assert.Equal(2, context.LabBookingTests.Count());
    }

    [Fact]
    public void Create_Post_ExistingBooking_AddsOnlyNewTests()
    {
        var (context, visit) = SeedVisit();
        using var _ = context;

        var booking = new LabBooking { Uhid = "UH1", VisitId = visit.VisitId };
        context.LabBookings.Add(booking);
        context.SaveChanges();
        context.LabBookingTests.Add(new LabBookingTest
        {
            BookingId = booking.BookingId,
            TestName = "CBC"
        });
        context.SaveChanges();

        var controller = new LabBookingController(context);
        var model = MakeModel(visit.VisitId);
        model.SelectedTests = new List<string> { "CBC", "LFT" };

        controller.Create(model);

        Assert.Single(context.LabBookings);
        Assert.Equal(2, context.LabBookingTests.Count());
    }

    [Fact]
    public void Create_Post_PastBookingDate_ReturnsViewWithError()
    {
        using var context = TestHelpers.CreateContext();
        var controller = new LabBookingController(context);
        var model = MakeModel(1);
        model.BookingDate = DateOnly.FromDateTime(DateTime.Today).AddDays(-1);

        var result = Assert.IsType<ViewResult>(controller.Create(model));

        Assert.False(controller.ModelState.IsValid);
        Assert.True(controller.ModelState.ContainsKey("BookingDate"));
        Assert.Empty(context.LabBookings);
    }

    [Fact]
    public void Create_Post_MissingBookingDate_ReturnsViewWithError()
    {
        using var context = TestHelpers.CreateContext();
        var controller = new LabBookingController(context);
        var model = MakeModel(1);
        model.BookingDate = null;

        var result = Assert.IsType<ViewResult>(controller.Create(model));

        Assert.False(controller.ModelState.IsValid);
        Assert.True(controller.ModelState.ContainsKey("BookingDate"));
    }

    [Fact]
    public void Create_Post_NoTestsSelected_ReturnsViewWithError()
    {
        using var context = TestHelpers.CreateContext();
        var controller = new LabBookingController(context);
        var model = MakeModel(1);
        model.SelectedTests = new List<string>();

        var result = Assert.IsType<ViewResult>(controller.Create(model));

        Assert.False(controller.ModelState.IsValid);
        Assert.Empty(context.LabBookings);
    }

    [Fact]
    public void Edit_Get_ExistingBooking_ReturnsView()
    {
        using var context = TestHelpers.CreateContext();
        var booking = new LabBooking { Uhid = "UH1" };
        context.LabBookings.Add(booking);
        context.SaveChanges();

        var controller = new LabBookingController(context);

        var result = Assert.IsType<ViewResult>(controller.Edit(booking.BookingId));
        Assert.Same(booking, result.Model);
    }

    [Fact]
    public void Edit_Get_MissingBooking_ReturnsNotFound()
    {
        using var context = TestHelpers.CreateContext();
        var controller = new LabBookingController(context);

        Assert.IsType<NotFoundResult>(controller.Edit(999));
    }

    [Fact]
    public void Edit_Post_UpdatesBookingAndAddsTests()
    {
        using var context = TestHelpers.CreateContext();
        var booking = new LabBooking { Uhid = "UH1", PatientName = "Old" };
        context.LabBookings.Add(booking);
        context.SaveChanges();

        var controller = new LabBookingController(context);
        booking.PatientName = "New";

        var result = controller.Edit(booking, new[] { "CBC", "LFT" });

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("ViewVisits", redirect.ActionName);
        Assert.Equal("Visit", redirect.ControllerName);
        Assert.Equal("New", context.LabBookings.Single().PatientName);
        Assert.Equal(2, context.LabBookingTests.Count());
    }

    [Fact]
    public void Print_ExistingBooking_ComputesTotal()
    {
        var (context, visit) = SeedVisit();
        using var _ = context;

        var booking = new LabBooking { Uhid = "UH1", VisitId = visit.VisitId };
        context.LabBookings.Add(booking);
        context.TestMasters.Add(new TestMaster { TestName = "CBC", Price = 100m });
        context.TestMasters.Add(new TestMaster { TestName = "LFT", Price = 250m });
        context.SaveChanges();
        context.LabBookingTests.Add(new LabBookingTest { BookingId = booking.BookingId, TestName = "CBC" });
        context.LabBookingTests.Add(new LabBookingTest { BookingId = booking.BookingId, TestName = "LFT" });
        context.SaveChanges();

        var controller = new LabBookingController(context);

        var result = Assert.IsType<ViewResult>(controller.Print(booking.BookingId));
        Assert.Same(booking, result.Model);
        Assert.Equal(350m, controller.ViewBag.Total);
    }

    [Fact]
    public void Print_MissingBooking_ReturnsNotFound()
    {
        using var context = TestHelpers.CreateContext();
        var controller = new LabBookingController(context);

        Assert.IsType<NotFoundResult>(controller.Print(999));
    }

    [Fact]
    public void PrintReceipt_ExistingBooking_ReturnsPrintView()
    {
        var (context, visit) = SeedVisit();
        using var _ = context;

        var booking = new LabBooking { Uhid = "UH1", VisitId = visit.VisitId };
        context.LabBookings.Add(booking);
        context.TestMasters.Add(new TestMaster { TestName = "CBC", Price = 100m });
        context.SaveChanges();
        context.LabBookingTests.Add(new LabBookingTest { BookingId = booking.BookingId, TestName = "CBC" });
        context.SaveChanges();

        var controller = new LabBookingController(context);
        TestHelpers.SetTempData(controller);

        var result = Assert.IsType<ViewResult>(controller.PrintReceipt(visit.VisitId));
        Assert.Equal("Print", result.ViewName);
        Assert.Equal(100m, controller.ViewBag.Total);
    }

    [Fact]
    public void PrintReceipt_NoBooking_RedirectsWithError()
    {
        using var context = TestHelpers.CreateContext();
        var controller = new LabBookingController(context);
        TestHelpers.SetTempData(controller);

        var result = controller.PrintReceipt(999);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("ViewVisits", redirect.ActionName);
        Assert.Equal("Visit", redirect.ControllerName);
        Assert.Equal(
            "No lab tests have been booked for this visit.",
            controller.TempData["Error"]);
    }

    [Fact]
    public void Delete_Get_ExistingBooking_ReturnsView()
    {
        using var context = TestHelpers.CreateContext();
        var booking = new LabBooking { Uhid = "UH1" };
        context.LabBookings.Add(booking);
        context.SaveChanges();

        var controller = new LabBookingController(context);

        var result = Assert.IsType<ViewResult>(controller.Delete(booking.BookingId));
        Assert.Same(booking, result.Model);
    }

    [Fact]
    public void Delete_Get_MissingBooking_ReturnsNotFound()
    {
        using var context = TestHelpers.CreateContext();
        var controller = new LabBookingController(context);

        Assert.IsType<NotFoundResult>(controller.Delete(999));
    }

    [Fact]
    public void DeleteConfirmed_RemovesBookingAndItsTests()
    {
        using var context = TestHelpers.CreateContext();
        var booking = new LabBooking { Uhid = "UH1" };
        context.LabBookings.Add(booking);
        context.SaveChanges();
        context.LabBookingTests.Add(new LabBookingTest { BookingId = booking.BookingId, TestName = "CBC" });
        context.SaveChanges();

        var controller = new LabBookingController(context);

        var result = controller.DeleteConfirmed(booking.BookingId);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.Empty(context.LabBookings);
        Assert.Empty(context.LabBookingTests);
    }

    [Fact]
    public void DeleteConfirmed_MissingBooking_StillRedirects()
    {
        using var context = TestHelpers.CreateContext();
        var controller = new LabBookingController(context);

        var redirect = Assert.IsType<RedirectToActionResult>(controller.DeleteConfirmed(999));
        Assert.Equal("Index", redirect.ActionName);
    }

    [Fact]
    public void Tests_ReturnsTestsForBooking()
    {
        using var context = TestHelpers.CreateContext();
        context.LabBookingTests.Add(new LabBookingTest { BookingId = 1, TestName = "CBC" });
        context.LabBookingTests.Add(new LabBookingTest { BookingId = 2, TestName = "LFT" });
        context.SaveChanges();

        var controller = new LabBookingController(context);

        var result = Assert.IsType<ViewResult>(controller.Tests(1));
        var model = Assert.IsAssignableFrom<List<LabBookingTest>>(result.Model);
        var test = Assert.Single(model);
        Assert.Equal("CBC", test.TestName);
    }
}
