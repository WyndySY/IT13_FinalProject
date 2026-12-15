using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SUBAY.DataAccess;
using SUBAY.Helpers;

namespace SUBAY.Forms_Student
{
    /// <summary>
    /// Read-only view of the logged-in student's attendance summary and daily attendance log.
    /// </summary>
    public class ucStudentAttendance : UserControl
    {
        private Panel pnlTop;
        private Panel pnlGapTop;
        private Panel pnlSummary;
        private Panel pnlGapMid;
        private Panel pnlLog;

        private Label lblTitle;
        private Label lblInfo;
        private Label lblSummaryTitle;
        private Label lblLogTitle;

        private ComboBox cboFilterSY;
        private ComboBox cboFilterSem;
        private ComboBox cboFilterSubject;

        private DataGridView dgvSummary;
        private DataGridView dgvLog;

        public ucStudentAttendance()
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
                Text = "My Attendance",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = AppTheme.TextDark,
                Location = new Point(18, 12),
                AutoSize = true
            };
            lblInfo = new Label
            {
                Text = "Loading attendance records...",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = AppTheme.TextMuted,
                Location = new Point(18, 40),
                AutoSize = true
            };
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Controls.Add(lblInfo);

            pnlGapTop = new Panel { Dock = DockStyle.Top, Height = 14, BackColor = AppTheme.ContentBack };

            pnlSummary = new Panel { Dock = DockStyle.Top, Height = 195, BackColor = Color.White, Padding = new Padding(16, 44, 16, 12) };
            lblSummaryTitle = new Label
            {
                Text = "Attendance Summary by Subject",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = AppTheme.TextDark,
                Location = new Point(16, 12),
                AutoSize = true
            };
            dgvSummary = CreateReadOnlyGrid();
            pnlSummary.Controls.Add(dgvSummary);
            pnlSummary.Controls.Add(lblSummaryTitle);

            pnlGapMid = new Panel { Dock = DockStyle.Top, Height = 14, BackColor = AppTheme.ContentBack };

            pnlLog = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16, 44, 16, 14) };
            lblLogTitle = new Label
            {
                Text = "Daily Attendance Log",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = AppTheme.TextDark,
                Location = new Point(16, 12),
                AutoSize = true
            };
            dgvLog = CreateReadOnlyGrid();
            dgvLog.CellFormatting += dgvLog_CellFormatting;
            pnlLog.Controls.Add(dgvLog);
            pnlLog.Controls.Add(lblLogTitle);

            Controls.Add(pnlLog);
            Controls.Add(pnlGapMid);
            Controls.Add(pnlSummary);
            Controls.Add(pnlGapTop);
            Controls.Add(pnlTop);

            Load += ucStudentAttendance_Load;
        }

        private static DataGridView CreateReadOnlyGrid()
        {
            DataGridView grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false
            };
            grid.DataBindingComplete += (s, e) => grid.ClearSelection();
            return grid;
        }

        private void ucStudentAttendance_Load(object sender, EventArgs e)
        {
            AppTheme.StyleCard(pnlTop);
            AppTheme.StyleCard(pnlSummary);
            AppTheme.StyleCard(pnlLog);
            AppTheme.StyleGrid(dgvSummary);
            AppTheme.StyleGrid(dgvLog);

            HookHeaderDivider(pnlSummary, lblSummaryTitle);
            HookHeaderDivider(pnlLog, lblLogTitle);

            FlowLayoutPanel bar = AppTheme.CreateTopRightFilterBar(pnlTop);
            cboFilterSY = AppTheme.AddFilterDropdown(bar, "SY:", 98, 120, (s, ev) => OnTermChanged());
            cboFilterSY.Items.Add("All Years");
            foreach (string sy in SchoolYear.Choices())
                cboFilterSY.Items.Add(sy);
            if (!cboFilterSY.Items.Contains(ActiveTerm.SchoolYear))
                cboFilterSY.Items.Add(ActiveTerm.SchoolYear);
            cboFilterSY.SelectedItem = ActiveTerm.SchoolYear;

            cboFilterSem = AppTheme.AddFilterDropdown(bar, "Semester:", 112, 138, (s, ev) => OnTermChanged());
            cboFilterSem.Items.AddRange(new object[] { "All Semesters", "1st Semester", "2nd Semester", "Summer" });
            cboFilterSem.SelectedItem = ActiveTerm.Semester;

            cboFilterSubject = AppTheme.AddFilterDropdown(bar, "Subject:", 140, 260, (s, ev) => LoadAttendance());

            LoadSubjectFilter();
            LoadAttendance();
        }

        private static void HookHeaderDivider(Panel card, Label title)
        {
            card.Paint += (s, ev) =>
            {
                int y = title.Bottom + 6;
                using (Pen div = new Pen(AppTheme.CardBorder, 1F))
                    ev.Graphics.DrawLine(div, 16, y, card.ClientSize.Width - 16, y);
            };
        }

        private void OnTermChanged()
        {
            LoadSubjectFilter();
            LoadAttendance();
        }

        private void LoadSubjectFilter()
        {
            if (!CurrentUser.StudentID.HasValue)
            {
                AppTheme.BindAllOption(cboFilterSubject, new DataTable(), "SubjectID", "Display", "All Subjects");
                return;
            }

            string filterSY = cboFilterSY.SelectedIndex > 0 ? cboFilterSY.SelectedItem.ToString() : "";
            string filterSem = cboFilterSem.SelectedIndex > 0 ? cboFilterSem.SelectedItem.ToString() : "";

            DataTable subjects = DatabaseHelper.ExecuteQuery(
                "SELECT DISTINCT sub.SubjectID, sub.SubjectCode + ' - ' + sub.SubjectTitle AS Display " +
                "FROM Enrollments e " +
                "INNER JOIN EnrollmentDetails ed ON e.EnrollmentID = ed.EnrollmentID " +
                "INNER JOIN ClassSchedules cs    ON ed.ScheduleID = cs.ScheduleID " +
                "INNER JOIN Subjects sub         ON cs.SubjectID = sub.SubjectID " +
                "WHERE e.StudentID = @StudentID " +
                "  AND (@SY = '' OR e.SchoolYear = @SY) " +
                "  AND (@Sem = '' OR e.Semester = @Sem) " +
                "ORDER BY Display",
                new[]
                {
                    new SqlParameter("@StudentID", CurrentUser.StudentID.Value),
                    new SqlParameter("@SY", filterSY),
                    new SqlParameter("@Sem", filterSem)
                });

            AppTheme.BindAllOption(cboFilterSubject, subjects, "SubjectID", "Display", "All Subjects");
        }

        private void LoadAttendance()
        {
            if (!CurrentUser.StudentID.HasValue)
            {
                lblInfo.Text = "Your account is not linked to a Student profile yet. Please contact the Registrar.";
                dgvSummary.DataSource = null;
                dgvLog.DataSource = null;
                return;
            }

            string filterSY = cboFilterSY.SelectedIndex > 0 ? cboFilterSY.SelectedItem.ToString() : "";
            string filterSem = cboFilterSem.SelectedIndex > 0 ? cboFilterSem.SelectedItem.ToString() : "";
            int filterSubjectId = AppTheme.SelectedIntValue(cboFilterSubject);

            SqlParameter[] parameters =
            {
                new SqlParameter("@StudentID", CurrentUser.StudentID.Value),
                new SqlParameter("@SY", filterSY),
                new SqlParameter("@Sem", filterSem),
                new SqlParameter("@SubjectID", filterSubjectId)
            };

            string summaryQuery =
                "SELECT sub.SubjectCode + ' - ' + sub.SubjectTitle AS [Subject], " +
                "       cp.ProgramCode + ' ' + sec.SectionName AS [Block / Section], " +
                "       SUM(CASE WHEN a.Status = 'Present' THEN 1 ELSE 0 END) AS [Present], " +
                "       SUM(CASE WHEN a.Status = 'Late'    THEN 1 ELSE 0 END) AS [Late], " +
                "       SUM(CASE WHEN a.Status = 'Absent'  THEN 1 ELSE 0 END) AS [Absent], " +
                "       SUM(CASE WHEN a.Status = 'Excused' THEN 1 ELSE 0 END) AS [Excused], " +
                "       COUNT(a.AttendanceID) AS [Total], " +
                "       CASE WHEN COUNT(a.AttendanceID) = 0 THEN '-' " +
                "            ELSE CAST(CAST(ROUND(100.0 * SUM(CASE WHEN a.Status IN ('Present','Late') THEN 1 ELSE 0 END) / COUNT(a.AttendanceID), 0) AS INT) AS VARCHAR(5)) + '%' " +
                "       END AS [Rate] " +
                "FROM Enrollments e " +
                "INNER JOIN EnrollmentDetails ed ON e.EnrollmentID = ed.EnrollmentID " +
                "INNER JOIN ClassSchedules cs    ON ed.ScheduleID = cs.ScheduleID " +
                "INNER JOIN Sections sec         ON cs.SectionID = sec.SectionID " +
                "INNER JOIN Programs cp          ON sec.ProgramID = cp.ProgramID " +
                "INNER JOIN Subjects sub         ON cs.SubjectID = sub.SubjectID " +
                "LEFT JOIN Attendance a          ON ed.DetailID = a.DetailID " +
                "WHERE e.StudentID = @StudentID " +
                "  AND (@SY = '' OR e.SchoolYear = @SY) " +
                "  AND (@Sem = '' OR e.Semester = @Sem) " +
                "  AND (@SubjectID = 0 OR sub.SubjectID = @SubjectID) " +
                "GROUP BY sub.SubjectCode, sub.SubjectTitle, cp.ProgramCode, sec.SectionName " +
                "ORDER BY sub.SubjectCode";

            DataTable summary = DatabaseHelper.ExecuteQuery(summaryQuery, parameters);
            dgvSummary.DataSource = summary;
            if (dgvSummary.Columns.Contains("Subject"))
            {
                dgvSummary.Columns["Subject"].FillWeight = 160;
                dgvSummary.Columns["Block / Section"].FillWeight = 90;
                foreach (string col in new[] { "Present", "Late", "Absent", "Excused", "Total", "Rate" })
                {
                    dgvSummary.Columns[col].FillWeight = 48;
                    dgvSummary.Columns[col].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }

            string logQuery =
                "SELECT CONVERT(VARCHAR(10), a.AttendanceDate, 120) AS [Date], " +
                "       sub.SubjectCode + ' - ' + sub.SubjectTitle AS [Subject], " +
                "       cp.ProgramCode + ' ' + sec.SectionName AS [Block / Section], " +
                "       cs.DayOfWeek AS [Day], " +
                "       a.Status, " +
                "       ISNULL(a.Remarks, '-') AS [Remarks] " +
                "FROM Attendance a " +
                "INNER JOIN EnrollmentDetails ed ON a.DetailID = ed.DetailID " +
                "INNER JOIN Enrollments e        ON ed.EnrollmentID = e.EnrollmentID " +
                "INNER JOIN ClassSchedules cs    ON ed.ScheduleID = cs.ScheduleID " +
                "INNER JOIN Sections sec         ON cs.SectionID = sec.SectionID " +
                "INNER JOIN Programs cp          ON sec.ProgramID = cp.ProgramID " +
                "INNER JOIN Subjects sub         ON cs.SubjectID = sub.SubjectID " +
                "WHERE e.StudentID = @StudentID " +
                "  AND (@SY = '' OR e.SchoolYear = @SY) " +
                "  AND (@Sem = '' OR e.Semester = @Sem) " +
                "  AND (@SubjectID = 0 OR sub.SubjectID = @SubjectID) " +
                "ORDER BY a.AttendanceDate DESC, sub.SubjectCode";

            DataTable log = DatabaseHelper.ExecuteQuery(logQuery, new[]
            {
                new SqlParameter("@StudentID", CurrentUser.StudentID.Value),
                new SqlParameter("@SY", filterSY),
                new SqlParameter("@Sem", filterSem),
                new SqlParameter("@SubjectID", filterSubjectId)
            });
            dgvLog.DataSource = log;
            if (dgvLog.Columns.Contains("Date"))
            {
                dgvLog.Columns["Date"].FillWeight = 78;
                dgvLog.Columns["Subject"].FillWeight = 155;
                dgvLog.Columns["Block / Section"].FillWeight = 88;
                dgvLog.Columns["Day"].FillWeight = 68;
                dgvLog.Columns["Status"].FillWeight = 68;
                dgvLog.Columns["Remarks"].FillWeight = 125;
                dgvLog.Columns["Status"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            int p = 0, l = 0, ab = 0, ex = 0, tot = 0;
            foreach (DataRow row in summary.Rows)
            {
                p += Convert.ToInt32(row["Present"]);
                l += Convert.ToInt32(row["Late"]);
                ab += Convert.ToInt32(row["Absent"]);
                ex += Convert.ToInt32(row["Excused"]);
                tot += Convert.ToInt32(row["Total"]);
            }

            if (tot == 0)
            {
                lblInfo.Text = "No attendance records recorded yet for the selected filter.";
            }
            else
            {
                double rate = 100.0 * (p + l) / tot;
                lblInfo.Text = "Present: " + p + "   •   Late: " + l +
                               "   •   Absent: " + ab + "   •   Excused: " + ex +
                               "   •   Rate: " + Math.Round(rate).ToString("0") + "%";
            }
        }

        private void dgvLog_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null || e.Value == DBNull.Value) return;
            if (dgvLog.Columns[e.ColumnIndex].Name != "Status") return;

            switch (e.Value.ToString())
            {
                case "Present": e.CellStyle.ForeColor = AppTheme.ButtonUpdate; break;
                case "Late": e.CellStyle.ForeColor = Color.FromArgb(217, 119, 6); break;
                case "Absent": e.CellStyle.ForeColor = AppTheme.ButtonDelete; break;
                case "Excused": e.CellStyle.ForeColor = AppTheme.Accent; break;
            }
            e.CellStyle.Font = AppTheme.FontBold;
        }
    }
}
