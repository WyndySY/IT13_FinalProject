using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using SUBAY.DataAccess;
using SUBAY.Helpers;

namespace SUBAY
{
    public partial class frmClassList : Form
    {
        private readonly int scheduleId;

        public frmClassList(int scheduleId)
        {
            InitializeComponent();
            Icon = BrandAssets.GetAppIcon();
            this.scheduleId = scheduleId;
        }

        private void frmClassList_Load(object sender, EventArgs e)
        {
            AppTheme.StyleGrid(dgvStudents);
            AppTheme.StyleButton(btnClose, AppTheme.Accent, AppTheme.AccentHover);

            DataTable info = DatabaseHelper.ExecuteQuery(
                "SELECT sub.SubjectCode, sub.SubjectTitle, p.ProgramCode + ' ' + sec.SectionName AS Section, " +
                "       sec.MaxCapacity, cs.DayOfWeek, cs.Room, sec.SchoolYear, sec.Semester, " +
                "       FORMAT(CAST(cs.TimeStart AS DATETIME), 'hh:mm tt') + ' - ' + " +
                "       FORMAT(CAST(cs.TimeEnd AS DATETIME), 'hh:mm tt') AS ClassTime, " +
                "       i.FirstName + ' ' + i.LastName AS Instructor " +
                "FROM ClassSchedules cs " +
                "INNER JOIN Sections sec  ON cs.SectionID = sec.SectionID " +
                "INNER JOIN Programs p    ON sec.ProgramID = p.ProgramID " +
                "INNER JOIN Subjects sub  ON cs.SubjectID = sub.SubjectID " +
                "INNER JOIN Instructors i ON cs.InstructorID = i.InstructorID " +
                "WHERE cs.ScheduleID = @ID",
                new[] { new SqlParameter("@ID", scheduleId) });

            if (info.Rows.Count == 0)
            {
                lblClass.Text = "Class not found";
                return;
            }

            DataRow r = info.Rows[0];
            lblClass.Text = r["SubjectCode"] + " - " + r["SubjectTitle"];
            lblInstructor.Text = "Instructor: " + r["Instructor"];
            lblDetails.Text = r["Section"] + "   •   " + r["DayOfWeek"] + "  " + r["ClassTime"] +
                              "   •   " + r["Room"] + "   •   " + r["SchoolYear"] + ", " + r["Semester"];
            Text = "SUBAY - Class List: " + r["SubjectCode"] + " " + r["Section"];

            DataTable students = DatabaseHelper.ExecuteQuery(
                "SELECT s.StudentNo AS [ID No.], " +
                "       UPPER(s.LastName + ' ' + s.FirstName + ISNULL(' ' + NULLIF(s.MiddleName, ''), '')) AS [Name] " +
                "FROM EnrollmentDetails d " +
                "INNER JOIN Enrollments e ON d.EnrollmentID = e.EnrollmentID " +
                "INNER JOIN Students s    ON e.StudentID = s.StudentID " +
                "WHERE d.ScheduleID = @ID AND e.EnrollmentStatus = 'Enrolled' " +
                "ORDER BY s.LastName, s.FirstName",
                new[] { new SqlParameter("@ID", scheduleId) });

            dgvStudents.DataSource = students;
            lblCount.Text = "Students: " + students.Rows.Count + " / " + r["MaxCapacity"];
        }

        private void dgvStudents_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvStudents.ClearSelection();
        }
    }
}
