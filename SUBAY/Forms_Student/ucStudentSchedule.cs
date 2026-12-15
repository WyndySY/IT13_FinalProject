using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SUBAY.DataAccess;
using SUBAY.Helpers;

namespace SUBAY.Forms_Student
{
    /// <summary>
    /// Read-only view of the logged-in student's enrolled subjects, block/sections, and schedules.
    /// </summary>
    public class ucStudentSchedule : UserControl
    {
        private Panel pnlTop;
        private Panel pnlGap;
        private Panel pnlGrid;
        private Label lblTitle;
        private Label lblInfo;
        private ComboBox cboFilterSY;
        private ComboBox cboFilterSem;
        private DataGridView dgvSchedule;

        public ucStudentSchedule()
        {
            InitializeUi();
        }

        private void InitializeUi()
        {
            BackColor = AppTheme.ContentBack;
            Size = new Size(914, 581);

            pnlTop = new Panel { Dock = DockStyle.Top, Height = 74, BackColor = Color.White };
            lblTitle = new Label
            {
                Text = "My Subjects & Schedule",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = AppTheme.TextDark,
                Location = new Point(18, 12),
                AutoSize = true
            };
            lblInfo = new Label
            {
                Text = "Loading enrolled subjects...",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = AppTheme.TextMuted,
                Location = new Point(18, 40),
                AutoSize = true
            };
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Controls.Add(lblInfo);

            pnlGap = new Panel { Dock = DockStyle.Top, Height = 16, BackColor = AppTheme.ContentBack };

            pnlGrid = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16) };
            dgvSchedule = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false
            };
            dgvSchedule.DataBindingComplete += (s, e) => dgvSchedule.ClearSelection();
            pnlGrid.Controls.Add(dgvSchedule);

            Controls.Add(pnlGrid);
            Controls.Add(pnlGap);
            Controls.Add(pnlTop);

            Load += ucStudentSchedule_Load;
        }

        private void ucStudentSchedule_Load(object sender, EventArgs e)
        {
            AppTheme.StyleCard(pnlTop);
            AppTheme.StyleCard(pnlGrid);
            AppTheme.StyleGrid(dgvSchedule);

            FlowLayoutPanel bar = AppTheme.CreateTopRightFilterBar(pnlTop);
            cboFilterSY = AppTheme.AddFilterDropdown(bar, "SY:", 105, 130, (s, ev) => LoadSchedule());
            cboFilterSY.Items.Add("All Years");
            foreach (string sy in SchoolYear.Choices())
                cboFilterSY.Items.Add(sy);
            if (!cboFilterSY.Items.Contains(ActiveTerm.SchoolYear))
                cboFilterSY.Items.Add(ActiveTerm.SchoolYear);
            cboFilterSY.SelectedItem = ActiveTerm.SchoolYear;

            cboFilterSem = AppTheme.AddFilterDropdown(bar, "Semester:", 118, 145, (s, ev) => LoadSchedule());
            cboFilterSem.Items.AddRange(new object[] { "All Semesters", "1st Semester", "2nd Semester", "Summer" });
            cboFilterSem.SelectedItem = ActiveTerm.Semester;

            LoadSchedule();
        }

        private void LoadSchedule()
        {
            if (!CurrentUser.StudentID.HasValue)
            {
                lblInfo.Text = "Your account is not linked to a Student profile yet. Please contact the Registrar.";
                dgvSchedule.DataSource = null;
                return;
            }

            string filterSY = cboFilterSY.SelectedIndex > 0 ? cboFilterSY.SelectedItem.ToString() : "";
            string filterSem = cboFilterSem.SelectedIndex > 0 ? cboFilterSem.SelectedItem.ToString() : "";

            string query =
                "SELECT e.SchoolYear AS [School Year], e.Semester, " +
                "       cp.ProgramCode + ' ' + sec.SectionName AS [Block / Section], " +
                "       sub.SubjectCode AS [Subject Code], " +
                "       sub.SubjectTitle AS [Subject Title], " +
                "       sub.Units, " +
                "       cs.DayOfWeek AS [Day], " +
                "       FORMAT(CAST(cs.TimeStart AS DATETIME), 'hh:mm tt') + ' - ' + " +
                "       FORMAT(CAST(cs.TimeEnd AS DATETIME), 'hh:mm tt') AS [Time], " +
                "       cs.Room, " +
                "       i.LastName + ', ' + i.FirstName AS [Instructor], " +
                "       e.EnrollmentStatus AS [Status] " +
                "FROM Enrollments e " +
                "INNER JOIN EnrollmentDetails ed ON e.EnrollmentID = ed.EnrollmentID " +
                "INNER JOIN ClassSchedules cs    ON ed.ScheduleID = cs.ScheduleID " +
                "INNER JOIN Sections sec         ON cs.SectionID = sec.SectionID " +
                "INNER JOIN Programs cp          ON sec.ProgramID = cp.ProgramID " +
                "INNER JOIN Subjects sub         ON cs.SubjectID = sub.SubjectID " +
                "INNER JOIN Instructors i        ON cs.InstructorID = i.InstructorID " +
                "WHERE e.StudentID = @StudentID " +
                "  AND (@SY = '' OR e.SchoolYear = @SY) " +
                "  AND (@Sem = '' OR e.Semester = @Sem) " +
                "ORDER BY e.SchoolYear DESC, e.Semester, sub.SubjectCode, " +
                "         CASE cs.DayOfWeek WHEN 'Monday' THEN 1 WHEN 'Tuesday' THEN 2 WHEN 'Wednesday' THEN 3 " +
                "                           WHEN 'Thursday' THEN 4 WHEN 'Friday' THEN 5 ELSE 6 END, cs.TimeStart";

            DataTable dt = DatabaseHelper.ExecuteQuery(query, new[]
            {
                new SqlParameter("@StudentID", CurrentUser.StudentID.Value),
                new SqlParameter("@SY", filterSY),
                new SqlParameter("@Sem", filterSem)
            });

            dgvSchedule.DataSource = dt;
            if (dgvSchedule.Columns.Contains("Subject Code"))
            {
                dgvSchedule.Columns["School Year"].FillWeight = 78;
                dgvSchedule.Columns["Semester"].FillWeight = 86;
                dgvSchedule.Columns["Block / Section"].FillWeight = 88;
                dgvSchedule.Columns["Subject Code"].FillWeight = 78;
                dgvSchedule.Columns["Subject Title"].FillWeight = 145;
                dgvSchedule.Columns["Units"].FillWeight = 45;
                dgvSchedule.Columns["Day"].FillWeight = 68;
                dgvSchedule.Columns["Time"].FillWeight = 115;
                dgvSchedule.Columns["Room"].FillWeight = 62;
                dgvSchedule.Columns["Instructor"].FillWeight = 105;
                dgvSchedule.Columns["Status"].FillWeight = 68;
            }

            if (dt.Rows.Count == 0)
            {
                lblInfo.Text = "No enrolled subjects found for the selected term.";
                return;
            }

            HashSet<string> blocks = new HashSet<string>();
            Dictionary<string, decimal> subjectUnits = new Dictionary<string, decimal>();
            foreach (DataRow row in dt.Rows)
            {
                blocks.Add(row["Block / Section"].ToString());
                string code = row["Subject Code"].ToString();
                if (!subjectUnits.ContainsKey(code))
                    subjectUnits[code] = Convert.ToDecimal(row["Units"]);
            }

            decimal totalUnits = 0;
            foreach (decimal u in subjectUnits.Values) totalUnits += u;

            lblInfo.Text = "Block(s): " + string.Join(", ", blocks) +
                           "   •   " + subjectUnits.Count + " subject(s), " +
                           totalUnits.ToString("0.0") + " total unit(s)";
        }
    }
}
