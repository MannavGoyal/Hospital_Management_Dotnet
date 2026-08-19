using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
namespace HospitalManagement.Web.Models;

public partial class PatientVisit
{
    public int VisitId { get; set; }

    public string Uhid { get; set; } = null!;

    public DateOnly? VisitDate { get; set; }

    public string? PatientName { get; set; }

    public int? Age { get; set; }

    public string? Gender { get; set; }

    [Required(ErrorMessage = "Please enter the reason for visit.")]
    [StringLength(200, ErrorMessage = "Reason cannot exceed 200 characters.")]
    public string? Tests { get; set; }

    public string? PhoneNumber { get; set; }

    [Required(ErrorMessage = "Please select a doctor.")]
    public string? DoctorName { get; set; }

    public virtual ICollection<LabBooking> LabBookings { get; set; } = new List<LabBooking>();
    [ValidateNever]
    public virtual Patient Uh { get; set; } = null!;
}
