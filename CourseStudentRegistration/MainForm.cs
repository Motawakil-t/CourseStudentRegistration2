using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using CourseStudentRegistration.Data;
using CourseStudentRegistration.Models;

namespace CourseStudentRegistration
{
    public partial class MainForm : Form
    {
        private readonly BindingList<StudentEnrollment> _enrollments = new BindingList<StudentEnrollment>();
        private readonly DatabaseHelper _dbHelper = new DatabaseHelper();
        private int _nextLocalId = 1;

        public MainForm()
        {
            InitializeComponent();
            SetDefaultDropdowns();
            ConfigureGrid();
            InitializeData();
        }

        private void SetDefaultDropdowns()
        {
            cmbCourseName.SelectedIndex = 0;
            cmbScheduleShift.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
        }

        private void ConfigureGrid()
        {
            dgvEnrollments.AutoGenerateColumns = false;
            dgvEnrollments.DataSource = _enrollments;
            dgvEnrollments.Columns.Clear();

            dgvEnrollments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "EnrollmentID", HeaderText = "ID", FillWeight = 7 });
            dgvEnrollments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "StudentName", HeaderText = "Student Name", FillWeight = 18 });
            dgvEnrollments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CourseName", HeaderText = "Course", FillWeight = 20 });
            dgvEnrollments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ScheduleShift", HeaderText = "Shift", FillWeight = 17 });
            dgvEnrollments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CourseFee",
                HeaderText = "Fee",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" },
                FillWeight = 9
            });
            dgvEnrollments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PaidAmount",
                HeaderText = "Paid",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" },
                FillWeight = 9
            });
            dgvEnrollments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "BalanceDue",
                HeaderText = "Balance",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" },
                FillWeight = 10
            });
            dgvEnrollments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Status", HeaderText = "Status", FillWeight = 10 });
        }

        private void InitializeData()
        {
            string err;
            if (_dbHelper.EnsureDatabaseAndTable(out err))
            {
                var sqlRecords = _dbHelper.LoadEnrollmentsFromSql();
                if (sqlRecords.Count > 0)
                {
                    foreach (var r in sqlRecords)
                    {
                        _enrollments.Add(r);
                    }
                    _nextLocalId = _enrollments.Max(x => x.EnrollmentID) + 1;
                }
                else
                {
                    SeedSampleEnrollments();
                    _dbHelper.SyncAllEnrollmentsToSql(_enrollments);
                }
                UpdateConnectionStatus(true);
            }
            else
            {
                SeedSampleEnrollments();
                UpdateConnectionStatus(false);
            }

            UpdateSummaryStats();
        }

        private void SeedSampleEnrollments()
        {
            _enrollments.Add(new StudentEnrollment
            {
                EnrollmentID = _nextLocalId++,
                StudentName = "Ahmad Milad",
                Phone = "0700112233",
                CourseName = "C# & SQL Server",
                ScheduleShift = "Morning (08:00 - 10:00)",
                InstructorName = "Ustad Karimi",
                CourseFee = 150.00m,
                PaidAmount = 150.00m,
                Status = "Active",
                EnrollDate = DateTime.Now
            });

            _enrollments.Add(new StudentEnrollment
            {
                EnrollmentID = _nextLocalId++,
                StudentName = "Qasim Atef",
                Phone = "0788554433",
                CourseName = "Linux Server & Networking",
                ScheduleShift = "Afternoon (02:00 - 04:00)",
                InstructorName = "Ustad Ahmadi",
                CourseFee = 180.00m,
                PaidAmount = 100.00m,
                Status = "Active",
                EnrollDate = DateTime.Now
            });
        }

        private void UpdateConnectionStatus(bool connected)
        {
            lblDbStatus.Text = _dbHelper.LastStatusMessage;
            lblDbStatus.ForeColor = connected
                ? Color.FromArgb(165, 243, 252)
                : Color.FromArgb(253, 224, 71);
        }

        private void UpdateSummaryStats()
        {
            lblStatStudents.Text = "Enrolled Students: " + _enrollments.Count;
            decimal totalPaid = _enrollments.Sum(e => e.PaidAmount);
            decimal totalDue = _enrollments.Sum(e => e.BalanceDue);
            lblStatCollected.Text = "Paid Tuition: " + totalPaid.ToString("C2");
            lblStatRemaining.Text = "Balance Due: " + totalDue.ToString("C2");
        }

        private void cmbCourseName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCourseName.SelectedItem == null) return;
            string course = cmbCourseName.SelectedItem.ToString();
            if (course.Contains("C#"))
                numCourseFee.Value = 150.00m;
            else if (course.Contains("Web"))
                numCourseFee.Value = 140.00m;
            else if (course.Contains("Linux"))
                numCourseFee.Value = 180.00m;
            else if (course.Contains("Python"))
                numCourseFee.Value = 160.00m;
            else if (course.Contains("Graphic"))
                numCourseFee.Value = 130.00m;
            else
                numCourseFee.Value = 120.00m;
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtStudentName.Text))
            {
                MessageBox.Show("Please enter the student's full name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStudentName.Focus();
                return false;
            }
            return true;
        }

        private void btnEnrollStudent_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            var record = new StudentEnrollment
            {
                EnrollmentID = _nextLocalId++,
                StudentName = txtStudentName.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                CourseName = cmbCourseName.SelectedItem.ToString(),
                ScheduleShift = cmbScheduleShift.SelectedItem.ToString(),
                InstructorName = txtInstructor.Text.Trim(),
                CourseFee = numCourseFee.Value,
                PaidAmount = numPaidAmount.Value,
                Status = cmbStatus.SelectedItem.ToString(),
                EnrollDate = DateTime.Now
            };

            _enrollments.Insert(0, record);
            TryAutoSync();
            UpdateSummaryStats();
            ClearInputs();
        }

        private void btnUpdateStudent_Click(object sender, EventArgs e)
        {
            if (dgvEnrollments.CurrentRow == null || dgvEnrollments.CurrentRow.Index < 0)
            {
                MessageBox.Show("Please select a student row from the table to update.", "Update Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidateInputs()) return;

            StudentEnrollment selected = dgvEnrollments.CurrentRow.DataBoundItem as StudentEnrollment;
            if (selected == null) return;

            selected.StudentName = txtStudentName.Text.Trim();
            selected.Phone = txtPhone.Text.Trim();
            selected.CourseName = cmbCourseName.SelectedItem.ToString();
            selected.ScheduleShift = cmbScheduleShift.SelectedItem.ToString();
            selected.InstructorName = txtInstructor.Text.Trim();
            selected.CourseFee = numCourseFee.Value;
            selected.PaidAmount = numPaidAmount.Value;
            selected.Status = cmbStatus.SelectedItem.ToString();

            _enrollments.ResetBindings();
            TryAutoSync();
            UpdateSummaryStats();
            ClearInputs();
        }

        private void btnRemoveStudent_Click(object sender, EventArgs e)
        {
            if (dgvEnrollments.CurrentRow == null || dgvEnrollments.CurrentRow.Index < 0)
            {
                MessageBox.Show("Please select a student record to remove.", "Remove Student", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            StudentEnrollment selected = dgvEnrollments.CurrentRow.DataBoundItem as StudentEnrollment;
            if (selected == null) return;

            var confirm = MessageBox.Show(
                "Remove student '" + selected.StudentName + "' from course '" + selected.CourseName + "'?",
                "Confirm Remove",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                _enrollments.Remove(selected);
                TryAutoSync();
                UpdateSummaryStats();
                ClearInputs();
            }
        }

        private void btnClearFields_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void ClearInputs()
        {
            txtStudentName.Clear();
            txtPhone.Clear();
            cmbCourseName.SelectedIndex = 0;
            cmbScheduleShift.SelectedIndex = 0;
            txtInstructor.Clear();
            numCourseFee.Value = 150.00m;
            numPaidAmount.Value = 100.00m;
            cmbStatus.SelectedIndex = 0;
            dgvEnrollments.ClearSelection();
        }

        private void dgvEnrollments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            StudentEnrollment selected = dgvEnrollments.Rows[e.RowIndex].DataBoundItem as StudentEnrollment;
            if (selected == null) return;

            txtStudentName.Text = selected.StudentName;
            txtPhone.Text = selected.Phone;
            if (cmbCourseName.Items.Contains(selected.CourseName))
                cmbCourseName.SelectedItem = selected.CourseName;
            if (cmbScheduleShift.Items.Contains(selected.ScheduleShift))
                cmbScheduleShift.SelectedItem = selected.ScheduleShift;
            txtInstructor.Text = selected.InstructorName;
            numCourseFee.Value = selected.CourseFee;
            numPaidAmount.Value = selected.PaidAmount;
            if (cmbStatus.Items.Contains(selected.Status))
                cmbStatus.SelectedItem = selected.Status;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string term = txtSearch.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(term))
            {
                dgvEnrollments.DataSource = _enrollments;
                return;
            }

            var filtered = _enrollments.Where(s =>
                (s.StudentName != null && s.StudentName.ToLower().Contains(term)) ||
                (s.CourseName != null && s.CourseName.ToLower().Contains(term)) ||
                (s.ScheduleShift != null && s.ScheduleShift.ToLower().Contains(term)) ||
                (s.Phone != null && s.Phone.ToLower().Contains(term))
            ).ToList();

            dgvEnrollments.DataSource = new BindingList<StudentEnrollment>(filtered);
        }

        private void TryAutoSync()
        {
            if (_dbHelper.IsSqlConnected)
            {
                try
                {
                    _dbHelper.SyncAllEnrollmentsToSql(_enrollments);
                }
                catch
                {
                    UpdateConnectionStatus(false);
                }
            }
        }

        private void btnSyncSql_Click(object sender, EventArgs e)
        {
            string err;
            if (_dbHelper.EnsureDatabaseAndTable(out err))
            {
                _dbHelper.SyncAllEnrollmentsToSql(_enrollments);
                UpdateConnectionStatus(true);
                MessageBox.Show("All student course registrations synced successfully with SQL Server (CourseAcademyDB)!", "SQL Sync Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                UpdateConnectionStatus(false);
                MessageBox.Show("Could not connect to SQL Server. Continuing in Local Mode.\n\nDetails: " + err, "SQL Connection Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnPrintSlip_Click(object sender, EventArgs e)
        {
            if (dgvEnrollments.CurrentRow == null || dgvEnrollments.CurrentRow.Index < 0)
            {
                MessageBox.Show("Please select a student row to preview their admission slip.", "Admission Slip", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            printPreviewSlip.ShowDialog();
        }

        private void printDocSlip_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (dgvEnrollments.CurrentRow == null) return;
            StudentEnrollment s = dgvEnrollments.CurrentRow.DataBoundItem as StudentEnrollment;
            if (s == null) return;

            Graphics g = e.Graphics;
            Font titleFont = new Font("Segoe UI", 15, FontStyle.Bold);
            Font boldFont = new Font("Segoe UI", 10, FontStyle.Bold);
            Font regFont = new Font("Segoe UI", 10, FontStyle.Regular);

            float x = 50;
            float y = 50;
            float step = 25;

            g.DrawString("COURSE STUDENT ADMISSION & FEE SLIP", titleFont, Brushes.Indigo, x, y);
            y += 38;
            g.DrawString("Enrollment ID: #" + s.EnrollmentID + "    Date: " + s.EnrollDate.ToString("yyyy-MM-dd HH:mm"), regFont, Brushes.Black, x, y);
            y += step;
            g.DrawString("Student Name:  " + s.StudentName, boldFont, Brushes.Black, x, y);
            y += step;
            g.DrawString("Phone:         " + s.Phone, regFont, Brushes.Black, x, y);
            y += step;
            g.DrawString("Course:        " + s.CourseName, regFont, Brushes.Black, x, y);
            y += step;
            g.DrawString("Class Shift:   " + s.ScheduleShift, regFont, Brushes.Black, x, y);
            y += step;
            g.DrawString("Instructor:    " + s.InstructorName, regFont, Brushes.Black, x, y);
            y += step;
            g.DrawString("Status:        " + s.Status, regFont, Brushes.Black, x, y);
            y += step + 8;
            g.DrawString("Total Fee:     " + s.CourseFee.ToString("C2"), regFont, Brushes.Black, x, y);
            y += step;
            g.DrawString("Paid Amount:   " + s.PaidAmount.ToString("C2"), boldFont, Brushes.DarkGreen, x, y);
            y += step;
            g.DrawString("Balance Due:   " + s.BalanceDue.ToString("C2"), boldFont, Brushes.DarkRed, x, y);
        }
    }
}
