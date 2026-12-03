using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using SUBAY.DataAccess;
using SUBAY.Helpers;

namespace SUBAY.Forms_Reports
{
    /// <summary>
    /// Reports screen: choose a report, choose what it is for, click Show Report,
    /// then Print Preview / Print.
    ///
    ///   Report                          Needs           Data comes from
    ///   ------------------------------  --------------  ---------------------------
    ///   Certificate of Registration     an enrollment   vw_StudentCOR (team's view)
    ///   Student Grade Report            an enrollment   Grades + EnrollmentDetails
    ///   Class List (Section Roster)     a section       Enrollments + Students
    ///   Section Class Schedule          a section       vw_ClassSchedules (team's view)
    ///   Enrollment Summary              a term          Sections + Enrollments (GROUP BY)
    ///
    /// Every report fills the SAME 4 things, so printing works the same way:
    ///   reportTitle, infoLines (top), dgvReport (the table), footerLines (bottom)
    /// Printing is done by Helpers/ReportPrinter.cs (built-in .NET printing).
    /// </summary>
    public partial class ucReports : UserControl
    {
        private string reportTitle = "";
        private List<string> infoLines = new List<string>();
        private List<string> footerLines = new List<string>();

        public ucReports()
        {
            InitializeComponent();
        }

        private void ucReports_Load(object sender, EventArgs e)
        {
            AppTheme.StyleGrid(dgvReport);
            LoadParamChoices();
            ClearReport();
        }

        // =====================================================================
        //  Step 1 + 2: report type -> what the second dropdown lists
        // =====================================================================
        private void ReportType_CheckedChanged(object sender, EventArgs e)
        {
            // CheckedChanged fires for the button turned OFF too; react only to the one turned ON.
            if (!((RadioButton)sender).Checked) return;
            LoadParamChoices();
            ClearReport();
        }

        private void LoadParamChoices()
        {
            DataTable choices;

            if (rbCOR.Checked || rbGrades.Checked)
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
                choices = DatabaseHelper.ExecuteQuery(
                    "SELECT sec.SectionID AS ID, " +
                    "       p.ProgramCode + ' ' + sec.SectionName + ' (' + sec.SchoolYear + ', ' + sec.Semester + ')' AS Display " +
                    "FROM Sections sec INNER JOIN Programs p ON sec.ProgramID = p.ProgramID " +
                    "ORDER BY sec.SchoolYear DESC, sec.Semester, p.ProgramCode, sec.SectionName");
            }
            else
            {
                lblParam.Text = "2. Choose a term";
                // ID looks like "2026-2027|1st Semester" and is split again later.
                choices = DatabaseHelper.ExecuteQuery(
                    "SELECT SchoolYear + '|' + Semester AS ID, SchoolYear + ', ' + Semester AS Display " +
                    "FROM Sections GROUP BY SchoolYear, Semester " +
                    "ORDER BY SchoolYear DESC, Semester");
            }

            cboParam.DataSource = choices;
            cboParam.DisplayMember = "Display";
            cboParam.ValueMember = "ID";
            cboParam.SelectedIndex = choices.Rows.Count > 0 ? 0 : -1;
        }

        // =====================================================================
        //  Step 3: build the chosen report
        // =====================================================================
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (cboParam.SelectedValue == null)
            {
                MessageBox.Show("There is nothing to choose from yet.\n\n" +
                                "Example: the COR and Grade Report need at least one enrollment.",
                    "SUBAY - Reports", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            object value = cboParam.SelectedValue;
            infoLines = new List<string>();
            footerLines = new List<string>();

            if (rbCOR.Checked) BuildCOR(Convert.ToInt32(value));
            else if (rbGrades.Checked) BuildGradeReport(Convert.ToInt32(value));
            else if (rbRoster.Checked) BuildRoster(Convert.ToInt32(value));
            else if (rbSchedule.Checked) BuildSchedule(Convert.ToInt32(value));
            else
            {
                string[] term = value.ToString().Split('|');
                BuildSummary(term[0], term[1]);
            }

            // Show the same report on screen.
            lblReportTitle.Text = reportTitle;
            lblReportInfo.Text = string.Join("\n", infoLines);
            lblFooter.Text = string.Join("\n", footerLines);
            SetPrintButtons(true);
        }

        // ---------------------------------------------------------------------
        //  1) Certificate of Registration (COR)
        // ---------------------------------------------------------------------
        private void BuildCOR(int enrollmentId)
        {
            reportTitle = "Certificate of Registration";
            AddEnrollmentInfo(enrollmentId);

            // The team's view vw_StudentCOR already joins the 8 tables a COR needs.
            ShowTable(
                "SELECT SubjectCode AS [Code], SubjectTitle AS [Subject Title], Units, DayOfWeek AS [Day], " +
                "       FORMAT(CAST(TimeStart AS DATETIME), 'hh:mm tt') + ' - ' + " +
                "       FORMAT(CAST(TimeEnd AS DATETIME), 'hh:mm tt') AS [Time], " +
                "       Room, InstructorName AS [Instructor] " +
                "FROM vw_StudentCOR WHERE EnrollmentID = @ID " +
                "ORDER BY SubjectCode, CASE DayOfWeek WHEN 'Monday' THEN 1 WHEN 'Tuesday' THEN 2 " +
                "         WHEN 'Wednesday' THEN 3 WHEN 'Thursday' THEN 4 WHEN 'Friday' THEN 5 ELSE 6 END, TimeStart",
                new SqlParameter("@ID", enrollmentId));
            SetWeights(new Dictionary<string, int>
            {
                { "Code", 60 }, { "Subject Title", 150 }, { "Units", 40 }, { "Day", 70 },
                { "Time", 120 }, { "Room", 55 }, { "Instructor", 110 }
            });

            // Totals: a subject meeting twice a week is counted once.
            DataTable totals = DatabaseHelper.ExecuteQuery(
                "SELECT COUNT(*) AS Subjects, ISNULL(SUM(Units), 0) AS Units " +
                "FROM (SELECT DISTINCT SubjectCode, Units FROM vw_StudentCOR WHERE EnrollmentID = @ID) x",
                new[] { new SqlParameter("@ID", enrollmentId) });
            if (totals.Rows.Count > 0)
                footerLines.Add("Total: " + totals.Rows[0]["Subjects"] + " subject(s),  " +
                                Convert.ToDecimal(totals.Rows[0]["Units"]).ToString("0.0") + " units");
            footerLines.Add("Registrar's Signature: ______________________________");
        }

        // ---------------------------------------------------------------------
        //  2) Student Grade Report (with GWA)
        // ---------------------------------------------------------------------
        private void BuildGradeReport(int enrollmentId)
        {
            reportTitle = "Student Grade Report";
            AddEnrollmentInfo(enrollmentId);

            // One row per SUBJECT the student takes (even if not graded yet).
            // OUTER APPLY = "for each subject, find its grade (if any)".
            DataTable grades = ShowTable(
                "WITH subj AS ( " +
                "  SELECT DISTINCT cs.SubjectID FROM EnrollmentDetails d " +
                "  INNER JOIN ClassSchedules cs ON d.ScheduleID = cs.ScheduleID " +
                "  WHERE d.EnrollmentID = @ID ) " +
                "SELECT sub.SubjectCode AS [Code], sub.SubjectTitle AS [Subject Title], sub.Units, " +
                "       g.Prelim, g.Midterm, g.Finals, g.FinalGrade AS [Final Grade], " +
                "       ISNULL(g.Remarks, 'No grade yet') AS [Remarks] " +
                "FROM subj INNER JOIN Subjects sub ON sub.SubjectID = subj.SubjectID " +
                "OUTER APPLY (SELECT TOP 1 gr.* FROM Grades gr " +
                "             INNER JOIN EnrollmentDetails d ON gr.DetailID = d.DetailID " +
                "             INNER JOIN ClassSchedules cs ON d.ScheduleID = cs.ScheduleID " +
                "             WHERE d.EnrollmentID = @ID AND cs.SubjectID = subj.SubjectID) g " +
                "ORDER BY sub.SubjectCode",
                new SqlParameter("@ID", enrollmentId));

            foreach (string column in new[] { "Prelim", "Midterm", "Finals", "Final Grade" })
                if (dgvReport.Columns.Contains(column))
                    dgvReport.Columns[column].DefaultCellStyle.Format = "0.00";
            SetWeights(new Dictionary<string, int>
            {
                { "Code", 60 }, { "Subject Title", 160 }, { "Units", 45 }, { "Prelim", 55 }, { "Midterm", 60 },
                { "Finals", 55 }, { "Final Grade", 65 }, { "Remarks", 80 }
            });

            // GWA = (sum of FinalGrade x Units) / (sum of Units), graded subjects only.
            decimal weighted = 0, gradedUnits = 0, earnedUnits = 0, totalUnits = 0;
            foreach (DataRow row in grades.Rows)
            {
                decimal units = Convert.ToDecimal(row["Units"]);
                totalUnits += units;
                if (row["Final Grade"] != DBNull.Value)
                {
                    weighted += Convert.ToDecimal(row["Final Grade"]) * units;
                    gradedUnits += units;
                }
                if (row["Remarks"].ToString() == "Passed") earnedUnits += units;
            }

            footerLines.Add("General Weighted Average (GWA): " +
                            (gradedUnits == 0 ? "-" : (weighted / gradedUnits).ToString("0.00")) +
                            "      Units earned: " + earnedUnits.ToString("0.0") + " of " + totalUnits.ToString("0.0"));
        }

        // ---------------------------------------------------------------------
        //  3) Class List / Section Roster
        // ---------------------------------------------------------------------
        private void BuildRoster(int sectionId)
        {
            reportTitle = "Class List";
            AddSectionInfo(sectionId);

            // ROW_NUMBER() gives 1, 2, 3 ... in the "No." column.
            DataTable roster = ShowTable(
                "SELECT ROW_NUMBER() OVER (ORDER BY s.LastName, s.FirstName) AS [No.], " +
                "       s.StudentNo AS [Student No], " +
                "       s.LastName + ', ' + s.FirstName + ISNULL(' ' + LEFT(NULLIF(s.MiddleName, ''), 1) + '.', '') AS [Student Name], " +
                "       s.Gender, s.YearLevel AS [Year], s.ContactNo AS [Contact No], " +
                "       e.EnrollmentStatus AS [Status] " +
                "FROM Enrollments e INNER JOIN Students s ON e.StudentID = s.StudentID " +
                "WHERE e.SectionID = @ID " +
                "ORDER BY s.LastName, s.FirstName",
                new SqlParameter("@ID", sectionId));
            SetWeights(new Dictionary<string, int>
            {
                { "No.", 35 }, { "Student No", 80 }, { "Student Name", 170 }, { "Gender", 60 },
                { "Year", 40 }, { "Contact No", 95 }, { "Status", 70 }
            });

            int male = 0, female = 0, enrolled = 0;
            foreach (DataRow row in roster.Rows)
            {
                if (row["Gender"].ToString() == "Male") male++;
                else if (row["Gender"].ToString() == "Female") female++;
                if (row["Status"].ToString() == "Enrolled") enrolled++;
            }
            footerLines.Add("Total: " + roster.Rows.Count + " student(s)   (Male " + male + ", Female " + female +
                            ")      Currently enrolled: " + enrolled);
        }

        // ---------------------------------------------------------------------
        //  4) Section Class Schedule
        // ---------------------------------------------------------------------
        private void BuildSchedule(int sectionId)
        {
            reportTitle = "Section Class Schedule";
            DataRow section = AddSectionInfo(sectionId);
            if (section == null) return;

            // The team's view vw_ClassSchedules has no SectionID, so we match the
            // section by its name + program + term (that combination is UNIQUE).
            ShowTable(
                "SELECT DayOfWeek AS [Day], " +
                "       FORMAT(CAST(TimeStart AS DATETIME), 'hh:mm tt') + ' - ' + " +
                "       FORMAT(CAST(TimeEnd AS DATETIME), 'hh:mm tt') AS [Time], " +
                "       SubjectCode AS [Code], SubjectTitle AS [Subject Title], Units, Room, " +
                "       InstructorName AS [Instructor] " +
                "FROM vw_ClassSchedules " +
                "WHERE SectionName = @Name AND ProgramCode = @Program AND SchoolYear = @SY AND Semester = @Sem " +
                "ORDER BY CASE DayOfWeek WHEN 'Monday' THEN 1 WHEN 'Tuesday' THEN 2 WHEN 'Wednesday' THEN 3 " +
                "         WHEN 'Thursday' THEN 4 WHEN 'Friday' THEN 5 ELSE 6 END, TimeStart",
                new SqlParameter("@Name", section["SectionName"].ToString()),
                new SqlParameter("@Program", section["ProgramCode"].ToString()),
                new SqlParameter("@SY", section["SchoolYear"].ToString()),
                new SqlParameter("@Sem", section["Semester"].ToString()));
            SetWeights(new Dictionary<string, int>
            {
                { "Day", 70 }, { "Time", 120 }, { "Code", 60 }, { "Subject Title", 150 },
                { "Units", 40 }, { "Room", 55 }, { "Instructor", 110 }
            });

            footerLines.Add("Total: " + dgvReport.Rows.Count + " class meeting(s) per week");
        }

        // ---------------------------------------------------------------------
        //  5) Enrollment Summary for one term
        // ---------------------------------------------------------------------
        private void BuildSummary(string schoolYear, string semester)
        {
            reportTitle = "Enrollment Summary";
            infoLines.Add("School Year:  " + schoolYear + "        Semester:  " + semester);

            // LEFT JOIN so sections with 0 students still appear.
            DataTable summary = ShowTable(
                "SELECT p.ProgramCode + ' ' + sec.SectionName AS [Section], sec.YearLevel AS [Year], " +
                "       sec.MaxCapacity AS [Capacity], " +
                "       SUM(CASE WHEN e.EnrollmentStatus = 'Enrolled'  THEN 1 ELSE 0 END) AS [Enrolled], " +
                "       SUM(CASE WHEN e.EnrollmentStatus = 'Dropped'   THEN 1 ELSE 0 END) AS [Dropped], " +
                "       SUM(CASE WHEN e.EnrollmentStatus = 'Completed' THEN 1 ELSE 0 END) AS [Completed], " +
                "       sec.MaxCapacity - SUM(CASE WHEN e.EnrollmentStatus = 'Enrolled' THEN 1 ELSE 0 END) AS [Slots Left] " +
                "FROM Sections sec " +
                "INNER JOIN Programs p ON sec.ProgramID = p.ProgramID " +
                "LEFT JOIN Enrollments e ON e.SectionID = sec.SectionID " +
                "WHERE sec.SchoolYear = @SY AND sec.Semester = @Sem " +
                "GROUP BY sec.SectionID, p.ProgramCode, sec.SectionName, sec.YearLevel, sec.MaxCapacity " +
                "ORDER BY p.ProgramCode, sec.YearLevel, sec.SectionName",
                new SqlParameter("@SY", schoolYear),
                new SqlParameter("@Sem", semester));

            int capacity = 0, enrolled = 0, dropped = 0, completed = 0;
            foreach (DataRow row in summary.Rows)
            {
                capacity += Convert.ToInt32(row["Capacity"]);
                enrolled += Convert.ToInt32(row["Enrolled"]);
                dropped += Convert.ToInt32(row["Dropped"]);
                completed += Convert.ToInt32(row["Completed"]);
            }
            footerLines.Add("Totals:  " + summary.Rows.Count + " section(s),  Enrolled " + enrolled + " of " + capacity +
                            " slots,  Dropped " + dropped + ",  Completed " + completed);
        }

        // =====================================================================
        //  Shared pieces
        // =====================================================================

        /// <summary>Top lines for COR + Grade Report: who, which program/section, which term.</summary>
        private void AddEnrollmentInfo(int enrollmentId)
        {
            DataTable header = DatabaseHelper.ExecuteQuery(
                "SELECT s.StudentNo, s.LastName + ', ' + s.FirstName + ISNULL(' ' + NULLIF(s.MiddleName, ''), '') AS FullName, " +
                "       p.ProgramCode, p.ProgramName, s.YearLevel, sec.SectionName, e.SchoolYear, e.Semester, " +
                "       e.DateEnrolled, e.EnrollmentStatus " +
                "FROM Enrollments e " +
                "INNER JOIN Students s   ON e.StudentID = s.StudentID " +
                "INNER JOIN Programs p   ON s.ProgramID = p.ProgramID " +
                "INNER JOIN Sections sec ON e.SectionID = sec.SectionID " +
                "WHERE e.EnrollmentID = @ID",
                new[] { new SqlParameter("@ID", enrollmentId) });
            if (header.Rows.Count == 0) return;

            DataRow r = header.Rows[0];
            infoLines.Add("Student No:  " + r["StudentNo"] + "          Name:  " + r["FullName"]);
            infoLines.Add("Program:  " + r["ProgramCode"] + " - " + r["ProgramName"] +
                          "          Year Level:  " + r["YearLevel"] + "          Section:  " + r["SectionName"]);
            infoLines.Add("School Year:  " + r["SchoolYear"] + "          Semester:  " + r["Semester"] +
                          "          Status:  " + r["EnrollmentStatus"]);
            if (r["DateEnrolled"] != DBNull.Value)
                infoLines.Add("Date Enrolled:  " + Convert.ToDateTime(r["DateEnrolled"]).ToString("MMMM dd, yyyy"));
        }

        /// <summary>Top lines for Roster + Schedule. Returns the section row (or null).</summary>
        private DataRow AddSectionInfo(int sectionId)
        {
            DataTable header = DatabaseHelper.ExecuteQuery(
                "SELECT sec.SectionName, p.ProgramCode, p.ProgramName, sec.YearLevel, sec.SchoolYear, sec.Semester, " +
                "       sec.MaxCapacity, " +
                "       (SELECT COUNT(*) FROM Enrollments e WHERE e.SectionID = sec.SectionID " +
                "          AND e.EnrollmentStatus = 'Enrolled') AS Enrolled " +
                "FROM Sections sec INNER JOIN Programs p ON sec.ProgramID = p.ProgramID " +
                "WHERE sec.SectionID = @ID",
                new[] { new SqlParameter("@ID", sectionId) });
            if (header.Rows.Count == 0) return null;

            DataRow r = header.Rows[0];
            infoLines.Add("Section:  " + r["ProgramCode"] + " " + r["SectionName"] +
                          "          Program:  " + r["ProgramName"] + "          Year Level:  " + r["YearLevel"]);
            infoLines.Add("School Year:  " + r["SchoolYear"] + "          Semester:  " + r["Semester"] +
                          "          Enrolled:  " + r["Enrolled"] + " / " + r["MaxCapacity"]);
            return r;
        }

        /// <summary>Runs the query, shows it in dgvReport, and returns the data.</summary>
        private DataTable ShowTable(string query, params SqlParameter[] parameters)
        {
            DataTable table = DatabaseHelper.ExecuteQuery(query, parameters);
            dgvReport.DataSource = table;
            return table;
        }

        /// <summary>Relative column widths (bigger number = wider column).</summary>
        private void SetWeights(Dictionary<string, int> weights)
        {
            foreach (KeyValuePair<string, int> pair in weights)
                if (dgvReport.Columns.Contains(pair.Key))
                    dgvReport.Columns[pair.Key].FillWeight = pair.Value;
        }

        private void dgvReport_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvReport.ClearSelection();
        }

        private void ClearReport()
        {
            reportTitle = "";
            dgvReport.DataSource = null;
            lblReportTitle.Text = "Report Preview";
            lblReportInfo.Text = "Choose a report on the left, then click Show Report.";
            lblFooter.Text = "";
            SetPrintButtons(false);
        }

        private void SetPrintButtons(bool enabled)
        {
            AppTheme.SetButtonEnabled(btnPreview, enabled, AppTheme.ButtonUpdate);
            btnPrint.Enabled = enabled;
        }

        // =====================================================================
        //  Printing
        // =====================================================================
        private void btnPreview_Click(object sender, EventArgs e)
        {
            if (reportTitle == "") return;
            new ReportPrinter(reportTitle, infoLines, dgvReport, footerLines).ShowPreview();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (reportTitle == "") return;
            new ReportPrinter(reportTitle, infoLines, dgvReport, footerLines).Print();
        }
    }
}
