namespace HospitalManagement.Web.Models
{
    public class LabBookingViewModel
    {
        public string? Uhid { get; set; }

        public string? PatientName { get; set; }

        public DateOnly? BookingDate { get; set; }

        public int? VisitId { get; set; }

        public List<string> SelectedTests { get; set; } = new();
    }
}