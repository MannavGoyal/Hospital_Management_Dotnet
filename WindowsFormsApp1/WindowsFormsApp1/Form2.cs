using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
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
            OperationExecutor.Run(
                "Book lab tests",
                delegate
                {
                    if (checkedListBoxTests.CheckedItems.Count == 0)
                    {
                        MessageBox.Show("Please select at least one test.");
                        return;
                    }

                    string connectionString =
                        "Server=localhost;Database=HospitalDB;Trusted_Connection=True;TrustServerCertificate=True";

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        // Get latest VisitID

                        string visitQuery =
                            @"SELECT TOP 1 VisitID
                FROM PatientVisits
                WHERE UHID = @uhid
                ORDER BY VisitID DESC";

                        SqlCommand visitCmd = new SqlCommand(visitQuery, connection);

                        visitCmd.Parameters.AddWithValue("@uhid", txtUHID.Text);

                        object visitResult = visitCmd.ExecuteScalar();

                        if (visitResult == null)
                        {
                            // If no visit exists, try to create one automatically using available UHID/patient name
                            AddVisitForUhid(txtUHID.Text, txtPatientName.Text);

                            // re-query the latest VisitID
                            visitResult = visitCmd.ExecuteScalar();
                            if (visitResult == null)
                            {
                                MessageBox.Show("No visit found for this patient.");
                                return;
                            }
                        }

                        int visitId = Convert.ToInt32(visitResult);

                        using (SqlTransaction transaction = connection.BeginTransaction())
                        {
                            // Insert booking

                            string parentQuery =
                                @"INSERT INTO LabBooking
(UHID, PatientName, BookingDate, VisitID)
OUTPUT INSERTED.BookingID
VALUES
(@uhid, @name, GETDATE(), @visitid)";

                            SqlCommand parentCmd = new SqlCommand(
                                parentQuery,
                                connection,
                                transaction
                            );

                            parentCmd.Parameters.AddWithValue("@uhid", txtUHID.Text);

                            parentCmd.Parameters.AddWithValue("@name", txtPatientName.Text);

                            parentCmd.Parameters.AddWithValue("@visitid", visitId);

                            int bookingId = Convert.ToInt32(parentCmd.ExecuteScalar());

                            foreach (var item in checkedListBoxTests.CheckedItems)
                            {
                                string childQuery =
                                    @"INSERT INTO LabBookingTests
                  (BookingID, TestName)
                  VALUES
                  (@bookingId, @testName)";

                                using (
                                    SqlCommand childCmd = new SqlCommand(
                                        childQuery,
                                        connection,
                                        transaction
                                    )
                                )
                                {
                                    childCmd.Parameters.AddWithValue("@bookingId", bookingId);
                                    childCmd.Parameters.AddWithValue("@testName", item.ToString());

                                    if (childCmd.ExecuteNonQuery() == 0)
                                        throw new InvalidOperationException(
                                            "A selected test could not be booked."
                                        );
                                }
                            }

                            transaction.Commit();
                            MessageBox.Show("Tests booked successfully!");
                        }
                    }
                }
            );
        }

        private void btnViewBooking_Click(object sender, EventArgs e)
        {
            OperationExecutor.Run(
                "View lab bookings",
                delegate
                {
                    string connectionString =
                        "Server=localhost;Database=HospitalDB;Trusted_Connection=True;TrustServerCertificate=True";

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        string query =
                            @"SELECT
                      b.UHID,
                      b.PatientName,
                      t.TestName,
                      b.BookingDate
                      FROM LabBooking b
                      INNER JOIN LabBookingTests t
                      ON b.BookingID = t.BookingID";

                        SqlDataAdapter adapter = new SqlDataAdapter(query, connection);

                        DataTable table = new DataTable();

                        adapter.Fill(table);

                        dataGridView1.DataSource = table;
                        // Ensure wrapped cells and auto-sized rows so long test lists are visible
                        dataGridView1.AutoSizeRowsMode = System
                            .Windows
                            .Forms
                            .DataGridViewAutoSizeRowsMode
                            .AllCells;
                        dataGridView1.DefaultCellStyle.WrapMode = System
                            .Windows
                            .Forms
                            .DataGridViewTriState
                            .True;
                        if (dataGridView1.Columns["TestName"] != null)
                        {
                            var c = dataGridView1.Columns["TestName"];
                            c.AutoSizeMode = System
                                .Windows
                                .Forms
                                .DataGridViewAutoSizeColumnMode
                                .Fill;
                            c.DefaultCellStyle.WrapMode = System
                                .Windows
                                .Forms
                                .DataGridViewTriState
                                .True;
                        }
                        if (dataGridView1.Columns["Tests"] != null)
                        {
                            var c = dataGridView1.Columns["Tests"];
                            c.AutoSizeMode = System
                                .Windows
                                .Forms
                                .DataGridViewAutoSizeColumnMode
                                .Fill;
                            c.DefaultCellStyle.WrapMode = System
                                .Windows
                                .Forms
                                .DataGridViewTriState
                                .True;
                        }

                        // Make sure the Tests column wraps and fills remaining space
                        dataGridView1.AutoSizeRowsMode = System
                            .Windows
                            .Forms
                            .DataGridViewAutoSizeRowsMode
                            .AllCells;
                        dataGridView1.DefaultCellStyle.WrapMode = System
                            .Windows
                            .Forms
                            .DataGridViewTriState
                            .True;
                        if (dataGridView1.Columns["TestName"] != null)
                        {
                            var c = dataGridView1.Columns["TestName"];
                            c.AutoSizeMode = System
                                .Windows
                                .Forms
                                .DataGridViewAutoSizeColumnMode
                                .Fill;
                            c.DefaultCellStyle.WrapMode = System
                                .Windows
                                .Forms
                                .DataGridViewTriState
                                .True;
                        }
                        if (dataGridView1.Columns["Tests"] != null)
                        {
                            var c = dataGridView1.Columns["Tests"];
                            c.AutoSizeMode = System
                                .Windows
                                .Forms
                                .DataGridViewAutoSizeColumnMode
                                .Fill;
                            c.DefaultCellStyle.WrapMode = System
                                .Windows
                                .Forms
                                .DataGridViewTriState
                                .True;
                        }
                    }
                }
            );
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            OperationExecutor.Run(
                "Delete lab booking",
                delegate
                {
                    string connectionString =
                        "Server=localhost;Database=HospitalDB;Trusted_Connection=True;TrustServerCertificate=True";

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        string getBookingId = "SELECT BookingID FROM LabBooking WHERE UHID=@uhid";

                        SqlCommand cmd = new SqlCommand(getBookingId, connection);

                        cmd.Parameters.AddWithValue("@uhid", txtUHID.Text);

                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            int bookingId = Convert.ToInt32(result);
                            using (SqlTransaction transaction = connection.BeginTransaction())
                            {
                                using (
                                    SqlCommand childDelete = new SqlCommand(
                                        "DELETE FROM LabBookingTests WHERE BookingID=@id",
                                        connection,
                                        transaction
                                    )
                                )
                                {
                                    childDelete.Parameters.AddWithValue("@id", bookingId);
                                    childDelete.ExecuteNonQuery();
                                }

                                using (
                                    SqlCommand parentDelete = new SqlCommand(
                                        "DELETE FROM LabBooking WHERE BookingID=@id",
                                        connection,
                                        transaction
                                    )
                                )
                                {
                                    parentDelete.Parameters.AddWithValue("@id", bookingId);
                                    if (parentDelete.ExecuteNonQuery() == 0)
                                        throw new InvalidOperationException(
                                            "The lab booking could not be deleted."
                                        );
                                }

                                transaction.Commit();
                                MessageBox.Show("Booking deleted.");
                            }
                        }
                        else
                        {
                            MessageBox.Show("Booking not found.");
                        }
                    }
                }
            );
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            OperationExecutor.Run(
                "Update lab booking",
                delegate
                {
                    string connectionString =
                        "Server=localhost;Database=HospitalDB;Trusted_Connection=True;TrustServerCertificate=True";

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        // Get BookingID
                        string getBookingQuery =
                            "SELECT BookingID FROM LabBooking WHERE UHID=@uhid";

                        SqlCommand getCmd = new SqlCommand(getBookingQuery, connection);

                        getCmd.Parameters.AddWithValue("@uhid", txtUHID.Text);

                        object result = getCmd.ExecuteScalar();

                        if (result == null)
                        {
                            MessageBox.Show("Booking not found.");
                            return;
                        }

                        int bookingId = Convert.ToInt32(result);

                        using (SqlTransaction transaction = connection.BeginTransaction())
                        {
                            // Update patient name
                            string updateParent =
                                "UPDATE LabBooking SET PatientName=@name WHERE BookingID=@id";

                            SqlCommand parentCmd = new SqlCommand(
                                updateParent,
                                connection,
                                transaction
                            );

                            parentCmd.Parameters.AddWithValue("@name", txtPatientName.Text);
                            parentCmd.Parameters.AddWithValue("@id", bookingId);

                            if (parentCmd.ExecuteNonQuery() == 0)
                                throw new InvalidOperationException(
                                    "The lab booking could not be updated."
                                );

                            // Delete old tests
                            string deleteTests = "DELETE FROM LabBookingTests WHERE BookingID=@id";

                            SqlCommand deleteCmd = new SqlCommand(
                                deleteTests,
                                connection,
                                transaction
                            );

                            deleteCmd.Parameters.AddWithValue("@id", bookingId);

                            deleteCmd.ExecuteNonQuery();

                            // Insert newly selected tests
                            foreach (var item in checkedListBoxTests.CheckedItems)
                            {
                                string insertTest =
                                    @"INSERT INTO LabBookingTests
                      (BookingID, TestName)
                      VALUES
                      (@bookingId, @testName)";

                                using (
                                    SqlCommand testCmd = new SqlCommand(
                                        insertTest,
                                        connection,
                                        transaction
                                    )
                                )
                                {
                                    testCmd.Parameters.AddWithValue("@bookingId", bookingId);
                                    testCmd.Parameters.AddWithValue("@testName", item.ToString());

                                    if (testCmd.ExecuteNonQuery() == 0)
                                        throw new InvalidOperationException(
                                            "A selected test could not be saved."
                                        );
                                }
                            }

                            transaction.Commit();
                            MessageBox.Show("Booking updated successfully!");
                        }
                    }
                }
            );
        }

        private void LabBookingForm_Click(object sender, EventArgs e) { }

        private void label1_Click(object sender, EventArgs e) { }

        private void printDocument1_PrintPage(
            object sender,
            System.Drawing.Printing.PrintPageEventArgs e
        )
        {
            try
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

                using (Font font = new Font("Arial", 12))
                {
                    e.Graphics.DrawString(report, font, Brushes.Black, 50, 50);
                }
            }
            catch (Exception exception)
            {
                OperationExecutor.Report("Print lab report", exception);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            OperationExecutor.Run(
                "Print lab report",
                delegate
                {
                    PrintDialog pd = new PrintDialog();
                    using (pd)
                    {
                        pd.Document = printDocument1;

                        if (pd.ShowDialog() == DialogResult.OK)
                        {
                            printDocument1.Print();
                        }
                    }
                }
            );
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            OperationExecutor.Run(
                "Search lab booking",
                delegate
                {
                    string connectionString =
                        "Server=localhost;"
                        + "Database=HospitalDB;"
                        + "Trusted_Connection=True;"
                        + "TrustServerCertificate=True";

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        for (int i = 0; i < checkedListBoxTests.Items.Count; i++)
                        {
                            checkedListBoxTests.SetItemChecked(i, false);
                        }

                        string parentQuery =
                            "SELECT PatientName FROM LabBooking WHERE UHID = @uhid";

                        SqlCommand parentcmd = new SqlCommand(parentQuery, connection);

                        parentcmd.Parameters.AddWithValue("@uhid", txtUHID.Text);

                        object result = parentcmd.ExecuteScalar();

                        if (result == null)
                        {
                            MessageBox.Show("Patient Not Found");
                            return;
                        }

                        txtPatientName.Text = result.ToString();

                        string childQuery =
                            @"SELECT t.TestName
                        FROM LabBooking b
                        INNER JOIN LabBookingTests t
                        ON b.BookingID = t.BookingID
                        WHERE b.UHID = @uhid";

                        SqlCommand childcmd = new SqlCommand(childQuery, connection);

                        childcmd.Parameters.AddWithValue("@uhid", txtUHID.Text);

                        using (SqlDataReader reader = childcmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string testname = reader["TestName"].ToString();

                                for (int i = 0; i < checkedListBoxTests.Items.Count; i++)
                                {
                                    if (checkedListBoxTests.Items[i].ToString() == testname)
                                    {
                                        checkedListBoxTests.SetItemChecked(i, true);
                                    }
                                }
                            }
                        }

                        MessageBox.Show("Patient Found");

                        string gridQuery =
                            @"SELECT
                            b.UHID,
                            b.PatientName,
                            t.TestName,
                            b.BookingDate
                          FROM LabBooking b
                          INNER JOIN LabBookingTests t
                          ON b.BookingID = t.BookingID
                          WHERE b.UHID = @uhid";

                        SqlDataAdapter adapter = new SqlDataAdapter(gridQuery, connection);

                        adapter.SelectCommand.Parameters.AddWithValue("@uhid", txtUHID.Text);

                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        dataGridView1.DataSource = table;
                    }
                }
            );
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

                OperationExecutor.Run(
                    "Automatically add visit",
                    delegate
                    {
                        OperationExecutor.WriteLog(
                            DateTime.Now
                                + " - AutoAdd start for UHID="
                                + _initialUhid
                                + Environment.NewLine
                        );
                        AddVisitForUhid(_initialUhid, _initialPatientName);
                        OperationExecutor.WriteLog(
                            DateTime.Now
                                + " - AutoAdd completed for UHID="
                                + _initialUhid
                                + Environment.NewLine
                        );
                    }
                );
            }
        }

        private void AddVisitForUhid(string uhid, string patientName)
        {
            string connectionString =
                "Server=localhost;Database=HospitalDB;Trusted_Connection=True;TrustServerCertificate=True";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Get Age, Gender and PhoneNumber from Patients table
                string patientQuery =
                    @"SELECT Age, Gender, DoctorName, PhoneNumber FROM Patients WHERE UHID = @uhid";

                SqlCommand patientCmd = new SqlCommand(patientQuery, connection);
                patientCmd.Parameters.AddWithValue("@uhid", uhid);

                int age = 0;
                string gender = string.Empty;
                string phone = string.Empty;

                using (SqlDataReader reader = patientCmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        throw new InvalidOperationException(
                            "No patient was found for UHID '" + uhid + "'."
                        );
                    }

                    int.TryParse(reader["Age"].ToString(), out age);
                    gender = reader["Gender"].ToString();
                    phone = reader["PhoneNumber"].ToString();
                }

                // Get latest tests string for this UHID from LabBooking/LabBookingTests
                string testQuery =
                    @"
                SELECT STRING_AGG(lbt.TestName, ', ')
                FROM LabBooking lb
                JOIN LabBookingTests lbt
                    ON lb.BookingID = lbt.BookingID
                WHERE lb.BookingID =
                (
                    SELECT MAX(BookingID)
                    FROM LabBooking
                    WHERE UHID = @uhid
                )";

                SqlCommand testCmd = new SqlCommand(testQuery, connection);
                testCmd.Parameters.AddWithValue("@uhid", uhid);

                object testResult = testCmd.ExecuteScalar();

                string tests = string.Empty;
                if (testResult != null && testResult != DBNull.Value)
                {
                    tests = testResult.ToString();
                }

                // Insert Visit
                string insertQuery =
                    @"
                    INSERT INTO PatientVisits
                        (UHID, PatientName, Age, Gender, VisitDate, Tests, PhoneNumber)
                    VALUES
                        (@uhid, @name, @age, @gender, GETDATE(), @tests, @phone)";

                SqlCommand insertCmd = new SqlCommand(insertQuery, connection);
                insertCmd.Parameters.AddWithValue("@uhid", uhid);
                insertCmd.Parameters.AddWithValue("@name", patientName);
                insertCmd.Parameters.AddWithValue("@age", age);
                insertCmd.Parameters.AddWithValue("@gender", gender);
                insertCmd.Parameters.AddWithValue("@tests", tests);
                insertCmd.Parameters.AddWithValue("@phone", phone);

                insertCmd.ExecuteNonQuery();

                MessageBox.Show("Visit Added Successfully!");
            }
        }
    }
}
