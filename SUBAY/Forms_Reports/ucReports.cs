using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using CrystalDecisions.Windows.Forms;
using SUBAY.DataAccess;
using SUBAY.Helpers;

namespace SUBAY.Forms_Reports
{
    public partial class ucReports : UserControl
    {
        private ReportDocument currentReport;
        private CrystalReportViewer crvReport;
        private string reportTitle = "";

        public ucReports()
        {
            InitializeComponent();
        }

        private void ucReports_Load(object sender, EventArgs e)
        {
            AppTheme.StyleCard(pnlOptions);
            AppTheme.StyleCard(pnlPreview);
            AppTheme.StyleButton(btnGenerate, AppTheme.Accent, AppTheme.AccentHover);
            AppTheme.StyleButton(btnPrint, Color.White, Color.FromArgb(241, 245, 249), isSecondary: true);

            pnlOptions.Paint += (s, ev) =>
            {
                int y = lblTitle.Bottom + 10;
                using (Pen div = new Pen(AppTheme.CardBorder, 1F))
                    ev.Graphics.DrawLine(div, 18, y, pnlOptions.ClientSize.Width - 18, y);
            };

            if (!DesignMode)
            {
                crvReport = new CrystalReportViewer
                {
                    Dock = DockStyle.Fill,
                    ToolPanelView = ToolPanelViewType.None,
                    ShowGroupTreeButton = false,
                    ShowParameterPanelButton = false,
                    ShowRefreshButton = false,
                    ShowLogo = false,
                    Visible = false
                };
                pnlPreview.Controls.Add(crvReport);
                crvReport.BringToFront();
            }

            AppTheme.StyleGrid(dgvReport);
            ApplyRoleVisibility();
            LoadParamChoices();
            ClearReport();
            Disposed += (s, ev) =>
            {
                if (currentReport != null)
                {
                    currentReport.Close();
                    currentReport.Dispose();
                    currentReport = null;
                }
            };
        }

        private void ApplyRoleVisibility()
        {
            if (CurrentUser.IsInstructor)
            {
                RadioButton[] adminOnly = { rbCOR, rbGrades, rbRoster, rbSchedule, rbSummary, rbTranscript };
                foreach (RadioButton rb in adminOnly)
                    rb.Visible = false;

                int lastRowTop = rbTranscript.Top;
                int shift = rbTranscript.Top - rbSchedule.Top;
                foreach (Control c in pnlOptions.Controls)
                    if (c.Top > lastRowTop)
                        c.Top -= shift;

                rbTeachingLoad.Text = "My Teaching Load";
                rbClassList.Text = "Class List (per Subject)";
                rbClassGrades.Text = "Class Grade Sheet (per Subject)";
                rbClassAttendance.Text = "Attendance Report (per Subject)";
                rbClassAttendance.Top = rbSchedule.Top;
                rbClassGrades.Top = rbRoster.Top;
                rbClassList.Top = rbGrades.Top;
                rbTeachingLoad.Top = rbCOR.Top;

                rbClassList.Visible = true;
                rbClassGrades.Visible = true;
                rbClassAttendance.Visible = true;
                rbTeachingLoad.Checked = true;
            }
            else
            {
                int row = rbGrades.Top - rbCOR.Top;
                int lastRowTop = rbTranscript.Top;
                foreach (Control c in pnlOptions.Controls)
                    if (c.Top > lastRowTop)
                        c.Top += row * 2;

                rbClassGrades.Text = "Class Grade Sheet (per Subject)";
                rbClassAttendance.Text = "Attendance Report (per Subject)";
                rbClassGrades.Top = rbTranscript.Top + row;
                rbClassAttendance.Top = rbTranscript.Top + row * 2;
                rbClassGrades.Visible = true;
                rbClassAttendance.Visible = true;
            }
        }

        private void ReportType_CheckedChanged(object sender, EventArgs e)
        {
            if (!((RadioButton)sender).Checked) return;
            LoadParamChoices();
            ClearReport();
        }

        private void LoadParamChoices()
        {
            DataTable choices;

            if (rbClassList.Checked || rbClassGrades.Checked || rbClassAttendance.Checked)
            {
                lblParam.Text = CurrentUser.IsInstructor ? "2. Choose your class" : "2. Choose a class";
                int instId = CurrentUser.IsInstructor ? (CurrentUser.InstructorID ?? -1) : 0;
                choices = DatabaseHelper.ExecuteQuery(
                    "SELECT cs.ScheduleID AS ID, " +
                    "       sub.SubjectCode + ' - ' + p.ProgramCode + ' ' + sec.SectionName + ' (' + cs.DayOfWeek + ' ' + " +
                    "       FORMAT(CAST(cs.TimeStart AS DATETIME), 'hh:mm tt') + ', ' + sec.SchoolYear + ' ' + sec.Semester + ')' + " +
                    "       CASE WHEN @InstID = 0 THEN ' - ' + i.LastName ELSE '' END AS Display " +
                    "FROM ClassSchedules cs " +
                    "INNER JOIN Sections sec ON cs.SectionID = sec.SectionID " +
                    "INNER JOIN Programs p   ON sec.ProgramID = p.ProgramID " +
                    "INNER JOIN Subjects sub ON cs.SubjectID = sub.SubjectID " +
                    "INNER JOIN Instructors i ON cs.InstructorID = i.InstructorID " +
                    "WHERE (@InstID = 0 OR cs.InstructorID = @InstID) " +
                    "ORDER BY sec.SchoolYear DESC, sec.Semester, sub.SubjectCode, cs.TimeStart",
                    new[] { new SqlParameter("@InstID", instId) });
            }
            else if (rbCOR.Checked || rbGrades.Checked)
            {
                lblParam.Text = "2. Choose a student (enrollment)";
                choices = DatabaseHelper.ExecuteQuery(
                    "SELECT e.EnrollmentID AS ID, " +
                    "       s.StudentNo + ' - ' + s.LastName + ', ' + s.FirstName + " +
                    "       ' (' + e.SchoolYear + ', ' + e.Semester + ')' AS Display " +
                    "FROM Enrollments e INNER JOIN Students s ON e.StudentID = s.StudentID " +
                    "ORDER BY e.SchoolYear DESC, e.Semester DESC, s.LastName, s.FirstName");
            }
            else if (rbRoster.Checked || rbSchedule.Checked)
            {
                lblParam.Text = "2. Choose a section";
                int instFilter = CurrentUser.IsInstructor && CurrentUser.InstructorID.HasValue
                    ? CurrentUser.InstructorID.Value : 0;

                choices = DatabaseHelper.ExecuteQuery(
                    "SELECT DISTINCT sec.SectionID AS ID, " +
                    "       p.ProgramCode + ' ' + sec.SectionName + ' (' + sec.SchoolYear + ', ' + sec.Semester + ')' AS Display " +
                    "FROM Sections sec " +
                    "INNER JOIN Programs p ON sec.ProgramID = p.ProgramID " +
                    "WHERE (@InstID = 0 OR EXISTS (SELECT 1 FROM ClassSchedules cs WHERE cs.SectionID = sec.SectionID AND cs.InstructorID = @InstID)) " +
                    "ORDER BY Display DESC",
                    new[] { new SqlParameter("@InstID", instFilter) });
            }
            else if (rbTranscript.Checked)
            {
                lblParam.Text = "2. Choose a student";
                choices = DatabaseHelper.ExecuteQuery(
                    "SELECT s.StudentID AS ID, " +
                    "       s.StudentNo + ' - ' + s.LastName + ', ' + s.FirstName AS Display " +
                    "FROM Students s " +
                    "WHERE EXISTS (SELECT 1 FROM Enrollments e WHERE e.StudentID = s.StudentID) " +
                    "ORDER BY s.LastName, s.FirstName");
            }
            else if (rbTeachingLoad.Checked)
            {
                lblParam.Text = "2. Choose an instructor";
                int instFilter = CurrentUser.IsInstructor && CurrentUser.InstructorID.HasValue
                    ? CurrentUser.InstructorID.Value : 0;

                choices = DatabaseHelper.ExecuteQuery(
                    "SELECT InstructorID AS ID, " +
                    "       EmployeeNo + ' - ' + LastName + ', ' + FirstName + ' (' + Department + ')' AS Display " +
                    "FROM Instructors " +
                    "WHERE @InstID = 0 OR InstructorID = @InstID " +
                    "ORDER BY LastName, FirstName",
                    new[] { new SqlParameter("@InstID", instFilter) });
            }
            else
            {
                lblParam.Text = "2. Choose a term";
                choices = DatabaseHelper.ExecuteQuery(
                    "SELECT SchoolYear + '|' + Semester AS ID, SchoolYear + ', ' + Semester AS Display " +
                    "FROM Sections GROUP BY SchoolYear, Semester " +
                    "ORDER BY SchoolYear DESC, Semester");
            }

            cboParam.DisplayMember = "Display";
            cboParam.ValueMember = "ID";
            cboParam.DataSource = choices;
            cboParam.SelectedIndex = choices.Rows.Count > 0 ? 0 : -1;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (cboParam.SelectedValue == null || cboParam.SelectedValue is DataRowView)
            {
                MessageBox.Show("There is nothing to choose from yet.",
                    "SUBAY - Reports", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            object value = cboParam.SelectedValue;

            try
            {
                if (rbClassList.Checked) BuildClassList(Convert.ToInt32(value));
                else if (rbClassGrades.Checked) BuildClassGrades(Convert.ToInt32(value));
                else if (rbClassAttendance.Checked) BuildClassAttendance(Convert.ToInt32(value));
                else if (rbCOR.Checked) BuildCOR(Convert.ToInt32(value));
                else if (rbGrades.Checked) BuildGradeReport(Convert.ToInt32(value));
                else if (rbRoster.Checked) BuildRoster(Convert.ToInt32(value));
                else if (rbSchedule.Checked) BuildSchedule(Convert.ToInt32(value));
                else if (rbTeachingLoad.Checked) BuildTeachingLoad(Convert.ToInt32(value));
                else if (rbTranscript.Checked) BuildTranscript(Convert.ToInt32(value));
                else
                {
                    string[] term = value.ToString().Split('|');
                    BuildSummary(term[0], term[1]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not generate Crystal Report.\n\n" + ex.Message,
                    "SUBAY - Report Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public ReportDocument BuildCOR(int enrollmentId)
        {
            reportTitle = "Certificate of Registration";
            List<string> info = AddEnrollmentInfo(enrollmentId);

            DataTable raw = DatabaseHelper.ExecuteQuery(
                "SELECT SubjectCode, SubjectTitle, CAST(Units AS VARCHAR(10)) AS Units, " +
                "       SectionProgramCode + ' ' + SectionName AS Section, DayOfWeek AS Day, " +
                "       FORMAT(CAST(TimeStart AS DATETIME), 'hh:mm tt') + ' - ' + " +
                "       FORMAT(CAST(TimeEnd AS DATETIME), 'hh:mm tt') AS Time, " +
                "       Room, InstructorName AS Instructor " +
                "FROM vw_StudentCOR WHERE EnrollmentID = @ID " +
                "ORDER BY SubjectCode, CASE DayOfWeek WHEN 'Monday' THEN 1 WHEN 'Tuesday' THEN 2 " +
                "         WHEN 'Wednesday' THEN 3 WHEN 'Thursday' THEN 4 WHEN 'Friday' THEN 5 ELSE 6 END, TimeStart",
                new[] { new SqlParameter("@ID", enrollmentId) });

            DataTable rows = NormalizeRows(raw, "Code", "SubjectTitle", "Units", "Section", "Day", "Time", "Room", "Instructor");
            for (int i = 0; i < raw.Rows.Count; i++)
                rows.Rows[i]["Code"] = raw.Rows[i]["SubjectCode"].ToString();

            DataTable totals = DatabaseHelper.ExecuteQuery(
                "SELECT COUNT(*) AS Subjects, ISNULL(SUM(Units), 0) AS Units " +
                "FROM (SELECT DISTINCT SubjectCode, Units FROM vw_StudentCOR WHERE EnrollmentID = @ID) x",
                new[] { new SqlParameter("@ID", enrollmentId) });

            List<string> footer = new List<string>();
            if (totals.Rows.Count > 0)
                footer.Add("Total: " + totals.Rows[0]["Subjects"] + " subject(s),  " +
                           Convert.ToDecimal(totals.Rows[0]["Units"]).ToString("0.0") + " units");
            footer.Add("Registrar's Signature: ______________________________");

            return ShowCrystalReport("rptCOR.rpt", rows, reportTitle, string.Join("\n", info), string.Join("     |     ", footer));
        }

        public ReportDocument BuildGradeReport(int enrollmentId)
        {
            reportTitle = "Student Grade Report";
            List<string> info = AddEnrollmentInfo(enrollmentId);

            DataTable raw = DatabaseHelper.ExecuteQuery(
                "WITH subj AS ( " +
                "  SELECT DISTINCT cs.SubjectID FROM EnrollmentDetails d " +
                "  INNER JOIN ClassSchedules cs ON d.ScheduleID = cs.ScheduleID " +
                "  WHERE d.EnrollmentID = @ID ) " +
                "SELECT sub.SubjectCode, sub.SubjectTitle, sub.Units, " +
                "       g.Prelim, g.Midterm, g.Finals, g.FinalGrade, " +
                "       ISNULL(g.Remarks, 'No grade yet') AS Remarks " +
                "FROM subj INNER JOIN Subjects sub ON sub.SubjectID = subj.SubjectID " +
                "OUTER APPLY (SELECT TOP 1 gr.* FROM Grades gr " +
                "             INNER JOIN EnrollmentDetails d ON gr.DetailID = d.DetailID " +
                "             INNER JOIN ClassSchedules cs ON d.ScheduleID = cs.ScheduleID " +
                "             WHERE d.EnrollmentID = @ID AND cs.SubjectID = subj.SubjectID) g " +
                "ORDER BY sub.SubjectCode",
                new[] { new SqlParameter("@ID", enrollmentId) });

            DataTable rows = CreateSchema("Code", "SubjectTitle", "Units", "Prelim", "Midterm", "Finals", "FinalGrade", "Remarks");
            decimal weighted = 0, gradedUnits = 0, earnedUnits = 0, totalUnits = 0;

            foreach (DataRow r in raw.Rows)
            {
                decimal units = Convert.ToDecimal(r["Units"]);
                totalUnits += units;
                if (r["FinalGrade"] != DBNull.Value)
                {
                    weighted += Convert.ToDecimal(r["FinalGrade"]) * units;
                    gradedUnits += units;
                }
                if (r["Remarks"].ToString() == "Passed") earnedUnits += units;

                rows.Rows.Add(
                    r["SubjectCode"].ToString(),
                    r["SubjectTitle"].ToString(),
                    units.ToString("0.0"),
                    FmtDec(r["Prelim"]),
                    FmtDec(r["Midterm"]),
                    FmtDec(r["Finals"]),
                    FmtDec(r["FinalGrade"]),
                    r["Remarks"].ToString());
            }

            string footer = "General Weighted Average (GWA): " +
                            (gradedUnits == 0 ? "-" : (weighted / gradedUnits).ToString("0.00")) +
                            "      |      Units earned: " + earnedUnits.ToString("0.0") + " of " + totalUnits.ToString("0.0");

            return ShowCrystalReport("rptGradeReport.rpt", rows, reportTitle, string.Join("\n", info), footer);
        }

        public ReportDocument BuildTranscript(int studentId)
        {
            reportTitle = "Transcript of Records";

            DataTable student = DatabaseHelper.ExecuteQuery(
                "SELECT s.StudentNo, s.LastName + ', ' + s.FirstName + ISNULL(' ' + NULLIF(s.MiddleName, ''), '') AS FullName, " +
                "       p.ProgramCode, p.ProgramName, s.YearLevel " +
                "FROM Students s INNER JOIN Programs p ON s.ProgramID = p.ProgramID " +
                "WHERE s.StudentID = @ID",
                new[] { new SqlParameter("@ID", studentId) });

            List<string> info = new List<string>();
            if (student.Rows.Count > 0)
            {
                DataRow s = student.Rows[0];
                info.Add("Student No:  " + s["StudentNo"] + "          Name:  " + s["FullName"]);
                info.Add("Program:  " + s["ProgramCode"] + " - " + s["ProgramName"] +
                         "          Current Year Level:  " + s["YearLevel"]);
            }

            DataTable raw = DatabaseHelper.ExecuteQuery(
                "SELECT e.SchoolYear, e.Semester, sub.SubjectCode, sub.SubjectTitle, sub.Units, " +
                "       g.Prelim, g.Midterm, g.Finals, g.FinalGrade, " +
                "       CASE WHEN e.EnrollmentStatus = 'Dropped' THEN 'Dropped' " +
                "            ELSE ISNULL(g.Remarks, 'No grade yet') END AS Remarks " +
                "FROM Enrollments e " +
                "INNER JOIN EnrollmentDetails d ON e.EnrollmentID = d.EnrollmentID " +
                "INNER JOIN ClassSchedules cs ON d.ScheduleID = cs.ScheduleID " +
                "INNER JOIN Subjects sub ON cs.SubjectID = sub.SubjectID " +
                "LEFT JOIN Grades g ON d.DetailID = g.DetailID " +
                "WHERE e.StudentID = @ID " +
                "ORDER BY e.SchoolYear, " +
                "         CASE e.Semester WHEN '1st Semester' THEN 1 WHEN '2nd Semester' THEN 2 ELSE 3 END, " +
                "         sub.SubjectCode",
                new[] { new SqlParameter("@ID", studentId) });

            DataTable rows = CreateSchema("Code", "SubjectTitle", "Units", "Prelim", "Midterm", "Finals", "FinalGrade", "Remarks");
            HashSet<string> seen = new HashSet<string>();
            HashSet<string> terms = new HashSet<string>();
            decimal weighted = 0, gradedUnits = 0, earnedUnits = 0;

            foreach (DataRow r in raw.Rows)
            {
                string term = r["SchoolYear"] + " " + r["Semester"];
                string key = term + "|" + r["SubjectCode"];
                if (!seen.Add(key)) continue;
                terms.Add(term);

                decimal units = Convert.ToDecimal(r["Units"]);
                string remarks = r["Remarks"].ToString();
                if (r["FinalGrade"] != DBNull.Value && remarks != "Dropped")
                {
                    weighted += Convert.ToDecimal(r["FinalGrade"]) * units;
                    gradedUnits += units;
                }
                if (remarks == "Passed") earnedUnits += units;

                string sy = r["SchoolYear"].ToString();
                if (sy.Length == 9) sy = sy.Substring(0, 5) + sy.Substring(7, 2);
                string shortTerm = sy + " " + r["Semester"].ToString().Replace(" Semester", " Sem");

                rows.Rows.Add(
                    r["SubjectCode"].ToString(),
                    "[" + shortTerm + "] " + r["SubjectTitle"],
                    units.ToString("0.0"),
                    FmtDec(r["Prelim"]),
                    FmtDec(r["Midterm"]),
                    FmtDec(r["Finals"]),
                    FmtDec(r["FinalGrade"]),
                    remarks);
            }

            info.Add("Terms on record:  " + terms.Count + "          Subjects taken:  " + rows.Rows.Count);

            string footer = "Cumulative GWA: " +
                            (gradedUnits == 0 ? "-" : (weighted / gradedUnits).ToString("0.00")) +
                            "      |      Total units earned: " + earnedUnits.ToString("0.0") +
                            "      |      Registrar's Signature: ______________________";

            return ShowCrystalReport("rptGradeReport.rpt", rows, reportTitle, string.Join("\n", info), footer);
        }

        public ReportDocument BuildRoster(int sectionId)
        {
            reportTitle = "Class List";
            List<string> info = new List<string>();
            AddSectionInfo(sectionId, info);

            DataTable raw = DatabaseHelper.ExecuteQuery(
                "SELECT DISTINCT s.StudentNo, " +
                "       s.LastName + ', ' + s.FirstName + ISNULL(' ' + LEFT(NULLIF(s.MiddleName, ''), 1) + '.', '') AS StudentName, " +
                "       s.Gender, CAST(s.YearLevel AS VARCHAR(5)) AS YearLevel, s.ContactNo, " +
                "       e.EnrollmentStatus AS Status, s.LastName, s.FirstName " +
                "FROM EnrollmentDetails d " +
                "INNER JOIN ClassSchedules cs ON d.ScheduleID = cs.ScheduleID " +
                "INNER JOIN Enrollments e ON d.EnrollmentID = e.EnrollmentID " +
                "INNER JOIN Students s ON e.StudentID = s.StudentID " +
                "WHERE cs.SectionID = @ID " +
                "ORDER BY s.LastName, s.FirstName",
                new[] { new SqlParameter("@ID", sectionId) });

            DataTable rows = CreateSchema("RowNo", "StudentNo", "StudentName", "Gender", "YearLevel", "ContactNo", "Status");
            int male = 0, female = 0, enrolled = 0, num = 1;
            foreach (DataRow r in raw.Rows)
            {
                string g = r["Gender"].ToString();
                string st = r["Status"].ToString();
                if (g == "Male") male++;
                else if (g == "Female") female++;
                if (st == "Enrolled") enrolled++;

                rows.Rows.Add(
                    (num++).ToString(),
                    r["StudentNo"].ToString(),
                    r["StudentName"].ToString(),
                    g,
                    r["YearLevel"].ToString(),
                    r["ContactNo"].ToString(),
                    st);
            }

            string footer = "Total: " + rows.Rows.Count + " student(s)   (Male " + male + ", Female " + female +
                            ")      |      Currently enrolled: " + enrolled;

            return ShowCrystalReport("rptClassList.rpt", rows, reportTitle, string.Join("\n", info), footer);
        }

        public ReportDocument BuildSchedule(int sectionId)
        {
            reportTitle = "Section Class Schedule";
            List<string> info = new List<string>();
            DataRow section = AddSectionInfo(sectionId, info);
            if (section == null) return null;

            DataTable raw = DatabaseHelper.ExecuteQuery(
                "SELECT DayOfWeek AS Day, " +
                "       FORMAT(CAST(TimeStart AS DATETIME), 'hh:mm tt') + ' - ' + " +
                "       FORMAT(CAST(TimeEnd AS DATETIME), 'hh:mm tt') AS Time, " +
                "       SubjectCode AS Code, SubjectTitle, CAST(Units AS VARCHAR(10)) AS Units, Room, " +
                "       InstructorName AS Instructor " +
                "FROM vw_ClassSchedules " +
                "WHERE SectionName = @Name AND ProgramCode = @Program AND SchoolYear = @SY AND Semester = @Sem " +
                "ORDER BY CASE DayOfWeek WHEN 'Monday' THEN 1 WHEN 'Tuesday' THEN 2 WHEN 'Wednesday' THEN 3 " +
                "         WHEN 'Thursday' THEN 4 WHEN 'Friday' THEN 5 ELSE 6 END, TimeStart",
                new[]
                {
                    new SqlParameter("@Name", section["SectionName"].ToString()),
                    new SqlParameter("@Program", section["ProgramCode"].ToString()),
                    new SqlParameter("@SY", section["SchoolYear"].ToString()),
                    new SqlParameter("@Sem", section["Semester"].ToString())
                });

            DataTable rows = NormalizeRows(raw, "Day", "Time", "Code", "SubjectTitle", "Units", "Room", "Instructor");
            string footer = "Total: " + rows.Rows.Count + " class meeting(s) per week";

            return ShowCrystalReport("rptClassSchedule.rpt", rows, reportTitle, string.Join("\n", info), footer);
        }

        public ReportDocument BuildTeachingLoad(int instructorId)
        {
            reportTitle = "Instructor Teaching Load";
            List<string> info = new List<string>();

            DataTable inst = DatabaseHelper.ExecuteQuery(
                "SELECT EmployeeNo, FirstName, LastName, Department, ISNULL(Email, '-') AS Email, Status " +
                "FROM Instructors WHERE InstructorID = @ID",
                new[] { new SqlParameter("@ID", instructorId) });
            if (inst.Rows.Count > 0)
            {
                DataRow r = inst.Rows[0];
                info.Add("Instructor:  " + r["LastName"] + ", " + r["FirstName"] + " (" + r["EmployeeNo"] + ")");
                info.Add("Department:  " + r["Department"] + "          Email:  " + r["Email"] + "          Active Term:  " + ActiveTerm.Label);
            }

            DataTable raw = DatabaseHelper.ExecuteQuery(
                "SELECT sub.SubjectID, sub.SubjectCode AS Code, sub.SubjectTitle, sub.Units, " +
                "       p.ProgramCode + ' ' + sec.SectionName AS Section, cs.DayOfWeek AS Day, " +
                "       FORMAT(CAST(cs.TimeStart AS DATETIME), 'hh:mm tt') + ' - ' + " +
                "       FORMAT(CAST(cs.TimeEnd AS DATETIME), 'hh:mm tt') AS Time, " +
                "       cs.Room, sec.SchoolYear + ' ' + sec.Semester AS Term " +
                "FROM ClassSchedules cs " +
                "INNER JOIN Sections sec ON cs.SectionID = sec.SectionID " +
                "INNER JOIN Programs p   ON sec.ProgramID = p.ProgramID " +
                "INNER JOIN Subjects sub ON cs.SubjectID = sub.SubjectID " +
                "WHERE cs.InstructorID = @ID " +
                "ORDER BY sec.SchoolYear DESC, sec.Semester, sub.SubjectCode, " +
                "         CASE cs.DayOfWeek WHEN 'Monday' THEN 1 WHEN 'Tuesday' THEN 2 WHEN 'Wednesday' THEN 3 " +
                "                           WHEN 'Thursday' THEN 4 WHEN 'Friday' THEN 5 ELSE 6 END, cs.TimeStart",
                new[] { new SqlParameter("@ID", instructorId) });

            DataTable rows = CreateSchema("Code", "SubjectTitle", "Units", "Section", "Day", "Time", "Room", "Term");
            Dictionary<int, decimal> distinctSubjects = new Dictionary<int, decimal>();

            foreach (DataRow r in raw.Rows)
            {
                decimal units = Convert.ToDecimal(r["Units"]);
                distinctSubjects[Convert.ToInt32(r["SubjectID"])] = units;
                rows.Rows.Add(
                    r["Code"].ToString(),
                    r["SubjectTitle"].ToString(),
                    units.ToString("0.0"),
                    r["Section"].ToString(),
                    r["Day"].ToString(),
                    r["Time"].ToString(),
                    r["Room"].ToString(),
                    r["Term"].ToString());
            }

            decimal totalUnits = 0;
            foreach (decimal u in distinctSubjects.Values) totalUnits += u;
            string footer = "Total Teaching Load:  " + distinctSubjects.Count + " distinct subject(s),  " +
                            rows.Rows.Count + " class meeting(s),  " + totalUnits.ToString("0.0") + " units";

            return ShowCrystalReport("rptTeachingLoad.rpt", rows, reportTitle, string.Join("\n", info), footer);
        }

        private List<string> AddClassInfo(int scheduleId)
        {
            List<string> info = new List<string>();
            DataTable header = DatabaseHelper.ExecuteQuery(
                "SELECT sub.SubjectCode, sub.SubjectTitle, sub.Units, p.ProgramCode + ' ' + sec.SectionName AS Section, " +
                "       cs.DayOfWeek, FORMAT(CAST(cs.TimeStart AS DATETIME), 'hh:mm tt') + ' - ' + " +
                "       FORMAT(CAST(cs.TimeEnd AS DATETIME), 'hh:mm tt') AS ClassTime, cs.Room, " +
                "       i.LastName + ', ' + i.FirstName AS Instructor, sec.SchoolYear, sec.Semester " +
                "FROM ClassSchedules cs " +
                "INNER JOIN Sections sec    ON cs.SectionID = sec.SectionID " +
                "INNER JOIN Programs p      ON sec.ProgramID = p.ProgramID " +
                "INNER JOIN Subjects sub    ON cs.SubjectID = sub.SubjectID " +
                "INNER JOIN Instructors i   ON cs.InstructorID = i.InstructorID " +
                "WHERE cs.ScheduleID = @ID",
                new[] { new SqlParameter("@ID", scheduleId) });
            if (header.Rows.Count == 0) return info;

            DataRow r = header.Rows[0];
            info.Add("Subject:  " + r["SubjectCode"] + " - " + r["SubjectTitle"] + "  (" + Convert.ToDecimal(r["Units"]).ToString("0.0") + " units)" +
                     "          Section:  " + r["Section"]);
            info.Add("Schedule:  " + r["DayOfWeek"] + "  " + r["ClassTime"] + "          Room:  " + r["Room"] +
                     "          Instructor:  " + r["Instructor"]);
            info.Add("School Year:  " + r["SchoolYear"] + "          Semester:  " + r["Semester"]);
            return info;
        }

        private const string ClassStudentsFrom =
            "FROM EnrollmentDetails d " +
            "INNER JOIN Enrollments e ON d.EnrollmentID = e.EnrollmentID " +
            "INNER JOIN Students s    ON e.StudentID = s.StudentID " +
            "WHERE d.ScheduleID = @ID ";

        private const string StudentNameSql =
            "s.LastName + ', ' + s.FirstName + ISNULL(' ' + LEFT(NULLIF(s.MiddleName, ''), 1) + '.', '')";

        public ReportDocument BuildClassList(int scheduleId)
        {
            reportTitle = "Class List";
            List<string> info = AddClassInfo(scheduleId);

            DataTable raw = DatabaseHelper.ExecuteQuery(
                "SELECT s.StudentNo, " + StudentNameSql + " AS StudentName, s.Gender, " +
                "       CAST(s.YearLevel AS VARCHAR(5)) AS YearLevel, s.ContactNo, e.EnrollmentStatus AS Status " +
                ClassStudentsFrom +
                "ORDER BY s.LastName, s.FirstName",
                new[] { new SqlParameter("@ID", scheduleId) });

            DataTable rows = CreateSchema("RowNo", "StudentNo", "StudentName", "Gender", "YearLevel", "ContactNo", "Status");
            int male = 0, female = 0, enrolled = 0, num = 1;
            foreach (DataRow r in raw.Rows)
            {
                string g = r["Gender"].ToString();
                string st = r["Status"].ToString();
                if (g == "Male") male++;
                else if (g == "Female") female++;
                if (st == "Enrolled") enrolled++;
                rows.Rows.Add((num++).ToString(), r["StudentNo"].ToString(), r["StudentName"].ToString(),
                    g, r["YearLevel"].ToString(), r["ContactNo"].ToString(), st);
            }

            string footer = "Total: " + rows.Rows.Count + " student(s)   (Male " + male + ", Female " + female +
                            ")      |      Currently enrolled: " + enrolled;

            return ShowCrystalReport("rptClassList.rpt", rows, reportTitle, string.Join("\n", info), footer);
        }

        public ReportDocument BuildClassGrades(int scheduleId)
        {
            reportTitle = "Class Grade Sheet";
            List<string> info = AddClassInfo(scheduleId);

            DataTable raw = DatabaseHelper.ExecuteQuery(
                "SELECT s.StudentNo, " + StudentNameSql + " AS StudentName, s.YearLevel, " +
                "       g.Prelim, g.Midterm, g.Finals, g.FinalGrade, ISNULL(g.Remarks, 'No grade yet') AS Remarks " +
                "FROM EnrollmentDetails d " +
                "INNER JOIN Enrollments e ON d.EnrollmentID = e.EnrollmentID " +
                "INNER JOIN Students s    ON e.StudentID = s.StudentID " +
                "LEFT JOIN Grades g       ON g.DetailID = d.DetailID " +
                "WHERE d.ScheduleID = @ID " +
                "ORDER BY s.LastName, s.FirstName",
                new[] { new SqlParameter("@ID", scheduleId) });

            DataTable rows = CreateSchema("Code", "SubjectTitle", "Units", "Prelim", "Midterm", "Finals", "FinalGrade", "Remarks");
            int passed = 0, failed = 0, inc = 0, graded = 0;
            decimal sum = 0;
            foreach (DataRow r in raw.Rows)
            {
                string remarks = r["Remarks"].ToString();
                if (remarks == "Passed") passed++;
                else if (remarks == "Failed") failed++;
                else if (remarks == "INC") inc++;
                if (r["FinalGrade"] != DBNull.Value)
                {
                    sum += Convert.ToDecimal(r["FinalGrade"]);
                    graded++;
                }

                rows.Rows.Add(r["StudentNo"].ToString(), r["StudentName"].ToString(), r["YearLevel"].ToString(),
                    FmtDec(r["Prelim"]), FmtDec(r["Midterm"]), FmtDec(r["Finals"]), FmtDec(r["FinalGrade"]), remarks);
            }

            string footer = rows.Rows.Count + " student(s)      |      Passed " + passed + ",  Failed " + failed + ",  INC " + inc +
                            "      |      Class average: " + (graded == 0 ? "-" : (sum / graded).ToString("0.00"));

            var headers = new Dictionary<string, string>
            {
                { "Text2", "Student No" },
                { "Text3", "Student Name" },
                { "Text4", "Year" }
            };
            return ShowCrystalReport("rptGradeReport.rpt", rows, reportTitle, string.Join("\n", info), footer, headers);
        }

        public ReportDocument BuildClassAttendance(int scheduleId)
        {
            reportTitle = "Class Attendance Report";
            List<string> info = AddClassInfo(scheduleId);

            DataTable raw = DatabaseHelper.ExecuteQuery(
                "SELECT " + StudentNameSql + " AS StudentName, " +
                "       SUM(CASE WHEN a.Status = 'Present' THEN 1 ELSE 0 END) AS Present, " +
                "       SUM(CASE WHEN a.Status = 'Late'    THEN 1 ELSE 0 END) AS Late, " +
                "       SUM(CASE WHEN a.Status = 'Absent'  THEN 1 ELSE 0 END) AS Absent, " +
                "       SUM(CASE WHEN a.Status = 'Excused' THEN 1 ELSE 0 END) AS Excused, " +
                "       COUNT(a.AttendanceID) AS Meetings " +
                "FROM EnrollmentDetails d " +
                "INNER JOIN Enrollments e ON d.EnrollmentID = e.EnrollmentID " +
                "INNER JOIN Students s    ON e.StudentID = s.StudentID " +
                "LEFT JOIN Attendance a   ON a.DetailID = d.DetailID " +
                "WHERE d.ScheduleID = @ID " +
                "GROUP BY d.DetailID, s.LastName, s.FirstName, s.MiddleName " +
                "ORDER BY s.LastName, s.FirstName",
                new[] { new SqlParameter("@ID", scheduleId) });

            DataTable rows = CreateSchema("Section", "YearLevel", "Capacity", "Enrolled", "Dropped", "Completed", "SlotsLeft");
            foreach (DataRow r in raw.Rows)
            {
                int present = Convert.ToInt32(r["Present"]);
                int late = Convert.ToInt32(r["Late"]);
                int meetings = Convert.ToInt32(r["Meetings"]);
                string rate = meetings == 0 ? "-" : Math.Round(100.0 * (present + late) / meetings).ToString("0") + "%";

                rows.Rows.Add(r["StudentName"].ToString(), present.ToString(), late.ToString(),
                    r["Absent"].ToString(), r["Excused"].ToString(), meetings.ToString(), rate);
            }

            object days = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(DISTINCT a.AttendanceDate) FROM Attendance a " +
                "INNER JOIN EnrollmentDetails d ON a.DetailID = d.DetailID WHERE d.ScheduleID = @ID",
                new[] { new SqlParameter("@ID", scheduleId) });

            string footer = rows.Rows.Count + " student(s)      |      Class meetings recorded: " +
                            (days == null || days == DBNull.Value ? "0" : days.ToString()) +
                            "      |      Rate = (Present + Late) / Meetings";

            var headers = new Dictionary<string, string>
            {
                { "Text2", "Student" },
                { "Text3", "Present" },
                { "Text4", "Late" },
                { "Text5", "Absent" },
                { "Text6", "Excused" },
                { "Text7", "Meetings" },
                { "Text8", "Rate" }
            };
            return ShowCrystalReport("rptEnrollmentSummary.rpt", rows, reportTitle, string.Join("\n", info), footer, headers);
        }

        public ReportDocument BuildSummary(string schoolYear, string semester)
        {
            reportTitle = "Enrollment Summary";
            string headerInfo = "School Year:  " + schoolYear + "          Semester:  " + semester;

            DataTable raw = DatabaseHelper.ExecuteQuery(
                "SELECT p.ProgramCode + ' ' + sec.SectionName AS Section, sec.YearLevel, sec.MaxCapacity AS Capacity, " +
                "       COUNT(DISTINCT CASE WHEN e.EnrollmentStatus = 'Enrolled'  THEN e.StudentID END) AS Enrolled, " +
                "       COUNT(DISTINCT CASE WHEN e.EnrollmentStatus = 'Dropped'   THEN e.StudentID END) AS Dropped, " +
                "       COUNT(DISTINCT CASE WHEN e.EnrollmentStatus = 'Completed' THEN e.StudentID END) AS Completed " +
                "FROM Sections sec " +
                "INNER JOIN Programs p ON sec.ProgramID = p.ProgramID " +
                "LEFT JOIN ClassSchedules cs ON cs.SectionID = sec.SectionID " +
                "LEFT JOIN EnrollmentDetails d ON d.ScheduleID = cs.ScheduleID " +
                "LEFT JOIN Enrollments e ON d.EnrollmentID = e.EnrollmentID " +
                "WHERE sec.SchoolYear = @SY AND sec.Semester = @Sem " +
                "GROUP BY sec.SectionID, p.ProgramCode, sec.SectionName, sec.YearLevel, sec.MaxCapacity " +
                "ORDER BY p.ProgramCode, sec.YearLevel, sec.SectionName",
                new[]
                {
                    new SqlParameter("@SY", schoolYear),
                    new SqlParameter("@Sem", semester)
                });

            DataTable rows = CreateSchema("Section", "YearLevel", "Capacity", "Enrolled", "Dropped", "Completed", "SlotsLeft");
            int capacity = 0, enrolled = 0, dropped = 0, completed = 0;
            foreach (DataRow r in raw.Rows)
            {
                int cap = Convert.ToInt32(r["Capacity"]);
                int enr = Convert.ToInt32(r["Enrolled"]);
                int drp = Convert.ToInt32(r["Dropped"]);
                int cmp = Convert.ToInt32(r["Completed"]);
                capacity += cap;
                enrolled += enr;
                dropped += drp;
                completed += cmp;

                rows.Rows.Add(
                    r["Section"].ToString(),
                    r["YearLevel"].ToString(),
                    cap.ToString(),
                    enr.ToString(),
                    drp.ToString(),
                    cmp.ToString(),
                    (cap - enr).ToString());
            }

            string footer = "Totals:  " + rows.Rows.Count + " section(s),  Enrolled " + enrolled + " of " + capacity +
                            " slots,  Dropped " + dropped + ",  Completed " + completed;

            return ShowCrystalReport("rptEnrollmentSummary.rpt", rows, reportTitle, headerInfo, footer);
        }

        private ReportDocument ShowCrystalReport(string rptFileName, DataTable rows, string title, string headerInfo, string footerInfo,
            Dictionary<string, string> columnHeaders = null)
        {
            if (currentReport != null)
            {
                if (crvReport != null) crvReport.ReportSource = null;
                currentReport.Close();
                currentReport.Dispose();
                currentReport = null;
            }

            currentReport = CrystalReportHelper.BuildReport(rptFileName, rows, title, headerInfo, footerInfo);

            if (columnHeaders != null)
            {
                foreach (KeyValuePair<string, string> h in columnHeaders)
                {
                    TextObject label = currentReport.ReportDefinition.ReportObjects[h.Key] as TextObject;
                    if (label != null)
                        label.Text = h.Value;
                }
            }

            if (crvReport != null)
            {
                lblReportTitle.Visible = false;
                lblReportInfo.Visible = false;
                lblFooter.Visible = false;
                dgvReport.Visible = false;
                crvReport.ReportSource = currentReport;
                crvReport.Visible = true;
            }

            SetPrintButtons(true);
            return currentReport;
        }

        private List<string> AddEnrollmentInfo(int enrollmentId)
        {
            List<string> info = new List<string>();
            DataTable header = DatabaseHelper.ExecuteQuery(
                "SELECT s.StudentNo, s.LastName + ', ' + s.FirstName + ISNULL(' ' + NULLIF(s.MiddleName, ''), '') AS FullName, " +
                "       p.ProgramCode, p.ProgramName, s.YearLevel, " +
                "       ISNULL(sec.SectionName, 'Per-Subject') AS SectionName, e.SchoolYear, e.Semester, " +
                "       e.DateEnrolled, e.EnrollmentStatus " +
                "FROM Enrollments e " +
                "INNER JOIN Students s ON e.StudentID = s.StudentID " +
                "INNER JOIN Programs p ON s.ProgramID = p.ProgramID " +
                "LEFT JOIN Sections sec ON e.SectionID = sec.SectionID " +
                "WHERE e.EnrollmentID = @ID",
                new[] { new SqlParameter("@ID", enrollmentId) });
            if (header.Rows.Count == 0) return info;

            DataRow r = header.Rows[0];
            info.Add("Student No:  " + r["StudentNo"] + "          Name:  " + r["FullName"]);
            info.Add("Program:  " + r["ProgramCode"] + " - " + r["ProgramName"] +
                     "          Year Level:  " + r["YearLevel"] + "          Mode:  " + r["SectionName"]);
            info.Add("School Year:  " + r["SchoolYear"] + "          Semester:  " + r["Semester"] +
                     "          Status:  " + r["EnrollmentStatus"]);
            return info;
        }

        private DataRow AddSectionInfo(int sectionId, List<string> info)
        {
            DataTable header = DatabaseHelper.ExecuteQuery(
                "SELECT sec.SectionName, p.ProgramCode, p.ProgramName, sec.YearLevel, sec.SchoolYear, sec.Semester, " +
                "       sec.MaxCapacity, " +
                "       (SELECT COUNT(DISTINCT e.StudentID) FROM EnrollmentDetails d " +
                "        INNER JOIN ClassSchedules cs ON d.ScheduleID = cs.ScheduleID " +
                "        INNER JOIN Enrollments e ON d.EnrollmentID = e.EnrollmentID " +
                "        WHERE cs.SectionID = sec.SectionID AND e.EnrollmentStatus = 'Enrolled') AS Enrolled " +
                "FROM Sections sec INNER JOIN Programs p ON sec.ProgramID = p.ProgramID " +
                "WHERE sec.SectionID = @ID",
                new[] { new SqlParameter("@ID", sectionId) });
            if (header.Rows.Count == 0) return null;

            DataRow r = header.Rows[0];
            info.Add("Section:  " + r["ProgramCode"] + " " + r["SectionName"] +
                     "          Program:  " + r["ProgramName"] + "          Year Level:  " + r["YearLevel"]);
            info.Add("School Year:  " + r["SchoolYear"] + "          Semester:  " + r["Semester"] +
                     "          Enrolled:  " + r["Enrolled"] + " / " + r["MaxCapacity"]);
            return r;
        }

        private static DataTable CreateSchema(params string[] cols)
        {
            DataTable dt = new DataTable("Rows");
            foreach (string c in cols) dt.Columns.Add(c, typeof(string));
            return dt;
        }

        private static DataTable NormalizeRows(DataTable raw, params string[] cols)
        {
            DataTable dt = CreateSchema(cols);
            foreach (DataRow src in raw.Rows)
            {
                DataRow dst = dt.NewRow();
                foreach (string c in cols)
                    dst[c] = raw.Columns.Contains(c) && src[c] != DBNull.Value ? src[c].ToString() : "";
                dt.Rows.Add(dst);
            }
            return dt;
        }

        private static string FmtDec(object val)
        {
            return val == null || val == DBNull.Value ? "-" : Convert.ToDecimal(val).ToString("0.00");
        }

        private void dgvReport_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvReport.ClearSelection();
        }

        private void ClearReport()
        {
            reportTitle = "";
            if (currentReport != null)
            {
                if (crvReport != null && !crvReport.IsDisposed) crvReport.ReportSource = null;
                currentReport.Close();
                currentReport.Dispose();
                currentReport = null;
            }

            if (crvReport != null && !crvReport.IsDisposed) crvReport.Visible = false;
            lblReportTitle.Visible = true;
            lblReportInfo.Visible = true;
            lblFooter.Visible = true;
            dgvReport.Visible = false;

            lblReportTitle.Text = "Crystal Report Viewer";
            lblReportInfo.Text = "Choose a report on the left, pick an option, and click 3. Show Report.";
            lblFooter.Text = "";
            SetPrintButtons(false);
        }

        private void SetPrintButtons(bool enabled)
        {
            AppTheme.SetButtonEnabled(btnPreview, enabled, AppTheme.ButtonUpdate);
            btnPrint.Enabled = enabled;
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            if (currentReport == null) return;

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Export Report to PDF";
                sfd.Filter = "PDF Document (*.pdf)|*.pdf";
                sfd.FileName = reportTitle.Replace(" ", "_") + ".pdf";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    currentReport.ExportToDisk(ExportFormatType.PortableDocFormat, sfd.FileName);
                    MessageBox.Show("Report exported successfully:\n\n" + sfd.FileName,
                        "SUBAY - Export PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (currentReport == null || crvReport == null) return;
            crvReport.PrintReport();
        }
    }
}
