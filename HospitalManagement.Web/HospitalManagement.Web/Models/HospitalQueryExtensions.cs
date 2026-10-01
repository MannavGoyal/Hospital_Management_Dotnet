namespace HospitalManagement.Web.Models;

public static class HospitalQueryExtensions
{
    public static IQueryable<Patient> SearchByNameOrPhone(
        this IQueryable<Patient> patients,
        string? searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
            return patients;

        return patients.Where(p =>
            (p.Name != null && p.Name.Contains(searchText))
            ||
            (p.PhoneNumber != null && p.PhoneNumber.Contains(searchText)));
    }

    public static IQueryable<PatientVisit> SearchByNameOrPhone(
        this IQueryable<PatientVisit> visits,
        string? searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
            return visits;

        return visits.Where(v =>
            (v.PatientName != null && v.PatientName.Contains(searchText))
            ||
            (v.PhoneNumber != null && v.PhoneNumber.Contains(searchText)));
    }
}
