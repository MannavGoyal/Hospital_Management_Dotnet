    using System;
    using System.Collections.Generic;

    namespace HospitalManagement.Web.Models;

    public partial class LabBooking
    {
        public int BookingId { get; set; }

        public string? Uhid { get; set; }

        public string? PatientName { get; set; }

        public DateOnly? BookingDate { get; set; }

        public int? VisitId { get; set; }

        public virtual ICollection<LabBookingTest> LabBookingTests { get; set; } = new List<LabBookingTest>();

        public virtual PatientVisit? Visit { get; set; }
    }
