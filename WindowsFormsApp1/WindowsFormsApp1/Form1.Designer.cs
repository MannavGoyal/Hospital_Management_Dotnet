namespace WindowsFormsApp1
{
    partial class HMS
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
            this.lblname = new System.Windows.Forms.Label();
            this.lblAge = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtAge = new System.Windows.Forms.NumericUpDown();
            this.txtGender = new System.Windows.Forms.ComboBox();
            this.txtDisease = new System.Windows.Forms.TextBox();
            this.sbmt = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.btnsearch = new System.Windows.Forms.Button();
            this.btnUpd = new System.Windows.Forms.Button();
            this.lblphoneno = new System.Windows.Forms.Label();
            this.txtphoneno = new System.Windows.Forms.MaskedTextBox();
            this.btnDel = new System.Windows.Forms.Button();
            this.btmLi = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnlabbooking = new System.Windows.Forms.Button();
            this.txtUHID = new System.Windows.Forms.TextBox();
            this.btnAddVisit = new System.Windows.Forms.Button();
            this.btnViewVisits = new System.Windows.Forms.Button();
            this.txtSearchUHID = new System.Windows.Forms.TextBox();
            this.lbluhid = new System.Windows.Forms.Label();
            this.lblDocName = new System.Windows.Forms.Label();
            this.txtDoctorName = new System.Windows.Forms.ComboBox();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.groupBoxPatient = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanelFields = new System.Windows.Forms.TableLayoutPanel();
            this.flowLayoutPanelButtons = new System.Windows.Forms.FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            // 
            // lblname
            // 
            this.lblname.AutoSize = true;
            this.lblname.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.lblname.Location = new System.Drawing.Point(12, 46);
            this.lblname.Name = "lblname";
            this.lblname.Size = new System.Drawing.Size(81, 29);
            this.lblname.TabIndex = 0;
            this.lblname.Text = "Name";
            this.lblname.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblAge
            // 
            this.lblAge.AutoSize = true;
            this.lblAge.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.lblAge.Location = new System.Drawing.Point(12, 141);
            this.lblAge.Name = "lblAge";
            this.lblAge.Size = new System.Drawing.Size(58, 29);
            this.lblAge.TabIndex = 2;
            this.lblAge.Text = "Age";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label1.Location = new System.Drawing.Point(12, 189);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 29);
            this.label1.TabIndex = 3;
            this.label1.Text = "Gender";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label2.Location = new System.Drawing.Point(12, 237);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(105, 29);
            this.label2.TabIndex = 4;
            this.label2.Text = "Disease";
            // 
            // txtName
            // 
            this.txtName.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtName.Location = new System.Drawing.Point(250, 54);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(100, 22);
            this.txtName.TabIndex = 5;
            // 
            // txtAge
            // 
            this.txtAge.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtAge.Location = new System.Drawing.Point(250, 149);
            this.txtAge.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            this.txtAge.Name = "txtAge";
            this.txtAge.Size = new System.Drawing.Size(100, 22);
            this.txtAge.TabIndex = 6;
            // 
            // txtGender
            // 
            this.txtGender.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.txtGender.FormattingEnabled = true;
            this.txtGender.Items.AddRange(new object[] {
            "Male",
            "Female",
            "Others"});
            this.txtGender.Location = new System.Drawing.Point(250, 197);
            this.txtGender.Name = "txtGender";
            this.txtGender.Size = new System.Drawing.Size(100, 24);
            this.txtGender.TabIndex = 7;
            // 
            // txtDisease
            // 
            this.txtDisease.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtDisease.Location = new System.Drawing.Point(250, 245);
            this.txtDisease.Name = "txtDisease";
            this.txtDisease.Size = new System.Drawing.Size(100, 22);
            this.txtDisease.TabIndex = 8;
            this.txtDisease.TextChanged += new System.EventHandler(this.txtDisease_TextChanged);
            // 
            // sbmt
            // 
            this.sbmt.BackColor = System.Drawing.SystemColors.Highlight;
            this.sbmt.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.sbmt.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.sbmt.Location = new System.Drawing.Point(5, 343);
            this.sbmt.Name = "sbmt";
            this.sbmt.Size = new System.Drawing.Size(134, 44);
            this.sbmt.TabIndex = 9;
            this.sbmt.Text = "SUBMIT";
            this.sbmt.UseVisualStyleBackColor = false;
            this.sbmt.Click += new System.EventHandler(this.sbmt_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.ControlLight;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F);
            this.label3.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.label3.Location = new System.Drawing.Point(11, 1);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(449, 31);
            this.label3.TabIndex = 10;
            this.label3.Text = "HOSPITAL REGISTRATION FORM";
            // 
            // btnsearch
            // 
            this.btnsearch.BackColor = System.Drawing.SystemColors.Highlight;
            this.btnsearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btnsearch.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnsearch.Location = new System.Drawing.Point(17, 551);
            this.btnsearch.Name = "btnsearch";
            this.btnsearch.Size = new System.Drawing.Size(119, 42);
            this.btnsearch.TabIndex = 11;
            this.btnsearch.Text = "Search";
            this.btnsearch.UseVisualStyleBackColor = false;
            this.btnsearch.Click += new System.EventHandler(this.btnsearch_Click);
            // 
            // btnUpd
            // 
            this.btnUpd.BackColor = System.Drawing.SystemColors.Highlight;
            this.btnUpd.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btnUpd.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnUpd.Location = new System.Drawing.Point(5, 393);
            this.btnUpd.Name = "btnUpd";
            this.btnUpd.Size = new System.Drawing.Size(119, 42);
            this.btnUpd.TabIndex = 12;
            this.btnUpd.Text = "Update";
            this.btnUpd.UseVisualStyleBackColor = false;
            this.btnUpd.Click += new System.EventHandler(this.button2_Click);
            // 
            // lblphoneno
            // 
            this.lblphoneno.AutoSize = true;
            this.lblphoneno.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.lblphoneno.Location = new System.Drawing.Point(12, 96);
            this.lblphoneno.Name = "lblphoneno";
            this.lblphoneno.Size = new System.Drawing.Size(183, 29);
            this.lblphoneno.TabIndex = 13;
            this.lblphoneno.Text = "Phone Number";
            // 
            // txtphoneno
            // 
            this.txtphoneno.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtphoneno.Location = new System.Drawing.Point(250, 104);
            this.txtphoneno.Mask = "(999) 000-0000";
            this.txtphoneno.Name = "txtphoneno";
            this.txtphoneno.Size = new System.Drawing.Size(100, 22);
            this.txtphoneno.TabIndex = 14;
            // 
            // btnDel
            // 
            this.btnDel.BackColor = System.Drawing.SystemColors.Highlight;
            this.btnDel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btnDel.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnDel.Location = new System.Drawing.Point(156, 393);
            this.btnDel.Name = "btnDel";
            this.btnDel.Size = new System.Drawing.Size(119, 42);
            this.btnDel.TabIndex = 15;
            this.btnDel.Text = "Delete";
            this.btnDel.UseVisualStyleBackColor = false;
            this.btnDel.Click += new System.EventHandler(this.btnDel_Click);
            // 
            // btmLi
            // 
            this.btmLi.BackColor = System.Drawing.SystemColors.Highlight;
            this.btmLi.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btmLi.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btmLi.Location = new System.Drawing.Point(156, 343);
            this.btmLi.Name = "btmLi";
            this.btmLi.Size = new System.Drawing.Size(134, 44);
            this.btmLi.TabIndex = 16;
            this.btmLi.Text = "LIST";
            this.btmLi.UseVisualStyleBackColor = false;
            this.btmLi.Click += new System.EventHandler(this.btmLi_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(445, 46);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1031, 372);
            this.dataGridView1.TabIndex = 17;
            this.dataGridView1.Visible = false;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // btnlabbooking
            // 
            this.btnlabbooking.BackColor = System.Drawing.SystemColors.Highlight;
            this.btnlabbooking.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btnlabbooking.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnlabbooking.Location = new System.Drawing.Point(5, 451);
            this.btnlabbooking.Name = "btnlabbooking";
            this.btnlabbooking.Size = new System.Drawing.Size(222, 42);
            this.btnlabbooking.TabIndex = 19;
            this.btnlabbooking.Text = "Lab Booking";
            this.btnlabbooking.UseVisualStyleBackColor = false;
            this.btnlabbooking.Click += new System.EventHandler(this.btnlabbooking_Click);
            // 
            // txtUHID
            // 
            this.txtUHID.Location = new System.Drawing.Point(1314, 500);
            this.txtUHID.Name = "txtUHID";
            this.txtUHID.Size = new System.Drawing.Size(10, 22);
            this.txtUHID.TabIndex = 20;
            // 
            // btnAddVisit
            // 
            this.btnAddVisit.BackColor = System.Drawing.SystemColors.Highlight;
            this.btnAddVisit.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btnAddVisit.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnAddVisit.Location = new System.Drawing.Point(250, 453);
            this.btnAddVisit.Name = "btnAddVisit";
            this.btnAddVisit.Size = new System.Drawing.Size(145, 38);
            this.btnAddVisit.TabIndex = 21;
            this.btnAddVisit.Text = "Add Visit";
            this.btnAddVisit.UseVisualStyleBackColor = false;
            this.btnAddVisit.Click += new System.EventHandler(this.btnAddVisit_Click);
            // 
            // btnViewVisits
            // 
            this.btnViewVisits.BackColor = System.Drawing.SystemColors.Highlight;
            this.btnViewVisits.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btnViewVisits.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnViewVisits.Location = new System.Drawing.Point(178, 551);
            this.btnViewVisits.Name = "btnViewVisits";
            this.btnViewVisits.Size = new System.Drawing.Size(172, 37);
            this.btnViewVisits.TabIndex = 24;
            this.btnViewVisits.Text = "View Visits";
            this.btnViewVisits.UseVisualStyleBackColor = false;
            this.btnViewVisits.Click += new System.EventHandler(this.btnViewVisits_Click);
            // 
            // txtSearchUHID
            // 
            this.txtSearchUHID.Location = new System.Drawing.Point(156, 523);
            this.txtSearchUHID.Name = "txtSearchUHID";
            this.txtSearchUHID.Size = new System.Drawing.Size(100, 22);
            this.txtSearchUHID.TabIndex = 23;
            this.txtSearchUHID.Visible = false;
            this.txtSearchUHID.TextChanged += new System.EventHandler(this.txtSearchUHID_TextChanged);
            this.txtSearchUHID.VisibleChanged += new System.EventHandler(this.txtSearchUHID_VisibleChanged);
            // 
            // lbluhid
            // 
            this.lbluhid.AutoSize = true;
            this.lbluhid.Location = new System.Drawing.Point(187, 496);
            this.lbluhid.Name = "lbluhid";
            this.lbluhid.Size = new System.Drawing.Size(40, 16);
            this.lbluhid.TabIndex = 22;
            this.lbluhid.Text = "UHID";
            this.lbluhid.Visible = false;
            this.lbluhid.VisibleChanged += new System.EventHandler(this.txtSearchUHID_VisibleChanged);
            this.lbluhid.Click += new System.EventHandler(this.lbluhid_Click);
            // 
            // lblDocName
            // 
            this.lblDocName.AutoSize = true;
            this.lblDocName.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.lblDocName.Location = new System.Drawing.Point(12, 281);
            this.lblDocName.Name = "lblDocName";
            this.lblDocName.Size = new System.Drawing.Size(162, 29);
            this.lblDocName.TabIndex = 25;
            this.lblDocName.Text = "Doctor Name";
            // 
            // txtDoctorName
            // 
            this.txtDoctorName.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtDoctorName.FormattingEnabled = true;
            this.txtDoctorName.Location = new System.Drawing.Point(250, 288);
            this.txtDoctorName.Name = "txtDoctorName";
            this.txtDoctorName.Size = new System.Drawing.Size(100, 24);
            this.txtDoctorName.TabIndex = 26;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Size = new System.Drawing.Size(1488, 864);
            this.splitContainer1.SplitterDistance = 420;
            this.splitContainer1.TabIndex = 0;
            // 
            // HMS
            // 
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1488, 864);
            // Add controls to split container panels
            // Panel1: form inputs and buttons
            this.splitContainer1.Panel1.Controls.Add(this.label3);
            this.splitContainer1.Panel1.Controls.Add(this.lblname);
            this.splitContainer1.Panel1.Controls.Add(this.txtName);
            this.splitContainer1.Panel1.Controls.Add(this.lblphoneno);
            this.splitContainer1.Panel1.Controls.Add(this.txtphoneno);
            this.splitContainer1.Panel1.Controls.Add(this.lblAge);
            this.splitContainer1.Panel1.Controls.Add(this.txtAge);
            this.splitContainer1.Panel1.Controls.Add(this.label1);
            this.splitContainer1.Panel1.Controls.Add(this.txtGender);
            this.splitContainer1.Panel1.Controls.Add(this.label2);
            this.splitContainer1.Panel1.Controls.Add(this.txtDisease);
            this.splitContainer1.Panel1.Controls.Add(this.lblDocName);
            this.splitContainer1.Panel1.Controls.Add(this.txtDoctorName);
            this.splitContainer1.Panel1.Controls.Add(this.sbmt);
            this.splitContainer1.Panel1.Controls.Add(this.btmLi);
            this.splitContainer1.Panel1.Controls.Add(this.btnUpd);
            this.splitContainer1.Panel1.Controls.Add(this.btnDel);
            this.splitContainer1.Panel1.Controls.Add(this.btnlabbooking);
            this.splitContainer1.Panel1.Controls.Add(this.btnAddVisit);
            this.splitContainer1.Panel1.Controls.Add(this.btnsearch);
            this.splitContainer1.Panel1.Controls.Add(this.btnViewVisits);
            this.splitContainer1.Panel1.Controls.Add(this.txtSearchUHID);
            this.splitContainer1.Panel1.Controls.Add(this.lbluhid);
            this.splitContainer1.Panel1.Controls.Add(this.txtUHID);

            // Panel2: data grid
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Panel2.Controls.Add(this.dataGridView1);

            this.Controls.Add(this.splitContainer1);
            this.Name = "HMS";
            this.Text = "Hospital Management System - HMS";
            this.Load += new System.EventHandler(this.HMS_Load);
            this.VisibleChanged += new System.EventHandler(this.txtSearchUHID_VisibleChanged);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblname;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.NumericUpDown txtAge;
        private System.Windows.Forms.ComboBox txtGender;
        private System.Windows.Forms.TextBox txtDisease;
        private System.Windows.Forms.Button sbmt;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnsearch;
        private System.Windows.Forms.Button btnUpd;
        private System.Windows.Forms.Label lblphoneno;
        private System.Windows.Forms.MaskedTextBox txtphoneno;
        private System.Windows.Forms.Button btnDel;
        private System.Windows.Forms.Button btmLi;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnlabbooking;
        private System.Windows.Forms.TextBox txtUHID;
        private System.Windows.Forms.Button btnAddVisit;
        private System.Windows.Forms.Button btnViewVisits;
        private System.Windows.Forms.TextBox txtSearchUHID;
        private System.Windows.Forms.Label lbluhid;
        private System.Windows.Forms.Label lblDocName;
        private System.Windows.Forms.ComboBox txtDoctorName;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox groupBoxPatient;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelFields;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelButtons;
    }
}

