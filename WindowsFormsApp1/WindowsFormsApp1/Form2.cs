    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Windows.Forms;

    namespace WindowsFormsApp1
    {
        public partial class LabBookingForm : Form
        {
            private bool _autoAddVisit = false;
            private string _initialUhid = string.Empty;
            private string _initialPatientName = string.Empty;
            public LabBookingForm()
            {
                InitializeComponent();
                this.Shown += LabBookingForm_Shown;
            }

            public LabBookingForm(string uhid, string patientName)
            {
                InitializeComponent();

                txtUHID.Text = uhid;
                txtPatientName.Text = patientName;
                this.Shown += LabBookingForm_Shown;
            }

            public LabBookingForm(string uhid, string patientName, bool autoAddVisit)
            {
                InitializeComponent();

                _initialUhid = uhid;
                _initialPatientName = patientName;
                _autoAddVisit = autoAddVisit;

                txtUHID.Text = uhid;
                txtPatientName.Text = patientName;
                this.Shown += LabBookingForm_Shown;
            }

            private void btnBookTests_Click(object sender, EventArgs e)
            {
                int? visitId = PatientVisitRepository.GetLatestVisitId(txtUHID.Text);

                if (visitId == null)
                {
                    // If no visit exists, try to create one automatically using available UHID/patient name
                    try
                    {
                        PatientVisitRepository.AddVisit(txtUHID.Text, txtPatientName.Text);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Failed to create visit: " + ex.Message);
                        return;
                    }

                    visitId = PatientVisitRepository.GetLatestVisitId(txtUHID.Text);
                    if (visitId == null)
                    {
                        MessageBox.Show("No visit found for this patient.");
                        return;
                    }
                }

                int bookingId = Convert.ToInt32(
                    HospitalDatabase.ExecuteScalar(
                        @"INSERT INTO LabBooking
(UHID, PatientName, BookingDate, VisitID)
OUTPUT INSERTED.BookingID
VALUES
(@uhid, @name, GETDATE(), @visitid)",
                        new Dictionary<string, object>
                        {
                            { "@uhid", txtUHID.Text },
                            { "@name", txtPatientName.Text },
                            { "@visitid", visitId.Value }
                        }));

                AddBookedTests(bookingId);

                MessageBox.Show("Tests booked successfully!");
            }

            /// <summary>
            /// Stores every checked test against the given booking.
            /// </summary>
            private void AddBookedTests(int bookingId)
            {
                foreach (var item in checkedListBoxTests.CheckedItems)
                {
                    HospitalDatabase.ExecuteNonQuery(
                        @"INSERT INTO LabBookingTests
                  (BookingID, TestName)
                  VALUES
                  (@bookingId, @testName)",
                        new Dictionary<string, object>
                        {
                            { "@bookingId", bookingId },
                            { "@testName", item.ToString() }
                        });
                }
            }

            private void btnViewBooking_Click(object sender, EventArgs e)
            {
                dataGridView1.DataSource = HospitalDatabase.ExecuteQuery(
                    @"SELECT
                      b.UHID,
                      b.PatientName,
                      t.TestName,
                      b.BookingDate
                      FROM LabBooking b
                      INNER JOIN LabBookingTests t
                      ON b.BookingID = t.BookingID");

                GridFormatting.ApplyVisitLayout(dataGridView1);
            }

            private void btnDelete_Click(object sender, EventArgs e)
            {
                int? bookingId = FindBookingId();

                if (bookingId == null)
                    return;

                HospitalDatabase.ExecuteNonQuery(
                    "DELETE FROM LabBookingTests WHERE BookingID=@id",
                    HospitalDatabase.Parameters("@id", bookingId.Value));

                HospitalDatabase.ExecuteNonQuery(
                    "DELETE FROM LabBooking WHERE BookingID=@id",
                    HospitalDatabase.Parameters("@id", bookingId.Value));

                MessageBox.Show("Booking deleted.");
            }

            /// <summary>
            /// Booking of the UHID currently shown, or null when there is none.
            /// </summary>
            private int? FindBookingId()
            {
                object result = HospitalDatabase.ExecuteScalar(
                    "SELECT BookingID FROM LabBooking WHERE UHID=@uhid",
                    HospitalDatabase.Parameters("@uhid", txtUHID.Text));

                return result == null ? (int?)null : Convert.ToInt32(result);
            }

            private void btnUpdate_Click(object sender, EventArgs e)
            {
                int? bookingId = FindBookingId();

                if (bookingId == null)
                {
                    MessageBox.Show("Booking not found.");
                    return;
                }

                HospitalDatabase.ExecuteNonQuery(
                    "UPDATE LabBooking SET PatientName=@name WHERE BookingID=@id",
                    new Dictionary<string, object>
                    {
                        { "@name", txtPatientName.Text },
                        { "@id", bookingId.Value }
                    });

                HospitalDatabase.ExecuteNonQuery(
                    "DELETE FROM LabBookingTests WHERE BookingID=@id",
                    HospitalDatabase.Parameters("@id", bookingId.Value));

                AddBookedTests(bookingId.Value);

                MessageBox.Show("Booking updated successfully!");
            }

            private void LabBookingForm_Click(object sender, EventArgs e)
            {
            }

            private void label1_Click(object sender, EventArgs e)
            {

            }

            private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
            {
                string report = "";

                report = report + "Lab Tests \n\n";
                report = report + "Patient Name: " + txtPatientName.Text + "\n\n";
                report = report + "UHID: " + txtUHID.Text + "\n\n";
                report = report + "Tests Booked: \n\n";

                foreach (var item in checkedListBoxTests.CheckedItems)
                {
                    report = report + item.ToString() + "\n";
                }

                e.Graphics.DrawString(
                    report,
                    new Font("Arial", 12),
                    Brushes.Black,
                    50, 50
                    );
            }

            private void btnPrint_Click(object sender, EventArgs e)
            {
                PrintDialog pd = new PrintDialog();
                pd.Document = printDocument1;

                if (pd.ShowDialog() == DialogResult.OK)
                {
                    printDocument1.Print();
                }
            }

            private void btnSearch_Click(object sender, EventArgs e)
            {
                for (int i = 0; i < checkedListBoxTests.Items.Count; i++)
                {
                    checkedListBoxTests.SetItemChecked(i, false);
                }

                string patientName = HospitalDatabase.ExecuteScalarString(
                    "SELECT PatientName FROM LabBooking WHERE UHID = @uhid",
                    HospitalDatabase.Parameters("@uhid", txtUHID.Text));

                if (string.IsNullOrEmpty(patientName))
                {
                    MessageBox.Show("Patient Not Found");
                    return;
                }

                txtPatientName.Text = patientName;

                HospitalDatabase.ReadRows(
                    @"SELECT t.TestName
                        FROM LabBooking b
                        INNER JOIN LabBookingTests t
                        ON b.BookingID = t.BookingID
                        WHERE b.UHID = @uhid",
                    HospitalDatabase.Parameters("@uhid", txtUHID.Text),
                    row => CheckTest(row["TestName"].ToString()));

                MessageBox.Show("Patient Found");

                dataGridView1.DataSource = HospitalDatabase.ExecuteQuery(
                    @"SELECT 
                            b.UHID,
                            b.PatientName,
                            t.TestName,
                            b.BookingDate
                          FROM LabBooking b
                          INNER JOIN LabBookingTests t
                          ON b.BookingID = t.BookingID
                          WHERE b.UHID = @uhid",
                    HospitalDatabase.Parameters("@uhid", txtUHID.Text));
            }

            private void CheckTest(string testName)
            {
                for (int i = 0; i < checkedListBoxTests.Items.Count; i++)
                {
                    if (checkedListBoxTests.Items[i].ToString() == testName)
                    {
                        checkedListBoxTests.SetItemChecked(i, true);
                    }
                }
            }

            private void LabBookingForm_Shown(object sender, EventArgs e)
            {
                if (_autoAddVisit)
                {
                    if (string.IsNullOrEmpty(_initialUhid))
                    {
                        MessageBox.Show("Auto-add visit: UHID is empty.");
                        return;
                    }

                    try
                    {
                        // debug: log start
                        System.IO.File.AppendAllText(System.IO.Path.Combine(System.IO.Path.GetTempPath(), "LabBookingAutoAdd.log"),
                            DateTime.Now + " - AutoAdd start for UHID=" + _initialUhid + "\n");

                        PatientVisitRepository.AddVisit(_initialUhid, _initialPatientName);

                        System.IO.File.AppendAllText(System.IO.Path.Combine(System.IO.Path.GetTempPath(), "LabBookingAutoAdd.log"),
                            DateTime.Now + " - AutoAdd completed for UHID=" + _initialUhid + "\n");
                    }
                    catch (Exception ex)
                    {
                        // show full exception and log it to help debugging
                        string msg = "Failed to add visit: " + ex.ToString();
                        System.IO.File.AppendAllText(System.IO.Path.Combine(System.IO.Path.GetTempPath(), "LabBookingAutoAdd.log"),
                            DateTime.Now + " - ERROR for UHID=" + _initialUhid + " - " + ex.ToString() + "\n");
                        MessageBox.Show(msg);
                    }
                }
            }

        }
    }
