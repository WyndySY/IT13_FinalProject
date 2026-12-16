using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SUBAY.DataAccess;
using SUBAY.Helpers;

namespace SUBAY.Forms_Core
{
    public partial class ucDashboard : UserControl
    {
        public ucDashboard()
        {
            InitializeComponent();
        }

        private void ucDashboard_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = string.IsNullOrWhiteSpace(CurrentUser.FullName)
                ? "Welcome back!"
                : "Welcome back, " + CurrentUser.FullName + "!";

            lblDate.Text = DateTime.Now.ToString("ddd, MMM d, yyyy");
            StyleDatePill();

            if (CurrentUser.IsStudent)
            {
                lblStudentsTitle.Text = "Enrolled Subjects";
                lblInstructorsTitle.Text = "Total Units";
                lblProgramsTitle.Text = "Attendance Rate";
                lblEnrolledTitle.Text = "Current Average";

                StyleKpiCard(
                    pnlCardStudents, pnlStudentsAccent, "subjects",
                    Color.FromArgb(37, 99, 235), Color.FromArgb(219, 234, 254),
                    "Active term");
                StyleKpiCard(
                    pnlCardInstructors, pnlInstructorsAccent, "schedules",
                    Color.FromArgb(22, 163, 74), Color.FromArgb(220, 252, 231),
                    "Current term load");
                StyleKpiCard(
                    pnlCardPrograms, pnlProgramsAccent, "attendance",
                    Color.FromArgb(217, 119, 6), Color.FromArgb(254, 243, 199),
                    "Present + Late");
                StyleKpiCard(
                    pnlCardEnrolled, pnlEnrolledAccent, "grades",
                    Color.FromArgb(147, 51, 234), Color.FromArgb(243, 232, 255),
                    "Weighted GWA");
            }
            else if (CurrentUser.IsInstructor)
            {
                lblStudentsTitle.Text = "Handled Subjects";
                lblInstructorsTitle.Text = "My Students";
                lblProgramsTitle.Text = "Sections Handled";
                lblEnrolledTitle.Text = "Classes Today";

                StyleKpiCard(
                    pnlCardStudents, pnlStudentsAccent, "subjects",
                    Color.FromArgb(37, 99, 235), Color.FromArgb(219, 234, 254),
                    "Active term");
                StyleKpiCard(
                    pnlCardInstructors, pnlInstructorsAccent, "students",
                    Color.FromArgb(22, 163, 74), Color.FromArgb(220, 252, 231),
                    "Enrolled in my classes");
                StyleKpiCard(
                    pnlCardPrograms, pnlProgramsAccent, "sections",
                    Color.FromArgb(217, 119, 6), Color.FromArgb(254, 243, 199),
                    "Blocks I teach");
                StyleKpiCard(
                    pnlCardEnrolled, pnlEnrolledAccent, "schedules",
                    Color.FromArgb(147, 51, 234), Color.FromArgb(243, 232, 255),
                    DateTime.Now.DayOfWeek.ToString());
            }
            else
            {
                StyleKpiCard(
                    pnlCardStudents, pnlStudentsAccent, "students",
                    Color.FromArgb(37, 99, 235), Color.FromArgb(219, 234, 254),
                    "Registered profiles");
                StyleKpiCard(
                    pnlCardInstructors, pnlInstructorsAccent, "instructors",
                    Color.FromArgb(22, 163, 74), Color.FromArgb(220, 252, 231),
                    "Active faculty");
                StyleKpiCard(
                    pnlCardPrograms, pnlProgramsAccent, "programs",
                    Color.FromArgb(217, 119, 6), Color.FromArgb(254, 243, 199),
                    "Academic programs");
                StyleKpiCard(
                    pnlCardEnrolled, pnlEnrolledAccent, "enrolled",
                    Color.FromArgb(147, 51, 234), Color.FromArgb(243, 232, 255),
                    "Current semester");
            }

            AppTheme.StyleCard(pnlRecent);
            pnlRecent.Paint += (s, ev) =>
            {
                int y = lblRecentTitle.Bottom + 6;
                using (Pen div = new Pen(AppTheme.CardBorder, 1F))
                {
                    ev.Graphics.DrawLine(div, 16, y, pnlRecent.ClientSize.Width - 16, y);
                }
            };

            AppTheme.StyleGrid(dgvRecent);
            if (CurrentUser.IsStudent)
                LoadStudentDashboard();
            else if (CurrentUser.IsInstructor)
                LoadInstructorDashboard();
            else
                LoadDashboardData();
        }

        private void StyleDatePill()
        {
            AppTheme.EnableDoubleBuffer(lblDate);
            lblDate.BackColor = Color.White;
            lblDate.ForeColor = AppTheme.TextMuted;
            lblDate.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                SmoothingMode prev = g.SmoothingMode;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle r = new Rectangle(0, 0, lblDate.Width - 1, lblDate.Height - 1);
                using (GraphicsPath path = AppTheme.CreateRoundedPath(r, 8))
                using (Pen pen = new Pen(AppTheme.CardBorder, 1F))
                {
                    g.DrawPath(pen, path);
                }
                g.SmoothingMode = prev;
            };
        }

        private static void StyleKpiCard(
            Panel card,
            Panel oldAccent,
            string iconKey,
            Color accentColor,
            Color iconBgColor,
            string caption)
        {
            if (oldAccent != null)
                oldAccent.Visible = false;

            AppTheme.StyleCard(card);
            card.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                SmoothingMode prev = g.SmoothingMode;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                Rectangle bar = new Rectangle(8, 16, 4, card.Height - 32);
                using (GraphicsPath barPath = AppTheme.CreateRoundedPath(bar, 2))
                using (SolidBrush barBrush = new SolidBrush(accentColor))
                {
                    g.FillPath(barBrush, barPath);
                }

                Rectangle badge = new Rectangle(card.Width - 54, 16, 38, 38);
                using (GraphicsPath badgePath = AppTheme.CreateRoundedPath(badge, 10))
                using (SolidBrush badgeBrush = new SolidBrush(iconBgColor))
                {
                    g.FillPath(badgeBrush, badgePath);
                }
                BrandAssets.DrawNavIcon(
                    g,
                    iconKey,
                    new Rectangle(badge.X + 10, badge.Y + 10, 18, 18),
                    accentColor);

                using (Font capFont = new Font("Segoe UI", 8.5F))
                {
                    TextRenderer.DrawText(
                        g,
                        caption,
                        capFont,
                        new Point(22, card.Height - 28),
                        AppTheme.TextMuted);
                }

                g.SmoothingMode = prev;
            };
        }

        private static string ScalarCount(string query, SqlParameter[] parameters = null)
        {
            object val = DatabaseHelper.ExecuteScalar(query, parameters);
            if (val == null || val == DBNull.Value)
                return "0";
            return Convert.ToInt32(val).ToString();
        }

        private void ShowTermBadge()
        {
            lblRecentBadge.AutoSize = true;
            lblRecentBadge.Padding = new Padding(10, 4, 10, 4);
            lblRecentBadge.Text = ActiveTerm.Label;
            lblRecentBadge.BackColor = Color.FromArgb(219, 234, 254);
            lblRecentBadge.ForeColor = Color.FromArgb(29, 78, 216);
            lblRecentBadge.Location = new Point(pnlRecent.ClientSize.Width - lblRecentBadge.Width - 16, 18);
            lblRecentBadge.BringToFront();
        }

        private void LoadDashboardData()
        {
            string sy = ActiveTerm.SchoolYear;
            string sem = ActiveTerm.Semester;

            ShowTermBadge();

            lblStudentsValue.Text = ScalarCount("SELECT COUNT(*) FROM Students");
            lblInstructorsValue.Text = ScalarCount("SELECT COUNT(*) FROM Instructors WHERE Status = 'Active'");
            lblProgramsValue.Text = ScalarCount("SELECT COUNT(*) FROM Programs WHERE Status = 'Active'");
            lblEnrolledValue.Text = ScalarCount(
                "SELECT COUNT(*) FROM Enrollments WHERE SchoolYear = @SY AND Semester = @Sem AND EnrollmentStatus = 'Enrolled'",
                new[]
                {
                    new SqlParameter("@SY", sy),
                    new SqlParameter("@Sem", sem)
                });

            string query =
                "SELECT TOP 10 " +
                "       s.StudentNo AS [Student No], " +
                "       s.LastName + ', ' + s.FirstName AS [Full Name], " +
                "       p.ProgramCode AS [Program], " +
                "       CAST(s.YearLevel AS VARCHAR(1)) + " +
                "       CASE s.YearLevel WHEN 1 THEN 'st' WHEN 2 THEN 'nd' WHEN 3 THEN 'rd' ELSE 'th' END + ' Year' AS [Year Level], " +
                "       s.AcademicStatus AS [Status], " +
                "       CONVERT(VARCHAR(12), s.DateRegistered, 107) AS [Date Registered] " +
                "FROM Students s " +
                "INNER JOIN Programs p ON s.ProgramID = p.ProgramID " +
                "ORDER BY s.DateRegistered DESC, s.StudentID DESC";

            dgvRecent.DataSource = DatabaseHelper.ExecuteQuery(query);

            if (dgvRecent.Columns.Contains("Student No"))
            {
                dgvRecent.Columns["Student No"].FillWeight = 85;
                dgvRecent.Columns["Full Name"].FillWeight = 135;
                dgvRecent.Columns["Program"].FillWeight = 70;
                dgvRecent.Columns["Year Level"].FillWeight = 75;
                dgvRecent.Columns["Status"].FillWeight = 75;
                dgvRecent.Columns["Date Registered"].FillWeight = 95;
            }

            LoadInstructorList(sy, sem);
        }

        private void LoadInstructorList(string sy, string sem)
        {
            pnlInstWrap.Visible = true;
            AppTheme.StyleCard(pnlInstList);
            pnlInstList.Paint += (s, ev) =>
            {
                int y = lblInstListTitle.Bottom + 6;
                using (Pen div = new Pen(AppTheme.CardBorder, 1F))
                    ev.Graphics.DrawLine(div, 16, y, pnlInstList.ClientSize.Width - 16, y);
            };
            AppTheme.StyleGrid(dgvInstList);
            dgvInstList.DataBindingComplete += (s, ev) => dgvInstList.ClearSelection();

            pnlRecentWrap.Resize += (s, ev) => SizeInstructorCard();
            SizeInstructorCard();

            dgvInstList.DataSource = DatabaseHelper.ExecuteQuery(
                "SELECT i.EmployeeNo AS [Employee No], " +
                "       i.LastName + ', ' + i.FirstName AS [Full Name], " +
                "       i.Department, " +
                "       (SELECT COUNT(*) FROM ClassSchedules cs " +
                "          INNER JOIN Sections sec ON cs.SectionID = sec.SectionID " +
                "          WHERE cs.InstructorID = i.InstructorID AND sec.SchoolYear = @SY AND sec.Semester = @Sem) AS [Classes This Term], " +
                "       (SELECT COUNT(DISTINCT e.StudentID) FROM ClassSchedules cs " +
                "          INNER JOIN Sections sec         ON cs.SectionID = sec.SectionID " +
                "          INNER JOIN EnrollmentDetails ed ON ed.ScheduleID = cs.ScheduleID " +
                "          INNER JOIN Enrollments e        ON ed.EnrollmentID = e.EnrollmentID " +
                "          WHERE cs.InstructorID = i.InstructorID AND sec.SchoolYear = @SY AND sec.Semester = @Sem " +
                "            AND e.EnrollmentStatus = 'Enrolled') AS [Students], " +
                "       i.Status " +
                "FROM Instructors i " +
                "ORDER BY CASE WHEN i.Status = 'Active' THEN 0 ELSE 1 END, i.LastName, i.FirstName",
                new[]
                {
                    new SqlParameter("@SY", sy),
                    new SqlParameter("@Sem", sem)
                });

            foreach (string col in new[] { "Classes This Term", "Students" })
                if (dgvInstList.Columns.Contains(col))
                    dgvInstList.Columns[col].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void SizeInstructorCard()
        {
            pnlInstWrap.Height = Math.Max(AppTheme.ScaleForScreen(this, 220), (int)(pnlRecentWrap.ClientSize.Height * 0.45));
        }

        private void LoadInstructorDashboard()
        {
            ShowTermBadge();
            lblRecentTitle.Text = "My Handled Classes";

            if (!CurrentUser.InstructorID.HasValue)
            {
                lblSubtitle.Text = "Your account is not linked to an Instructor profile yet. Contact the Administrator.";
                lblStudentsValue.Text = "0";
                lblInstructorsValue.Text = "0";
                lblProgramsValue.Text = "0";
                lblEnrolledValue.Text = "0";
                dgvRecent.DataSource = null;
                return;
            }

            lblSubtitle.Text = "Here are the classes you are handling this term.";

            SqlParameter[] Params()
            {
                return new[]
                {
                    new SqlParameter("@InstructorID", CurrentUser.InstructorID.Value),
                    new SqlParameter("@SY", ActiveTerm.SchoolYear),
                    new SqlParameter("@Sem", ActiveTerm.Semester)
                };
            }

            const string myClasses =
                "FROM ClassSchedules cs " +
                "INNER JOIN Sections sec ON cs.SectionID = sec.SectionID " +
                "WHERE cs.InstructorID = @InstructorID AND sec.SchoolYear = @SY AND sec.Semester = @Sem ";

            lblStudentsValue.Text = ScalarCount("SELECT COUNT(DISTINCT cs.SubjectID) " + myClasses, Params());
            lblProgramsValue.Text = ScalarCount("SELECT COUNT(DISTINCT cs.SectionID) " + myClasses, Params());
            lblInstructorsValue.Text = ScalarCount(
                "SELECT COUNT(DISTINCT e.StudentID) " +
                "FROM ClassSchedules cs " +
                "INNER JOIN Sections sec         ON cs.SectionID = sec.SectionID " +
                "INNER JOIN EnrollmentDetails ed ON ed.ScheduleID = cs.ScheduleID " +
                "INNER JOIN Enrollments e        ON ed.EnrollmentID = e.EnrollmentID " +
                "WHERE cs.InstructorID = @InstructorID AND sec.SchoolYear = @SY AND sec.Semester = @Sem " +
                "  AND e.EnrollmentStatus = 'Enrolled'", Params());

            SqlParameter[] todayParams = Params();
            Array.Resize(ref todayParams, todayParams.Length + 1);
            todayParams[todayParams.Length - 1] = new SqlParameter("@Today", DateTime.Now.DayOfWeek.ToString());
            lblEnrolledValue.Text = ScalarCount("SELECT COUNT(*) " + myClasses + "AND cs.DayOfWeek = @Today", todayParams);

            string query =
                "SELECT cs.ScheduleID, " +
                "       sub.SubjectCode AS [Code], " +
                "       sub.SubjectTitle AS [Subject Title], " +
                "       p.ProgramCode + ' ' + sec.SectionName AS [Section], " +
                "       cs.DayOfWeek AS [Day], " +
                "       FORMAT(CAST(cs.TimeStart AS DATETIME), 'hh:mm tt') + ' - ' + " +
                "       FORMAT(CAST(cs.TimeEnd AS DATETIME), 'hh:mm tt') AS [Time], " +
                "       cs.Room, " +
                "       (SELECT COUNT(DISTINCT e.StudentID) " +
                "          FROM EnrollmentDetails ed " +
                "          INNER JOIN Enrollments e ON ed.EnrollmentID = e.EnrollmentID " +
                "          WHERE ed.ScheduleID = cs.ScheduleID AND e.EnrollmentStatus = 'Enrolled') AS [Enrolled Students] " +
                "FROM ClassSchedules cs " +
                "INNER JOIN Sections sec ON cs.SectionID = sec.SectionID " +
                "INNER JOIN Programs p   ON sec.ProgramID = p.ProgramID " +
                "INNER JOIN Subjects sub ON cs.SubjectID = sub.SubjectID " +
                "WHERE cs.InstructorID = @InstructorID AND sec.SchoolYear = @SY AND sec.Semester = @Sem " +
                "ORDER BY sub.SubjectCode, " +
                "         CASE cs.DayOfWeek WHEN 'Monday' THEN 1 WHEN 'Tuesday' THEN 2 WHEN 'Wednesday' THEN 3 " +
                "                           WHEN 'Thursday' THEN 4 WHEN 'Friday' THEN 5 WHEN 'Saturday' THEN 6 ELSE 7 END, " +
                "         cs.TimeStart";

            dgvRecent.DataSource = DatabaseHelper.ExecuteQuery(query, Params());
            if (dgvRecent.Columns.Contains("Enrolled Students"))
                dgvRecent.Columns["Enrolled Students"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            if (dgvRecent.Columns.Contains("ScheduleID"))
                dgvRecent.Columns["ScheduleID"].Visible = false;

            lblRecentTitle.Text = "My Handled Classes  (click a subject to open its class list)";
            dgvRecent.CellFormatting += InstructorGrid_CellFormatting;
            dgvRecent.CellMouseMove += InstructorGrid_CellMouseMove;
            dgvRecent.CellClick += InstructorGrid_CellClick;
        }

        private Font linkFont;

        private bool IsSubjectCell(int columnIndex, int rowIndex)
        {
            if (rowIndex < 0 || columnIndex < 0) return false;
            string name = dgvRecent.Columns[columnIndex].Name;
            return name == "Code" || name == "Subject Title";
        }

        private void InstructorGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (!IsSubjectCell(e.ColumnIndex, e.RowIndex)) return;
            e.CellStyle.ForeColor = AppTheme.Accent;
            e.CellStyle.SelectionForeColor = AppTheme.Accent;
            if (linkFont == null)
                linkFont = new Font(dgvRecent.DefaultCellStyle.Font, FontStyle.Underline);
            e.CellStyle.Font = linkFont;
        }

        private void InstructorGrid_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            dgvRecent.Cursor = IsSubjectCell(e.ColumnIndex, e.RowIndex) ? Cursors.Hand : Cursors.Default;
        }

        private void InstructorGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!IsSubjectCell(e.ColumnIndex, e.RowIndex)) return;
            int scheduleId = Convert.ToInt32(dgvRecent.Rows[e.RowIndex].Cells["ScheduleID"].Value);
            using (frmClassList dlg = new frmClassList(scheduleId))
                dlg.ShowDialog(FindForm());
        }

        private void LoadStudentDashboard()
        {
            string sy = ActiveTerm.SchoolYear;
            string sem = ActiveTerm.Semester;

            ShowTermBadge();
            lblRecentTitle.Text = "My Current Term Classes";

            if (!CurrentUser.StudentID.HasValue)
            {
                lblSubtitle.Text = "Your account is not linked to a Student profile yet. Contact the Registrar.";
                lblStudentsValue.Text = "0";
                lblInstructorsValue.Text = "0.0";
                lblProgramsValue.Text = "-";
                lblEnrolledValue.Text = "-";
                dgvRecent.DataSource = null;
                return;
            }

            int studentId = CurrentUser.StudentID.Value;
            DataTable profile = DatabaseHelper.ExecuteQuery(
                "SELECT s.StudentNo, p.ProgramCode, s.YearLevel, s.AcademicStatus " +
                "FROM Students s INNER JOIN Programs p ON s.ProgramID = p.ProgramID " +
                "WHERE s.StudentID = @StudentID",
                new[] { new SqlParameter("@StudentID", studentId) });

            if (profile.Rows.Count > 0)
            {
                DataRow r = profile.Rows[0];
                lblSubtitle.Text = "Student No: " + r["StudentNo"] +
                                   "   •   " + r["ProgramCode"] +
                                   " (Year " + r["YearLevel"] + ")" +
                                   "   •   " + r["AcademicStatus"];
            }

            string classesQuery =
                "SELECT DISTINCT e.SchoolYear AS [S.Y.], " +
                "       e.Semester, " +
                "       cp.ProgramCode + ' ' + sec.SectionName AS [Block / Section], " +
                "       sub.SubjectCode AS [Subject Code], " +
                "       sub.SubjectTitle AS [Subject Title], " +
                "       sub.Units, " +
                "       i.LastName + ', ' + i.FirstName AS [Instructor], " +
                "       e.EnrollmentStatus AS [Status] " +
                "FROM Enrollments e " +
                "INNER JOIN EnrollmentDetails ed ON e.EnrollmentID = ed.EnrollmentID " +
                "INNER JOIN ClassSchedules cs    ON ed.ScheduleID = cs.ScheduleID " +
                "INNER JOIN Sections sec         ON cs.SectionID = sec.SectionID " +
                "INNER JOIN Programs cp          ON sec.ProgramID = cp.ProgramID " +
                "INNER JOIN Subjects sub         ON cs.SubjectID = sub.SubjectID " +
                "INNER JOIN Instructors i        ON cs.InstructorID = i.InstructorID " +
                "WHERE e.StudentID = @StudentID AND e.SchoolYear = @SY AND e.Semester = @Sem " +
                "ORDER BY [Subject Code]";

            DataTable classes = DatabaseHelper.ExecuteQuery(classesQuery, new[]
            {
                new SqlParameter("@StudentID", studentId),
                new SqlParameter("@SY", sy),
                new SqlParameter("@Sem", sem)
            });

            dgvRecent.DataSource = classes;

            DataTable loadStats = DatabaseHelper.ExecuteQuery(
                "SELECT COUNT(DISTINCT sub.SubjectID) AS SubjCount, ISNULL(SUM(DISTINCT_UNITS.Units), 0) AS TotalUnits " +
                "FROM ( " +
                "    SELECT DISTINCT sub.SubjectID, sub.Units " +
                "    FROM Enrollments e " +
                "    INNER JOIN EnrollmentDetails ed ON e.EnrollmentID = ed.EnrollmentID " +
                "    INNER JOIN ClassSchedules cs    ON ed.ScheduleID = cs.ScheduleID " +
                "    INNER JOIN Subjects sub         ON cs.SubjectID = sub.SubjectID " +
                "    WHERE e.StudentID = @StudentID AND e.SchoolYear = @SY AND e.Semester = @Sem " +
                ") DISTINCT_UNITS " +
                "LEFT JOIN Subjects sub ON sub.SubjectID = DISTINCT_UNITS.SubjectID",
                new[]
                {
                    new SqlParameter("@StudentID", studentId),
                    new SqlParameter("@SY", sy),
                    new SqlParameter("@Sem", sem)
                });

            if (loadStats.Rows.Count > 0)
            {
                lblStudentsValue.Text = loadStats.Rows[0]["SubjCount"].ToString();
                lblInstructorsValue.Text = Convert.ToDecimal(loadStats.Rows[0]["TotalUnits"]).ToString("0.0");
            }

            DataTable attStats = DatabaseHelper.ExecuteQuery(
                "SELECT COUNT(*) AS Total, " +
                "       SUM(CASE WHEN a.Status IN ('Present','Late') THEN 1 ELSE 0 END) AS Attended " +
                "FROM Attendance a " +
                "INNER JOIN EnrollmentDetails ed ON a.DetailID = ed.DetailID " +
                "INNER JOIN Enrollments e        ON ed.EnrollmentID = e.EnrollmentID " +
                "WHERE e.StudentID = @StudentID AND e.SchoolYear = @SY AND e.Semester = @Sem",
                new[]
                {
                    new SqlParameter("@StudentID", studentId),
                    new SqlParameter("@SY", sy),
                    new SqlParameter("@Sem", sem)
                });

            if (attStats.Rows.Count > 0 && Convert.ToInt32(attStats.Rows[0]["Total"]) > 0)
            {
                int total = Convert.ToInt32(attStats.Rows[0]["Total"]);
                int attended = Convert.ToInt32(attStats.Rows[0]["Attended"]);
                lblProgramsValue.Text = Math.Round(100.0 * attended / total).ToString("0") + "%";
            }
            else
            {
                lblProgramsValue.Text = "-";
            }

            DataTable gradeStats = DatabaseHelper.ExecuteQuery(
                "SELECT g.FinalGrade, sub.Units " +
                "FROM Grades g " +
                "INNER JOIN EnrollmentDetails ed ON g.DetailID = ed.DetailID " +
                "INNER JOIN Enrollments e        ON ed.EnrollmentID = e.EnrollmentID " +
                "INNER JOIN ClassSchedules cs    ON ed.ScheduleID = cs.ScheduleID " +
                "INNER JOIN Subjects sub         ON cs.SubjectID = sub.SubjectID " +
                "WHERE e.StudentID = @StudentID AND e.SchoolYear = @SY AND e.Semester = @Sem " +
                "  AND g.FinalGrade IS NOT NULL",
                new[]
                {
                    new SqlParameter("@StudentID", studentId),
                    new SqlParameter("@SY", sy),
                    new SqlParameter("@Sem", sem)
                });

            decimal weighted = 0, gradedUnits = 0;
            foreach (DataRow row in gradeStats.Rows)
            {
                decimal u = Convert.ToDecimal(row["Units"]);
                weighted += Convert.ToDecimal(row["FinalGrade"]) * u;
                gradedUnits += u;
            }
            lblEnrolledValue.Text = gradedUnits == 0 ? "-" : (weighted / gradedUnits).ToString("0.00");
        }
    }
}
