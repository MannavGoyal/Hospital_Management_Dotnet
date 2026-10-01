using System;
using System.Collections.Generic;
using System.Data;

namespace WindowsFormsApp1
{
    internal class PatientDetails
    {
        public PatientDetails()
        {
            Gender = string.Empty;
            PhoneNumber = string.Empty;
            DoctorName = string.Empty;
        }

        public int Age { get; set; }

        public string Gender { get; set; }

        public string PhoneNumber { get; set; }

        public string DoctorName { get; set; }
    }

    /// <summary>
    /// Patient/visit queries shared by the HMS and lab booking forms.
    /// </summary>
    internal static class PatientVisitRepository
    {
        public static string FindUhid(string name, string phoneNumber)
        {
            return HospitalDatabase.ExecuteScalarString(
                @"SELECT UHID
                  FROM Patients
                  WHERE Name = @name
                  AND PhoneNumber = @phone",
                new Dictionary<string, object>
                {
                    { "@name", name },
                    { "@phone", phoneNumber }
                });
        }

        public static PatientDetails GetPatientDetails(string uhid)
        {
            PatientDetails details = new PatientDetails();

            bool found = HospitalDatabase.ReadFirstRow(
                @"SELECT Age, Gender, DoctorName, PhoneNumber
                  FROM Patients
                  WHERE UHID = @uhid",
                HospitalDatabase.Parameters("@uhid", uhid),
                row =>
                {
                    int age;
                    int.TryParse(ReadString(row, "Age"), out age);

                    details.Age = age;
                    details.Gender = ReadString(row, "Gender");
                    details.DoctorName = ReadString(row, "DoctorName");
                    details.PhoneNumber = ReadString(row, "PhoneNumber");
                });

            return found ? details : null;
        }

        /// <summary>
        /// Comma separated test names of the patient's most recent lab booking.
        /// </summary>
        public static string GetLatestBookedTests(string uhid)
        {
            return HospitalDatabase.ExecuteScalarString(
                @"SELECT STRING_AGG(lbt.TestName, ', ')
                  FROM LabBooking lb
                  JOIN LabBookingTests lbt
                      ON lb.BookingID = lbt.BookingID
                  WHERE lb.BookingID =
                  (
                      SELECT MAX(BookingID)
                      FROM LabBooking
                      WHERE UHID = @uhid
                  )",
                HospitalDatabase.Parameters("@uhid", uhid));
        }

        public static int? GetLatestVisitId(string uhid)
        {
            object result = HospitalDatabase.ExecuteScalar(
                @"SELECT TOP 1 VisitID
                  FROM PatientVisits
                  WHERE UHID = @uhid
                  ORDER BY VisitID DESC",
                HospitalDatabase.Parameters("@uhid", uhid));

            return result == null ? (int?)null : Convert.ToInt32(result);
        }

        /// <summary>
        /// Adds a visit for the patient, copying age/gender/phone from the
        /// patient record and the tests of their latest lab booking.
        /// </summary>
        public static void AddVisit(string uhid, string patientName)
        {
            PatientDetails details = GetPatientDetails(uhid) ?? new PatientDetails();

            HospitalDatabase.ExecuteNonQuery(
                @"INSERT INTO PatientVisits
                      (UHID, PatientName, Age, Gender, VisitDate, Tests, PhoneNumber)
                  VALUES
                      (@uhid, @name, @age, @gender, GETDATE(), @tests, @phone)",
                new Dictionary<string, object>
                {
                    { "@uhid", uhid },
                    { "@name", patientName },
                    { "@age", details.Age },
                    { "@gender", details.Gender },
                    { "@tests", GetLatestBookedTests(uhid) },
                    { "@phone", details.PhoneNumber }
                });
        }

        private static string ReadString(IDataRecord row, string columnName)
        {
            object value = row[columnName];
            return value == null || value == DBNull.Value
                ? string.Empty
                : value.ToString();
        }
    }
}
