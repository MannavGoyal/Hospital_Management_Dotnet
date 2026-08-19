using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace HospitalManagement.Web.Models;

public partial class Patient
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
    public string? Name { get; set; }

    [Required(ErrorMessage = "Age is required")]
    [Range(0, 120, ErrorMessage = "Please enter valid age!")]
    public int? Age { get; set; }

    [StringLength(500)]
    public string? Disease { get; set; }

    [Required(ErrorMessage = "Gender is required")]
    public string? Gender { get; set; }

    [Required(ErrorMessage = "Phone Number is required!")]
    [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Phone Number must be exactly 10 digits!")]
    public string? PhoneNumber { get; set; }

    public int? DoctorId { get; set; }

    public virtual Doctor? Doctor { get; set; }
    [ValidateNever]
    public string Uhid { get; set; } = null!;

    public string? DoctorName { get; set; }

    public virtual ICollection<PatientVisit> PatientVisits { get; set; } = new List<PatientVisit>();
}
