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
    public partial class HMS : Form
    {
        public HMS()
        {
            InitializeComponent();
        // Ensure DataGridView column sizing logic runs after any binding
        this.dataGridView1.DataBindingComplete += DataGridView1_DataBindingComplete;
        }

    private void DataGridView1_DataBindingComplete(object sender, System.Windows.Forms.DataGridViewBindingCompleteEventArgs e)
    {
        if (this.dataGridView1.DataSource == null) return;

        GridFormatting.ApplyVisitLayout(this.dataGridView1);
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

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void sbmt_Click(object sender, EventArgs e)
        {
            // Check if patient already exists
            int count = Convert.ToInt32(
                HospitalDatabase.ExecuteScalar(
                    "SELECT COUNT(*) FROM Patients WHERE PhoneNumber = @phone",
                    HospitalDatabase.Parameters("@phone", txtphoneno.Text)));

            if (count > 0)
            {
                MessageBox.Show(
                    "Patient already exists. Please use Search.");

                return;
            }

            // Generate UHID
            string uhid =
                "UH" + DateTime.Now.ToString("yyyyMMddHHmmssfff");

            HospitalDatabase.ExecuteNonQuery(
                @"INSERT INTO Patients
            (UHID, Name, PhoneNumber, Age, Gender, Disease, DoctorName)
            VALUES
            (@uhid, @name, @phone, @age, @gender, @disease, @docname)",
                new Dictionary<string, object>
                {
                    { "@uhid", uhid },
                    { "@name", txtName.Text },
                    { "@phone", txtphoneno.Text },
                    { "@age", Convert.ToInt32(txtAge.Value) },
                    { "@gender", GetGenderValue() },
                    { "@disease", txtDisease.Text },
                    { "@docname", txtDoctorName.Text }
                });

            MessageBox.Show(
                "Patient Added Successfully!\n\nUHID: " + uhid);
        }

        private void txtDisease_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            int rowsAffected = HospitalDatabase.ExecuteNonQuery(
                @"UPDATE Patients
                  SET Age = @age,
                      Gender = @gender,
                      Disease = @disease
                  WHERE Name = @name
                  AND PhoneNumber = @phone",
                new Dictionary<string, object>
                {
                    { "@name", txtName.Text },
                    { "@phone", txtphoneno.Text },
                    { "@age", Convert.ToInt32(txtAge.Value) },
                    { "@gender", GetGenderValue() },
                    { "@disease", txtDisease.Text }
                });

            if (rowsAffected > 0)
            {
                MessageBox.Show("Patient updated successfully.");
            }
            else
            {
                MessageBox.Show("Patient not found.");
            }
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            bool found = HospitalDatabase.ReadFirstRow(
                @"SELECT *
          FROM Patients
          WHERE Name = @name
          AND PhoneNumber = @phone",
                new Dictionary<string, object>
                {
                    { "@name", txtName.Text },
                    { "@phone", txtphoneno.Text }
                },
                row =>
                {
                    txtName.Text = row["Name"].ToString();
                    txtphoneno.Text = row["PhoneNumber"].ToString();
                    int parsedAge;
                    if (int.TryParse(row["Age"].ToString(), out parsedAge))
                        txtAge.Value = parsedAge;
                    else
                        txtAge.Value = 0;
                    SetGenderValue(row["Gender"].ToString());
                    txtDisease.Text = row["Disease"].ToString();
                    txtUHID.Text = row["UHID"].ToString();
                });

            if (!found)
            {
                MessageBox.Show("Patient not found.");
                return;
            }

            dataGridView1.DataSource = HospitalDatabase.ExecuteQuery(
                @"SELECT *
FROM dbo.PatientVisits");

            GridFormatting.ApplyVisitLayout(dataGridView1);
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            int rowsAffected = HospitalDatabase.ExecuteNonQuery(
                "DELETE FROM Patients WHERE Name=@name AND PhoneNumber=@phone",
                new Dictionary<string, object>
                {
                    { "@name", txtName.Text },
                    { "@phone", txtphoneno.Text }
                });

            if (rowsAffected > 0)
            {
                MessageBox.Show("Patient deleted successfully.");

                // Clear fields after deletion
                txtName.Clear();
                txtphoneno.Text = string.Empty;
                txtAge.Value = 0;
                SetGenderValue(string.Empty);
                txtDisease.Clear();
            }
            else
            {
                MessageBox.Show("Patient not found.");
            }
        }

        private void btmLi_Click(object sender, EventArgs e)
        {

            dataGridView1.Visible = true;

            dataGridView1.DataSource =
                HospitalDatabase.ExecuteQuery("SELECT * FROM Patients");
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void HMS_Load(object sender, EventArgs e)
        {

        }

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
            string uhid = PatientVisitRepository.FindUhid(
                txtName.Text,
                txtphoneno.Text);

            if (string.IsNullOrEmpty(uhid))
            {
                MessageBox.Show("Patient not found.");
                return;
            }

            PatientVisitRepository.AddVisit(uhid, txtName.Text);

            MessageBox.Show("Visit Added Successfully!");
        }

        private void btnViewVisits_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = HospitalDatabase.ExecuteQuery(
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
                ORDER BY v.VisitDate DESC",
                HospitalDatabase.Parameters("@phone", txtphoneno.Text));

            GridFormatting.ApplyVisitLayout(dataGridView1);

            dataGridView1.Visible = true;
        }

        private void lbluhid_Click(object sender, EventArgs e)
        {
            Visible = false;
        }

        private void txtSearchUHID_TextChanged(object sender, EventArgs e)
        {
            Visible = false;
        }

        private void txtSearchUHID_VisibleChanged(object sender, EventArgs e)
        {

        }
    }
    }
    

