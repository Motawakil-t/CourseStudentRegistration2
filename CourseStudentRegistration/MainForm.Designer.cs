namespace CourseStudentRegistration
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelTopNav;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblDbStatus;
        private System.Windows.Forms.Button btnSyncSql;
        private System.Windows.Forms.Panel panelRightForm;
        private System.Windows.Forms.Label lblFormHeader;
        private System.Windows.Forms.Label lblStudentName;
        private System.Windows.Forms.TextBox txtStudentName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblCourse;
        private System.Windows.Forms.ComboBox cmbCourseName;
        private System.Windows.Forms.Label lblShift;
        private System.Windows.Forms.ComboBox cmbScheduleShift;
        private System.Windows.Forms.Label lblInstructor;
        private System.Windows.Forms.TextBox txtInstructor;
        private System.Windows.Forms.Label lblCourseFee;
        private System.Windows.Forms.NumericUpDown numCourseFee;
        private System.Windows.Forms.Label lblPaidAmount;
        private System.Windows.Forms.NumericUpDown numPaidAmount;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnEnrollStudent;
        private System.Windows.Forms.Button btnUpdateStudent;
        private System.Windows.Forms.Button btnRemoveStudent;
        private System.Windows.Forms.Button btnClearFields;
        private System.Windows.Forms.Panel panelWorkspace;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnPrintSlip;
        private System.Windows.Forms.DataGridView dgvEnrollments;
        private System.Windows.Forms.Panel panelStatsStrip;
        private System.Windows.Forms.Label lblStatStudents;
        private System.Windows.Forms.Label lblStatCollected;
        private System.Windows.Forms.Label lblStatRemaining;
        private System.Drawing.Printing.PrintDocument printDocSlip;
        private System.Windows.Forms.PrintPreviewDialog printPreviewSlip;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTopNav = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblDbStatus = new System.Windows.Forms.Label();
            this.btnSyncSql = new System.Windows.Forms.Button();
            this.panelRightForm = new System.Windows.Forms.Panel();
            this.lblFormHeader = new System.Windows.Forms.Label();
            this.lblStudentName = new System.Windows.Forms.Label();
            this.txtStudentName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblCourse = new System.Windows.Forms.Label();
            this.cmbCourseName = new System.Windows.Forms.ComboBox();
            this.lblShift = new System.Windows.Forms.Label();
            this.cmbScheduleShift = new System.Windows.Forms.ComboBox();
            this.lblInstructor = new System.Windows.Forms.Label();
            this.txtInstructor = new System.Windows.Forms.TextBox();
            this.lblCourseFee = new System.Windows.Forms.Label();
            this.numCourseFee = new System.Windows.Forms.NumericUpDown();
            this.lblPaidAmount = new System.Windows.Forms.Label();
            this.numPaidAmount = new System.Windows.Forms.NumericUpDown();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnEnrollStudent = new System.Windows.Forms.Button();
            this.btnUpdateStudent = new System.Windows.Forms.Button();
            this.btnRemoveStudent = new System.Windows.Forms.Button();
            this.btnClearFields = new System.Windows.Forms.Button();
            this.panelWorkspace = new System.Windows.Forms.Panel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnPrintSlip = new System.Windows.Forms.Button();
            this.dgvEnrollments = new System.Windows.Forms.DataGridView();
            this.panelStatsStrip = new System.Windows.Forms.Panel();
            this.lblStatStudents = new System.Windows.Forms.Label();
            this.lblStatCollected = new System.Windows.Forms.Label();
            this.lblStatRemaining = new System.Windows.Forms.Label();
            this.printDocSlip = new System.Drawing.Printing.PrintDocument();
            this.printPreviewSlip = new System.Windows.Forms.PrintPreviewDialog();

            this.panelTopNav.SuspendLayout();
            this.panelRightForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCourseFee)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPaidAmount)).BeginInit();
            this.panelWorkspace.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnrollments)).BeginInit();
            this.panelStatsStrip.SuspendLayout();
            this.SuspendLayout();

            // Top Indigo Bar
            this.panelTopNav.BackColor = System.Drawing.Color.FromArgb(49, 46, 129);
            this.panelTopNav.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTopNav.Location = new System.Drawing.Point(0, 0);
            this.panelTopNav.Size = new System.Drawing.Size(1160, 60);
            this.panelTopNav.Controls.Add(this.lblTitle);
            this.panelTopNav.Controls.Add(this.lblSubtitle);
            this.panelTopNav.Controls.Add(this.lblDbStatus);
            this.panelTopNav.Controls.Add(this.btnSyncSql);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15.5F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Text = "ACADEMY COURSE REGISTRATION";

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(199, 210, 254);
            this.lblSubtitle.Location = new System.Drawing.Point(22, 37);
            this.lblSubtitle.Text = "Student Enrollment, Class Shifts & Tuition Ledger";

            this.lblDbStatus.AutoSize = true;
            this.lblDbStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDbStatus.ForeColor = System.Drawing.Color.FromArgb(165, 243, 252);
            this.lblDbStatus.Location = new System.Drawing.Point(710, 21);
            this.lblDbStatus.Text = "Initializing...";

            this.btnSyncSql.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnSyncSql.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(165, 180, 252);
            this.btnSyncSql.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSyncSql.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSyncSql.ForeColor = System.Drawing.Color.White;
            this.btnSyncSql.Location = new System.Drawing.Point(955, 13);
            this.btnSyncSql.Size = new System.Drawing.Size(182, 34);
            this.btnSyncSql.Text = "Sync SQL (CourseDB)";
            this.btnSyncSql.UseVisualStyleBackColor = false;
            this.btnSyncSql.Click += new System.EventHandler(this.btnSyncSql_Click);

            // Right-Docked Registration Drawer (Distinct Right-Side Layout)
            this.panelRightForm.BackColor = System.Drawing.Color.White;
            this.panelRightForm.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelRightForm.Location = new System.Drawing.Point(785, 60);
            this.panelRightForm.Size = new System.Drawing.Size(375, 620);
            this.panelRightForm.Controls.Add(this.lblFormHeader);
            this.panelRightForm.Controls.Add(this.lblStudentName);
            this.panelRightForm.Controls.Add(this.txtStudentName);
            this.panelRightForm.Controls.Add(this.lblPhone);
            this.panelRightForm.Controls.Add(this.txtPhone);
            this.panelRightForm.Controls.Add(this.lblCourse);
            this.panelRightForm.Controls.Add(this.cmbCourseName);
            this.panelRightForm.Controls.Add(this.lblShift);
            this.panelRightForm.Controls.Add(this.cmbScheduleShift);
            this.panelRightForm.Controls.Add(this.lblInstructor);
            this.panelRightForm.Controls.Add(this.txtInstructor);
            this.panelRightForm.Controls.Add(this.lblCourseFee);
            this.panelRightForm.Controls.Add(this.numCourseFee);
            this.panelRightForm.Controls.Add(this.lblPaidAmount);
            this.panelRightForm.Controls.Add(this.numPaidAmount);
            this.panelRightForm.Controls.Add(this.lblStatus);
            this.panelRightForm.Controls.Add(this.cmbStatus);
            this.panelRightForm.Controls.Add(this.btnEnrollStudent);
            this.panelRightForm.Controls.Add(this.btnUpdateStudent);
            this.panelRightForm.Controls.Add(this.btnRemoveStudent);
            this.panelRightForm.Controls.Add(this.btnClearFields);

            this.lblFormHeader.AutoSize = true;
            this.lblFormHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblFormHeader.ForeColor = System.Drawing.Color.FromArgb(49, 46, 129);
            this.lblFormHeader.Location = new System.Drawing.Point(18, 14);
            this.lblFormHeader.Text = "Student Enrollment Form";

            this.lblStudentName.AutoSize = true;
            this.lblStudentName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStudentName.Location = new System.Drawing.Point(18, 48);
            this.lblStudentName.Text = "Student Full Name:";

            this.txtStudentName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtStudentName.Location = new System.Drawing.Point(18, 68);
            this.txtStudentName.Size = new System.Drawing.Size(336, 25);

            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPhone.Location = new System.Drawing.Point(18, 102);
            this.lblPhone.Text = "Student / Guardian Phone:";

            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPhone.Location = new System.Drawing.Point(18, 122);
            this.txtPhone.Size = new System.Drawing.Size(162, 25);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatus.Location = new System.Drawing.Point(192, 102);
            this.lblStatus.Text = "Enrollment Status:";

            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbStatus.Items.AddRange(new object[] { "Active", "Completed", "Pending", "Dropped" });
            this.cmbStatus.Location = new System.Drawing.Point(192, 122);
            this.cmbStatus.Size = new System.Drawing.Size(162, 25);

            this.lblCourse.AutoSize = true;
            this.lblCourse.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCourse.Location = new System.Drawing.Point(18, 156);
            this.lblCourse.Text = "Select Course:";

            this.cmbCourseName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCourseName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbCourseName.Items.AddRange(new object[] {
                "C# & SQL Server",
                "Web Development (HTML/CSS/JS)",
                "Linux Server & Networking",
                "Python Programming",
                "Graphic Design & UI",
                "English Language (TOEFL/IELTS)"
            });
            this.cmbCourseName.Location = new System.Drawing.Point(18, 176);
            this.cmbCourseName.Size = new System.Drawing.Size(336, 25);
            this.cmbCourseName.SelectedIndexChanged += new System.EventHandler(this.cmbCourseName_SelectedIndexChanged);

            this.lblShift.AutoSize = true;
            this.lblShift.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblShift.Location = new System.Drawing.Point(18, 210);
            this.lblShift.Text = "Class Shift / Timing:";

            this.cmbScheduleShift.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbScheduleShift.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbScheduleShift.Items.AddRange(new object[] {
                "Morning (08:00 - 10:00)",
                "Mid-Day (10:30 - 12:30)",
                "Afternoon (02:00 - 04:00)",
                "Evening (04:30 - 06:30)"
            });
            this.cmbScheduleShift.Location = new System.Drawing.Point(18, 230);
            this.cmbScheduleShift.Size = new System.Drawing.Size(336, 25);

            this.lblInstructor.AutoSize = true;
            this.lblInstructor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblInstructor.Location = new System.Drawing.Point(18, 264);
            this.lblInstructor.Text = "Course Instructor:";

            this.txtInstructor.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtInstructor.Location = new System.Drawing.Point(18, 284);
            this.txtInstructor.Size = new System.Drawing.Size(336, 25);

            this.lblCourseFee.AutoSize = true;
            this.lblCourseFee.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCourseFee.Location = new System.Drawing.Point(18, 318);
            this.lblCourseFee.Text = "Total Course Fee ($):";

            this.numCourseFee.DecimalPlaces = 2;
            this.numCourseFee.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numCourseFee.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            this.numCourseFee.Location = new System.Drawing.Point(18, 338);
            this.numCourseFee.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numCourseFee.Size = new System.Drawing.Size(162, 25);
            this.numCourseFee.Value = new decimal(new int[] { 150, 0, 0, 0 });

            this.lblPaidAmount.AutoSize = true;
            this.lblPaidAmount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPaidAmount.Location = new System.Drawing.Point(192, 318);
            this.lblPaidAmount.Text = "Paid Amount ($):";

            this.numPaidAmount.DecimalPlaces = 2;
            this.numPaidAmount.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numPaidAmount.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            this.numPaidAmount.Location = new System.Drawing.Point(192, 338);
            this.numPaidAmount.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numPaidAmount.Size = new System.Drawing.Size(162, 25);
            this.numPaidAmount.Value = new decimal(new int[] { 100, 0, 0, 0 });

            // Buttons inside Right Panel
            this.btnEnrollStudent.BackColor = System.Drawing.Color.FromArgb(67, 56, 202);
            this.btnEnrollStudent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnrollStudent.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEnrollStudent.ForeColor = System.Drawing.Color.White;
            this.btnEnrollStudent.Location = new System.Drawing.Point(18, 385);
            this.btnEnrollStudent.Size = new System.Drawing.Size(336, 40);
            this.btnEnrollStudent.Text = "Register Student in Course";
            this.btnEnrollStudent.UseVisualStyleBackColor = false;
            this.btnEnrollStudent.Click += new System.EventHandler(this.btnEnrollStudent_Click);

            this.btnUpdateStudent.BackColor = System.Drawing.Color.FromArgb(14, 116, 144);
            this.btnUpdateStudent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateStudent.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnUpdateStudent.ForeColor = System.Drawing.Color.White;
            this.btnUpdateStudent.Location = new System.Drawing.Point(18, 435);
            this.btnUpdateStudent.Size = new System.Drawing.Size(162, 36);
            this.btnUpdateStudent.Text = "Update Record";
            this.btnUpdateStudent.UseVisualStyleBackColor = false;
            this.btnUpdateStudent.Click += new System.EventHandler(this.btnUpdateStudent_Click);

            this.btnRemoveStudent.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnRemoveStudent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveStudent.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRemoveStudent.ForeColor = System.Drawing.Color.White;
            this.btnRemoveStudent.Location = new System.Drawing.Point(192, 435);
            this.btnRemoveStudent.Size = new System.Drawing.Size(162, 36);
            this.btnRemoveStudent.Text = "Remove Student";
            this.btnRemoveStudent.UseVisualStyleBackColor = false;
            this.btnRemoveStudent.Click += new System.EventHandler(this.btnRemoveStudent_Click);

            this.btnClearFields.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnClearFields.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearFields.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClearFields.ForeColor = System.Drawing.Color.White;
            this.btnClearFields.Location = new System.Drawing.Point(18, 480);
            this.btnClearFields.Size = new System.Drawing.Size(336, 35);
            this.btnClearFields.Text = "Reset Form";
            this.btnClearFields.UseVisualStyleBackColor = false;
            this.btnClearFields.Click += new System.EventHandler(this.btnClearFields_Click);

            // Left/Center Main Workspace
            this.panelWorkspace.BackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            this.panelWorkspace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelWorkspace.Controls.Add(this.lblSearch);
            this.panelWorkspace.Controls.Add(this.txtSearch);
            this.panelWorkspace.Controls.Add(this.btnPrintSlip);
            this.panelWorkspace.Controls.Add(this.dgvEnrollments);
            this.panelWorkspace.Controls.Add(this.panelStatsStrip);

            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSearch.Location = new System.Drawing.Point(18, 20);
            this.lblSearch.Text = "Search Student / Course / Shift:";

            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSearch.Location = new System.Drawing.Point(225, 16);
            this.txtSearch.Size = new System.Drawing.Size(340, 25);
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            this.btnPrintSlip.BackColor = System.Drawing.Color.FromArgb(49, 46, 129);
            this.btnPrintSlip.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrintSlip.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnPrintSlip.ForeColor = System.Drawing.Color.White;
            this.btnPrintSlip.Location = new System.Drawing.Point(580, 14);
            this.btnPrintSlip.Size = new System.Drawing.Size(185, 30);
            this.btnPrintSlip.Text = "Preview Admission Slip";
            this.btnPrintSlip.UseVisualStyleBackColor = false;
            this.btnPrintSlip.Click += new System.EventHandler(this.btnPrintSlip_Click);

            // Students Table
            this.dgvEnrollments.AllowUserToAddRows = false;
            this.dgvEnrollments.AllowUserToDeleteRows = false;
            this.dgvEnrollments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEnrollments.BackgroundColor = System.Drawing.Color.White;
            this.dgvEnrollments.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvEnrollments.Location = new System.Drawing.Point(18, 54);
            this.dgvEnrollments.MultiSelect = false;
            this.dgvEnrollments.ReadOnly = true;
            this.dgvEnrollments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEnrollments.Size = new System.Drawing.Size(747, 480);
            this.dgvEnrollments.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEnrollments_CellClick);

            // Bottom Stats Summary Strip inside Left Workspace
            this.panelStatsStrip.BackColor = System.Drawing.Color.White;
            this.panelStatsStrip.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelStatsStrip.Location = new System.Drawing.Point(18, 546);
            this.panelStatsStrip.Size = new System.Drawing.Size(747, 54);
            this.panelStatsStrip.Controls.Add(this.lblStatStudents);
            this.panelStatsStrip.Controls.Add(this.lblStatCollected);
            this.panelStatsStrip.Controls.Add(this.lblStatRemaining);

            this.lblStatStudents.AutoSize = true;
            this.lblStatStudents.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStatStudents.ForeColor = System.Drawing.Color.FromArgb(49, 46, 129);
            this.lblStatStudents.Location = new System.Drawing.Point(16, 16);
            this.lblStatStudents.Text = "Enrolled Students: 0";

            this.lblStatCollected.AutoSize = true;
            this.lblStatCollected.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStatCollected.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.lblStatCollected.Location = new System.Drawing.Point(255, 16);
            this.lblStatCollected.Text = "Paid Tuition: $0.00";

            this.lblStatRemaining.AutoSize = true;
            this.lblStatRemaining.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStatRemaining.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblStatRemaining.Location = new System.Drawing.Point(495, 16);
            this.lblStatRemaining.Text = "Balance Due: $0.00";

            // Printing
            this.printDocSlip.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocSlip_PrintPage);
            this.printPreviewSlip.Document = this.printDocSlip;
            this.printPreviewSlip.WindowState = System.Windows.Forms.FormWindowState.Maximized;

            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1160, 680);
            this.Controls.Add(this.panelWorkspace);
            this.Controls.Add(this.panelRightForm);
            this.Controls.Add(this.panelTopNav);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Course Student Registration System - Visual Studio 2017";

            this.panelTopNav.ResumeLayout(false);
            this.panelTopNav.PerformLayout();
            this.panelRightForm.ResumeLayout(false);
            this.panelRightForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCourseFee)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPaidAmount)).EndInit();
            this.panelWorkspace.ResumeLayout(false);
            this.panelWorkspace.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnrollments)).EndInit();
            this.panelStatsStrip.ResumeLayout(false);
            this.panelStatsStrip.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
