namespace WindowsFormsApp1
{
    partial class LabBookingForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbluhid = new System.Windows.Forms.Label();
            this.txtUHID = new System.Windows.Forms.TextBox();
            this.lblname = new System.Windows.Forms.Label();
            this.txtPatientName = new System.Windows.Forms.TextBox();
            this.checkedListBoxTests = new System.Windows.Forms.CheckedListBox();
            this.btnBookTests = new System.Windows.Forms.Button();
            this.btnViewBooking = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblLabBooking = new System.Windows.Forms.Label();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.printDialog1 = new System.Windows.Forms.PrintDialog();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // lbluhid
            // 
            this.lbluhid.AutoSize = true;
            this.lbluhid.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.lbluhid.Location = new System.Drawing.Point(64, 94);
            this.lbluhid.Name = "lbluhid";
            this.lbluhid.Size = new System.Drawing.Size(73, 29);
            this.lbluhid.TabIndex = 0;
            this.lbluhid.Text = "UHID";
            // 
            // txtUHID
            // 
            this.txtUHID.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtUHID.Location = new System.Drawing.Point(156, 102);
            this.txtUHID.Name = "txtUHID";
            this.txtUHID.Size = new System.Drawing.Size(178, 22);
            this.txtUHID.TabIndex = 1;
            // 
            // lblname
            // 
            this.lblname.AutoSize = true;
            this.lblname.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.lblname.Location = new System.Drawing.Point(64, 56);
            this.lblname.Name = "lblname";
            this.lblname.Size = new System.Drawing.Size(81, 29);
            this.lblname.TabIndex = 2;
            this.lblname.Text = "Name";
            // 
            // txtPatientName
            // 
            this.txtPatientName.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtPatientName.Location = new System.Drawing.Point(156, 64);
            this.txtPatientName.Name = "txtPatientName";
            this.txtPatientName.Size = new System.Drawing.Size(100, 22);
            this.txtPatientName.TabIndex = 3;
            // 
            // checkedListBoxTests
            // 
            this.checkedListBoxTests.BackColor = System.Drawing.SystemColors.Info;
            this.checkedListBoxTests.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.checkedListBoxTests.FormattingEnabled = true;
            this.checkedListBoxTests.Items.AddRange(new object[] {
            "CBC",
            "Blood Sugar",
            "Thyroid Profile",
            "Lipid Profile",
            "Urine Test",
            "Liver Function Test",
            "Kidney Function Test"});
            this.checkedListBoxTests.Location = new System.Drawing.Point(71, 144);
            this.checkedListBoxTests.Name = "checkedListBoxTests";
            this.checkedListBoxTests.Size = new System.Drawing.Size(189, 137);
            this.checkedListBoxTests.TabIndex = 4;
            // 
            // btnBookTests
            // 
            this.btnBookTests.BackColor = System.Drawing.SystemColors.Highlight;
            this.btnBookTests.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btnBookTests.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnBookTests.Location = new System.Drawing.Point(69, 327);
            this.btnBookTests.Name = "btnBookTests";
            this.btnBookTests.Size = new System.Drawing.Size(96, 37);
            this.btnBookTests.TabIndex = 5;
            this.btnBookTests.Text = "Book Tests";
            this.btnBookTests.UseVisualStyleBackColor = false;
            this.btnBookTests.Click += new System.EventHandler(this.btnBookTests_Click);
            // 
            // btnViewBooking
            // 
            this.btnViewBooking.BackColor = System.Drawing.SystemColors.Highlight;
            this.btnViewBooking.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btnViewBooking.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnViewBooking.Location = new System.Drawing.Point(192, 327);
            this.btnViewBooking.Name = "btnViewBooking";
            this.btnViewBooking.Size = new System.Drawing.Size(91, 37);
            this.btnViewBooking.TabIndex = 6;
            this.btnViewBooking.Text = "View Booking";
            this.btnViewBooking.UseVisualStyleBackColor = false;
            this.btnViewBooking.Click += new System.EventHandler(this.btnViewBooking_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.GridColor = System.Drawing.SystemColors.ButtonShadow;
            this.dataGridView1.Location = new System.Drawing.Point(382, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(614, 416);
            this.dataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridView1.DefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.TabIndex = 7;
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.SystemColors.Highlight;
            this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btnUpdate.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnUpdate.Location = new System.Drawing.Point(69, 370);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(104, 37);
            this.btnUpdate.TabIndex = 8;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.SystemColors.Highlight;
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btnDelete.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnDelete.Location = new System.Drawing.Point(192, 370);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(107, 37);
            this.btnDelete.TabIndex = 9;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // lblLabBooking
            // 
            this.lblLabBooking.AutoSize = true;
            this.lblLabBooking.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblLabBooking.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.lblLabBooking.Location = new System.Drawing.Point(79, 12);
            this.lblLabBooking.Name = "lblLabBooking";
            this.lblLabBooking.Size = new System.Drawing.Size(220, 29);
            this.lblLabBooking.TabIndex = 10;
            this.lblLabBooking.Text = "Lab Booking Form";
            this.lblLabBooking.Click += new System.EventHandler(this.label1_Click);
            // 
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // printDialog1
            // 
            this.printDialog1.UseEXDialog = true;
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.SystemColors.Highlight;
            this.btnPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btnPrint.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnPrint.Location = new System.Drawing.Point(897, 445);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(99, 36);
            this.btnPrint.TabIndex = 11;
            this.btnPrint.Text = "Print";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(61, 432);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 23);
            this.btnSearch.TabIndex = 12;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // LabBookingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1008, 589);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.lblLabBooking);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnViewBooking);
            this.Controls.Add(this.btnBookTests);
            this.Controls.Add(this.checkedListBoxTests);
            this.Controls.Add(this.txtPatientName);
            this.Controls.Add(this.lblname);
            this.Controls.Add(this.txtUHID);
            this.Controls.Add(this.lbluhid);
            this.Name = "LabBookingForm";
            this.Text = "Lab Test Booking";
            this.Click += new System.EventHandler(this.LabBookingForm_Click);
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbluhid;
        private System.Windows.Forms.TextBox txtUHID;
        private System.Windows.Forms.Label lblname;
        private System.Windows.Forms.TextBox txtPatientName;
        private System.Windows.Forms.CheckedListBox checkedListBoxTests;
        private System.Windows.Forms.Button btnBookTests;
        private System.Windows.Forms.Button btnViewBooking;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblLabBooking;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.PrintDialog printDialog1;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnSearch;
    }
}