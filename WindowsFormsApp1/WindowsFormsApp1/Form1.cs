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
    public partial class HMS : Form
    {
        public HMS()
        {
            InitializeComponent();
            // Ensure DataGridView column sizing logic runs after any binding
            this.dataGridView1.DataBindingComplete += DataGridView1_DataBindingComplete;
        }

        private void DataGridView1_DataBindingComplete(
            object sender,
            System.Windows.Forms.DataGridViewBindingCompleteEventArgs e
        )
        {
            var dgv = this.dataGridView1;
            if (dgv.DataSource == null)
                return;

            // Wrap long cells and auto-size rows
            dgv.DefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgv.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;

            // Default to Fill so Tests can take remaining space
            dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            // Tight columns: VisitID, Age, VisitDate, Gender
            Action<string, int> makeTight = (colName, minWidth) =>
            {
                if (dgv.Columns.Contains(colName))
                {
                    var c = dgv.Columns[colName];
                    c.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
                    c.MinimumWidth = Math.Max(minWidth, 30);
                    // align numbers to center/right
                    c.DefaultCellStyle.Alignment = System
                        .Windows
                        .Forms
                        .DataGridViewContentAlignment
                        .MiddleCenter;
                }
            };

            makeTight("VisitID", 40);
            makeTight("Age", 40);
            makeTight("VisitDate", 90);
            if (dgv.Columns.Contains("Gender"))
                dgv.Columns["Gender"].AutoSizeMode = System
                    .Windows
                    .Forms
                    .DataGridViewAutoSizeColumnMode
                    .AllCells;

            // PatientName: size to content but allow reasonable width
            if (dgv.Columns.Contains("PatientName"))
            {
                var c = dgv.Columns["PatientName"];
                c.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
                c.MinimumWidth = 100;
            }

            // Tests should fill remaining space and wrap
            if (dgv.Columns.Contains("Tests"))
            {
                var c = dgv.Columns["Tests"];
                c.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
                c.DefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
                c.MinimumWidth = 120;
                // give Tests a larger fill weight
                c.FillWeight = 200;
            }

            // Reduce FillWeight for tight columns so Tests gets space
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (
                    col.AutoSizeMode == System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells
                )
                    col.FillWeight = 10;
                else if (
                    col.AutoSizeMode
                    == System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells
                )
                    col.FillWeight = 40;
            }
        }

        private string GetGenderValue()
        {
            // Return selected item if present, otherwise the text (keeps backward compatibility)
            if (txtGender.SelectedItem != null)
                return txtGender.SelectedItem.ToString();

            return txtGender.Text ?? string.Empty;
        }

        private void SetGenderValue(string gender)
        {
            if (string.IsNullOrEmpty(gender))
            {
                txtGender.SelectedIndex = -1;
                txtGender.Text = string.Empty;
                return;
            }

            // If the combo contains the value, select it; otherwise set the text
            if (txtGender.Items.Contains(gender))
                txtGender.SelectedItem = gender;
            else
                txtGender.Text = gender;
        }

        private void label2_Click(object sender, EventArgs e) { }

        private void label1_Click(object sender, EventArgs e) { }

        private void sbmt_Click(object sender, EventArgs e)
        {
            OperationExecutor.Run(
                "Add patient",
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

                        // Check if patient already exists
                        string checkQuery =
                            "SELECT COUNT(*) FROM Patients WHERE PhoneNumber = @phone";

                        SqlCommand checkCmd = new SqlCommand(checkQuery, connection);

                        checkCmd.Parameters.AddWithValue("@phone", txtphoneno.Text);

                        int count = (int)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            MessageBox.Show("Patient already exists. Please use Search.");

                            return;
                        }

                        // Generate UHID
                        string uhid = "UH" + DateTime.Now.ToString("yyyyMMddHHmmssfff");

                        string query =
                            @"INSERT INTO Patients
            (UHID, Name, PhoneNumber, Age, Gender, Disease, DoctorName)
            VALUES
            (@uhid, @name, @phone, @age, @gender, @disease, @docname)";

                        SqlCommand command = new SqlCommand(query, connection);

                        command.Parameters.AddWithValue("@uhid", uhid);
                        command.Parameters.AddWithValue("@name", txtName.Text);
                        command.Parameters.AddWithValue("@phone", txtphoneno.Text);
                        command.Parameters.AddWithValue("@age", Convert.ToInt32(txtAge.Value));
                        command.Parameters.AddWithValue("@gender", GetGenderValue());
                        command.Parameters.AddWithValue("@disease", txtDisease.Text);
                        command.Parameters.AddWithValue("@docname", txtDoctorName.Text);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Patient Added Successfully!\n\nUHID: " + uhid);
                        }
                        else
                        {
                            MessageBox.Show("Patient was not added.");
                        }
                    }
                }
            );
        }

        private void txtDisease_TextChanged(object sender, EventArgs e) { }

        private void button2_Click(object sender, EventArgs e)
        {
            OperationExecutor.Run(
                "Update patient",
                delegate
                {
                    string connectionString =
                        "Server=localhost;Database=HospitalDB;Trusted_Connection=True;TrustServerCertificate=True";

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        string query =
                            @"UPDATE Patients
                  SET Age = @age,
                      Gender = @gender,
                      Disease = @disease
                  WHERE Name = @name
                  AND PhoneNumber = @phone";

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@name", txtName.Text);
                            command.Parameters.AddWithValue("@phone", txtphoneno.Text);
                            command.Parameters.AddWithValue("@age", Convert.ToInt32(txtAge.Value));
                            command.Parameters.AddWithValue("@gender", GetGenderValue());
                            command.Parameters.AddWithValue("@disease", txtDisease.Text);

                            int rowsAffected = command.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Patient updated successfully.");
                            }
                            else
                            {
                                MessageBox.Show("Patient not found.");
                            }
                        }
                    }
                }
            );
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            OperationExecutor.Run(
                "Search for patient",
                delegate
                {
                    string connectionString =
                        "Server=localhost;Database=HospitalDB;Trusted_Connection=True;TrustServerCertificate=True";

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        string patientQuery =
                            @"SELECT *
          FROM Patients
          WHERE Name = @name
          AND PhoneNumber = @phone";

                        SqlCommand patientCmd = new SqlCommand(patientQuery, connection);

                        patientCmd.Parameters.AddWithValue("@name", txtName.Text);

                        patientCmd.Parameters.AddWithValue("@phone", txtphoneno.Text);

                        using (SqlDataReader reader = patientCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtName.Text = reader["Name"].ToString();
                                txtphoneno.Text = reader["PhoneNumber"].ToString();
                                int parsedAge;
                                if (int.TryParse(reader["Age"].ToString(), out parsedAge))
                                    txtAge.Value = parsedAge;
                                else
                                    txtAge.Value = 0;
                                SetGenderValue(reader["Gender"].ToString());
                                txtDisease.Text = reader["Disease"].ToString();
                                txtUHID.Text = reader["UHID"].ToString();
                            }
                            else
                            {
                                MessageBox.Show("Patient not found.");
                                return;
                            }
                        }

                        string visitQuery =
                            @"SELECT *
FROM dbo.PatientVisits";

                        SqlDataAdapter adapter = new SqlDataAdapter(visitQuery, connection);

                        adapter.SelectCommand.Parameters.AddWithValue("@uhid", txtSearchUHID.Text);

                        DataTable table = new DataTable();

                        adapter.Fill(table);
                        dataGridView1.DataSource = table;
                        // Autosize rows and wrap long cells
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

                        // Prefer small numeric/date columns to autosize to content and let Tests fill remaining space
                        dataGridView1.AutoSizeColumnsMode = System
                            .Windows
                            .Forms
                            .DataGridViewAutoSizeColumnsMode
                            .Fill;
                        if (dataGridView1.Columns["VisitID"] != null)
                        {
                            var c = dataGridView1.Columns["VisitID"];
                            c.AutoSizeMode = System
                                .Windows
                                .Forms
                                .DataGridViewAutoSizeColumnMode
                                .AllCells;
                            c.MinimumWidth = 40;
                        }
                        if (dataGridView1.Columns["VisitDate"] != null)
                        {
                            var c = dataGridView1.Columns["VisitDate"];
                            c.AutoSizeMode = System
                                .Windows
                                .Forms
                                .DataGridViewAutoSizeColumnMode
                                .AllCells;
                            c.MinimumWidth = 80;
                        }
                        if (dataGridView1.Columns["PatientName"] != null)
                        {
                            var c = dataGridView1.Columns["PatientName"];
                            c.AutoSizeMode = System
                                .Windows
                                .Forms
                                .DataGridViewAutoSizeColumnMode
                                .DisplayedCells;
                        }
                        if (dataGridView1.Columns["Name"] != null)
                        {
                            var c = dataGridView1.Columns["Name"];
                            c.AutoSizeMode = System
                                .Windows
                                .Forms
                                .DataGridViewAutoSizeColumnMode
                                .DisplayedCells;
                        }
                        if (dataGridView1.Columns["Age"] != null)
                        {
                            var c = dataGridView1.Columns["Age"];
                            c.AutoSizeMode = System
                                .Windows
                                .Forms
                                .DataGridViewAutoSizeColumnMode
                                .AllCells;
                            c.MinimumWidth = 40;
                        }
                        if (dataGridView1.Columns["Gender"] != null)
                        {
                            var c = dataGridView1.Columns["Gender"];
                            c.AutoSizeMode = System
                                .Windows
                                .Forms
                                .DataGridViewAutoSizeColumnMode
                                .AllCells;
                            c.MinimumWidth = 60;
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
                        // Autosize rows and wrap long cells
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

                        // Prefer small numeric/date columns to autosize to content and let Tests fill remaining space
                        dataGridView1.AutoSizeColumnsMode = System
                            .Windows
                            .Forms
                            .DataGridViewAutoSizeColumnsMode
                            .Fill;
                        if (dataGridView1.Columns["VisitID"] != null)
                        {
                            var c = dataGridView1.Columns["VisitID"];
                            c.AutoSizeMode = System
                                .Windows
                                .Forms
                                .DataGridViewAutoSizeColumnMode
                                .AllCells;
                            c.MinimumWidth = 40;
                        }
                        if (dataGridView1.Columns["VisitDate"] != null)
                        {
                            var c = dataGridView1.Columns["VisitDate"];
                            c.AutoSizeMode = System
                                .Windows
                                .Forms
                                .DataGridViewAutoSizeColumnMode
                                .AllCells;
                            c.MinimumWidth = 80;
                        }
                        if (dataGridView1.Columns["PatientName"] != null)
                        {
                            var c = dataGridView1.Columns["PatientName"];
                            c.AutoSizeMode = System
                                .Windows
                                .Forms
                                .DataGridViewAutoSizeColumnMode
                                .DisplayedCells;
                        }
                        if (dataGridView1.Columns["Name"] != null)
                        {
                            var c = dataGridView1.Columns["Name"];
                            c.AutoSizeMode = System
                                .Windows
                                .Forms
                                .DataGridViewAutoSizeColumnMode
                                .DisplayedCells;
                        }
                        if (dataGridView1.Columns["Age"] != null)
                        {
                            var c = dataGridView1.Columns["Age"];
                            c.AutoSizeMode = System
                                .Windows
                                .Forms
                                .DataGridViewAutoSizeColumnMode
                                .AllCells;
                            c.MinimumWidth = 40;
                        }
                        if (dataGridView1.Columns["Gender"] != null)
                        {
                            var c = dataGridView1.Columns["Gender"];
                            c.AutoSizeMode = System
                                .Windows
                                .Forms
                                .DataGridViewAutoSizeColumnMode
                                .AllCells;
                            c.MinimumWidth = 60;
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

        private void btnDel_Click(object sender, EventArgs e)
        {
            OperationExecutor.Run(
                "Delete patient",
                delegate
                {
                    {
                        string connectionString =
                            "Server=localhost;Database=HospitalDB;Trusted_Connection=True;TrustServerCertificate=True";

                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {
                            connection.Open();

                            string query =
                                "DELETE FROM Patients WHERE Name=@name AND PhoneNumber=@phone";

                            using (SqlCommand command = new SqlCommand(query, connection))
                            {
                                command.Parameters.AddWithValue("@name", txtName.Text);
                                command.Parameters.AddWithValue("@phone", txtphoneno.Text);

                                int rowsAffected = command.ExecuteNonQuery();

                                if (rowsAffected > 0)
                                {
                                    MessageBox.Show("Patient deleted successfully.");

                                    // Clear fields after deletion
                                    txtName.Clear();
                                    txtphoneno.Text = string.Empty;
                                    txtAge.Value = 0;
                                    txtGender.SelectedIndex = -1;
                                    txtGender.Text = string.Empty;
                                    txtDisease.Clear();
                                }
                                else
                                {
                                    MessageBox.Show("Patient not found.");
                                }
                            }
                        }
                    }
                }
            );
        }

        private void btmLi_Click(object sender, EventArgs e)
        {
            OperationExecutor.Run(
                "List patients",
                delegate
                {
                    dataGridView1.Visible = true;

                    string connectionString =
                        "Server=localhost;Database=HospitalDB;Trusted_Connection=True;TrustServerCertificate=True";

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        string query = "SELECT * FROM Patients";

                        SqlDataAdapter adapter = new SqlDataAdapter(query, connection);

                        DataTable table = new DataTable();

                        adapter.Fill(table);

                        dataGridView1.DataSource = table;
                    }
                }
            );
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void HMS_Load(object sender, EventArgs e) { }

        private void btnlabbooking_Click(object sender, EventArgs e)
        {
            // Open LabBookingForm and automatically add visit for current UHID
            LabBookingForm form = new LabBookingForm(txtUHID.Text, txtName.Text, true);

            // Keep HMS visible while opening LabBookingForm
            form.Owner = this;
            form.Show();
        }

        private void btnAddVisit_Click(object sender, EventArgs e)
        {
            OperationExecutor.Run(
                "Add visit",
                delegate
                {
                    string connectionString =
                        "Server=localhost;Database=HospitalDB;Trusted_Connection=True;TrustServerCertificate=True";

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        // Get UHID from Name + Phone

                        string getUhidQuery =
                            @"SELECT UHID
  FROM Patients
  WHERE Name = @name
  AND PhoneNumber = @phone";

                        SqlCommand getUhidCmd = new SqlCommand(getUhidQuery, connection);

                        getUhidCmd.Parameters.AddWithValue("@name", txtName.Text);

                        getUhidCmd.Parameters.AddWithValue("@phone", txtphoneno.Text);
                        object result = getUhidCmd.ExecuteScalar();

                        if (result == null)
                        {
                            MessageBox.Show("Patient not found.");
                            return;
                        }

                        string uhid = result.ToString();

                        // Get Age and Gender from Patients table

                        string patientQuery =
                            @"SELECT Age, Gender, DoctorName
FROM Patients
WHERE UHID = @uhid";

                        SqlCommand patientCmd = new SqlCommand(patientQuery, connection);

                        patientCmd.Parameters.AddWithValue("@uhid", uhid);

                        int age = 0;
                        string gender = "";

                        string doctorName = "";

                        using (SqlDataReader reader = patientCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                age = Convert.ToInt32(reader["Age"]);
                                gender = reader["Gender"].ToString();
                                doctorName = reader["DoctorName"].ToString();
                            }
                        }

                        string tests = "";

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

                        if (testResult != null && testResult != DBNull.Value)
                        {
                            tests = testResult.ToString();
                        }

                        // Insert Visit

                        string query =
                            @"INSERT INTO PatientVisits
                    (
                        UHID,
                        PatientName,
                        Age,
                        Gender,
                        VisitDate,
                        PhoneNumber
                    )
                    VALUES
                    (
                        @uhid,
                        @name,
                        @age,
                        @gender,
                        GETDATE(),
                        @phone
                    )";

                        SqlCommand cmd = new SqlCommand(query, connection);

                        cmd.Parameters.AddWithValue("@uhid", uhid);
                        cmd.Parameters.AddWithValue("@name", txtName.Text);
                        cmd.Parameters.AddWithValue("@age", age);
                        cmd.Parameters.AddWithValue("@gender", gender);
                        cmd.Parameters.AddWithValue("@phone", txtphoneno.Text);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Visit Added Successfully!");
                        }
                        else
                        {
                            MessageBox.Show("Visit was not added.");
                        }
                    }
                }
            );
        }

        private void btnViewVisits_Click(object sender, EventArgs e)
        {
            OperationExecutor.Run(
                "View patient visits",
                delegate
                {
                    string connectionString =
                        "Server=localhost;Database=HospitalDB;Trusted_Connection=True;TrustServerCertificate=True";

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        string query =
                            @"SELECT
                    v.VisitID,
                    v.VisitDate,
                    v.PatientName,
                    v.Age,
                    v.Gender,
                    STRING_AGG(t.TestName, ', ') AS Tests
                FROM PatientVisits v
                LEFT JOIN LabBooking b
                    ON v.VisitID = b.VisitID
                LEFT JOIN LabBookingTests t
                    ON b.BookingID = t.BookingID
                WHERE v.PhoneNumber = @phone
                GROUP BY
                    v.VisitID,
                    v.VisitDate,
                    v.PatientName,
                    v.Age,
                    v.Gender
                ORDER BY v.VisitDate DESC";

                        SqlDataAdapter adapter = new SqlDataAdapter(query, connection);

                        adapter.SelectCommand.Parameters.AddWithValue("@phone", txtphoneno.Text);

                        DataTable table = new DataTable();

                        adapter.Fill(table);

                        dataGridView1.DataSource = table;
                        // Ensure Tests column wraps and rows auto-size to show full content
                        dataGridView1.AutoSizeColumnsMode = System
                            .Windows
                            .Forms
                            .DataGridViewAutoSizeColumnsMode
                            .Fill;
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
                        dataGridView1.RowsDefaultCellStyle.WrapMode = System
                            .Windows
                            .Forms
                            .DataGridViewTriState
                            .True;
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

                        dataGridView1.Visible = true;
                    }
                }
            );
        }

        private void lbluhid_Click(object sender, EventArgs e)
        {
            Visible = false;
        }

        private void txtSearchUHID_TextChanged(object sender, EventArgs e)
        {
            Visible = false;
        }

        private void txtSearchUHID_VisibleChanged(object sender, EventArgs e) { }
    }
}
