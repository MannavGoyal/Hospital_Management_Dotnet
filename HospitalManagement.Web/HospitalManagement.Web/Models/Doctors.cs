namespace HospitalManagement.Web.Models;

public partial class Doctor
{
    public int DoctorId { get; set; }

    public string? DoctorName { get; set; }

    public string? Specialization { get; set; }

    public string? PhoneNumber { get; set; }
}