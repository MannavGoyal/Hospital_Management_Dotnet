using HospitalManagement.Web.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Web.Tests;

public class TestHospitalDbContext : HospitalDbContext
{
    public TestHospitalDbContext(DbContextOptions<HospitalDbContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Skip the base SQL Server configuration so the in-memory provider is used.
    }
}

public static class TestHelpers
{
    public static HospitalDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<HospitalDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new TestHospitalDbContext(options);
    }

    public static void SetHttpContext(Controller controller)
    {
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
    }

    public static void SetTempData(Controller controller)
    {
        SetHttpContext(controller);
        controller.TempData = new TempDataDictionary(
            controller.HttpContext,
            new FakeTempDataProvider());
    }

    private class FakeTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object?> LoadTempData(HttpContext context)
            => new Dictionary<string, object?>();

        public void SaveTempData(HttpContext context, IDictionary<string, object?> values)
        {
        }
    }
}
