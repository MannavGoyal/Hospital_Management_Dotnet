using System;
using System.Collections.Generic;

namespace HospitalManagement.Web.Models;

public partial class LabBookingTest
{
    public int TestBookingId { get; set; }

    public int? BookingId { get; set; }

    public string? TestName { get; set; }

    public virtual LabBooking? Booking { get; set; }
}
