using HospitalManagement.Web.Models;

namespace HospitalManagement.Web.Services;

public class LabBookingReceiptService
{
    private readonly HospitalDbContext _context;

    public LabBookingReceiptService(HospitalDbContext context)
    {
        _context = context;
    }

    public LabReceipt BuildReceipt(int bookingId)
    {
        var tests = (from booked in _context.LabBookingTests
                     join master in _context.TestMasters
                     on booked.TestName equals master.TestName
                     where booked.BookingId == bookingId
                     select new LabTestLine(booked.TestName, master.Price))
                    .ToList();

        return new LabReceipt(tests, tests.Sum(t => t.Price));
    }
}
