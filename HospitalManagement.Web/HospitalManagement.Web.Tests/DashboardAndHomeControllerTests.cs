using HospitalManagement.Web.Controllers;
using HospitalManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.Web.Tests;

public class DashboardControllerTests
{
    [Fact]
    public void Index_ComputesCounts()
    {
        using var context = TestHelpers.CreateContext();
        var today = DateOnly.FromDateTime(DateTime.Today);
        context.Patients.Add(new Patient { Uhid = "UH1", Name = "John", Age = 30, Gender = "Male", PhoneNumber = "9876543210" });
        context.Doctors.Add(new Doctor { DoctorName = "Dr. Smith" });
        context.Doctors.Add(new Doctor { DoctorName = "Dr. Jones" });
        context.PatientVisits.Add(new PatientVisit
        {
            Uhid = "UH1",
            VisitDate = today,
            Tests = "Fever",
            DoctorName = "Dr. Smith"
        });
        context.PatientVisits.Add(new PatientVisit
        {
            Uhid = "UH1",
            VisitDate = today.AddDays(-1),
            Tests = "Cold",
            DoctorName = "Dr. Smith"
        });
        context.LabBookings.Add(new LabBooking { Uhid = "UH1", BookingDate = today });
        context.SaveChanges();

        var controller = new DashboardController(context);

        Assert.IsType<ViewResult>(controller.Index());
        Assert.Equal(1, controller.ViewBag.TotalPatients);
        Assert.Equal(2, controller.ViewBag.TotalDoctors);
        Assert.Equal(1, controller.ViewBag.TodayVisits);
        Assert.Equal(1, controller.ViewBag.TodayBookings);
    }

    [Fact]
    public void Index_EmptyDatabase_ReturnsZeroCounts()
    {
        using var context = TestHelpers.CreateContext();
        var controller = new DashboardController(context);

        Assert.IsType<ViewResult>(controller.Index());
        Assert.Equal(0, controller.ViewBag.TotalPatients);
        Assert.Equal(0, controller.ViewBag.TotalDoctors);
        Assert.Equal(0, controller.ViewBag.TodayVisits);
        Assert.Equal(0, controller.ViewBag.TodayBookings);
    }
}

public class HomeControllerTests
{
    [Fact]
    public void Index_ComputesCounts()
    {
        using var context = TestHelpers.CreateContext();
        context.Patients.Add(new Patient { Uhid = "UH1", Name = "John", Age = 30, Gender = "Male", PhoneNumber = "9876543210" });
        context.Doctors.Add(new Doctor { DoctorName = "Dr. Smith" });
        context.SaveChanges();

        var controller = new HomeController(context);

        Assert.IsType<ViewResult>(controller.Index());
        Assert.Equal(1, controller.ViewBag.TotalPatients);
        Assert.Equal(1, controller.ViewBag.TotalDoctors);
        Assert.Equal(0, controller.ViewBag.TodayVisits);
        Assert.Equal(0, controller.ViewBag.TodayBookings);
    }

    [Fact]
    public void Privacy_ReturnsView()
    {
        using var context = TestHelpers.CreateContext();
        var controller = new HomeController(context);

        Assert.IsType<ViewResult>(controller.Privacy());
    }

    [Fact]
    public void Error_ReturnsErrorViewModelWithRequestId()
    {
        using var context = TestHelpers.CreateContext();
        var controller = new HomeController(context);
        TestHelpers.SetHttpContext(controller);

        var result = Assert.IsType<ViewResult>(controller.Error());
        var model = Assert.IsType<ErrorViewModel>(result.Model);
        Assert.False(string.IsNullOrEmpty(model.RequestId));
        Assert.True(model.ShowRequestId);
    }
}

public class ErrorViewModelTests
{
    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("trace-id", true)]
    public void ShowRequestId_DependsOnRequestId(string? requestId, bool expected)
    {
        var model = new ErrorViewModel { RequestId = requestId };
        Assert.Equal(expected, model.ShowRequestId);
    }
}
