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
    /// Read-only view of the logged-in student's grades and General Weighted Average (GWA).
    /// </summary>
    public class ucStudentGrades : UserControl
    {
        private const decimal PassingGrade = 75m;

        private Panel pnlTop;
        private Panel pnlGap;
        private Panel pnlGrid;
        private Label lblTitle;
        private Label lblSummary;
        private ComboBox cboFilterSY;
        private ComboBox cboFilterSem;
        private DataGridView dgvGrades;

        public ucStudentGrades()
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
                Text = "My Grades",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = AppTheme.TextDark,
                Location = new Point(18, 12),
                AutoSize = true
            };
            lblSummary = new Label
            {
                Text = "Loading grade records...",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = AppTheme.TextMuted,
                Location = new Point(18, 40),
                AutoSize = true
            };
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Controls.Add(lblSummary);

            pnlGap = new Panel { Dock = DockStyle.Top, Height = 16, BackColor = AppTheme.ContentBack };

            pnlGrid = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16) };
            dgvGrades = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false
            };
            dgvGrades.DataBindingComplete += (s, e) => dgvGrades.ClearSelection();
            dgvGrades.CellFormatting += dgvGrades_CellFormatting;
            pnlGrid.Controls.Add(dgvGrades);

            Controls.Add(pnlGrid);
            Controls.Add(pnlGap);
            Controls.Add(pnlTop);

            Load += ucStudentGrades_Load;
        }

        private void ucStudentGrades_Load(object sender, EventArgs e)
        {
            AppTheme.StyleCard(pnlTop);
            AppTheme.StyleCard(pnlGrid);
            AppTheme.StyleGrid(dgvGrades);

            FlowLayoutPanel bar = AppTheme.CreateTopRightFilterBar(pnlTop);
            cboFilterSY = AppTheme.AddFilterDropdown(bar, "SY:", 105, 130, (s, ev) => LoadGrades());
            cboFilterSY.Items.Add("All Years");
            foreach (string sy in SchoolYear.Choices())
                cboFilterSY.Items.Add(sy);
            if (!cboFilterSY.Items.Contains(ActiveTerm.SchoolYear))
                cboFilterSY.Items.Add(ActiveTerm.SchoolYear);
            cboFilterSY.SelectedItem = ActiveTerm.SchoolYear;

            cboFilterSem = AppTheme.AddFilterDropdown(bar, "Semester:", 118, 145, (s, ev) => LoadGrades());
            cboFilterSem.Items.AddRange(new object[] { "All Semesters", "1st Semester", "2nd Semester", "Summer" });
            cboFilterSem.SelectedItem = ActiveTerm.Semester;

            LoadGrades();
        }

        private void LoadGrades()
        {
            if (!CurrentUser.StudentID.HasValue)
            {
                lblSummary.Text = "Your account is not linked to a Student profile yet. Please contact the Registrar.";
                dgvGrades.DataSource = null;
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
                "       g.Prelim, g.Midterm, g.Finals, " +
                "       g.FinalGrade AS [Final Grade], " +
                "       CASE WHEN e.EnrollmentStatus = 'Dropped' THEN 'Dropped' " +
                "            ELSE ISNULL(g.Remarks, 'Pending') END AS [Remarks] " +
                "FROM Enrollments e " +
                "INNER JOIN EnrollmentDetails ed ON e.EnrollmentID = ed.EnrollmentID " +
                "INNER JOIN ClassSchedules cs    ON ed.ScheduleID = cs.ScheduleID " +
                "INNER JOIN Sections sec         ON cs.SectionID = sec.SectionID " +
                "INNER JOIN Programs cp          ON sec.ProgramID = cp.ProgramID " +
                "INNER JOIN Subjects sub         ON cs.SubjectID = sub.SubjectID " +
                "LEFT JOIN Grades g              ON ed.DetailID = g.DetailID " +
                "WHERE e.StudentID = @StudentID " +
                "  AND (@SY = '' OR e.SchoolYear = @SY) " +
                "  AND (@Sem = '' OR e.Semester = @Sem) " +
                "ORDER BY e.SchoolYear DESC, e.Semester, sub.SubjectCode";

            DataTable dt = DatabaseHelper.ExecuteQuery(query, new[]
            {
                new SqlParameter("@StudentID", CurrentUser.StudentID.Value),
                new SqlParameter("@SY", filterSY),
                new SqlParameter("@Sem", filterSem)
            });

            dgvGrades.DataSource = dt;
            if (dgvGrades.Columns.Contains("Subject Code"))
            {
                dgvGrades.Columns["School Year"].FillWeight = 78;
                dgvGrades.Columns["Semester"].FillWeight = 85;
                dgvGrades.Columns["Block / Section"].FillWeight = 85;
                dgvGrades.Columns["Subject Code"].FillWeight = 75;
                dgvGrades.Columns["Subject Title"].FillWeight = 145;
                dgvGrades.Columns["Units"].FillWeight = 45;
                dgvGrades.Columns["Prelim"].FillWeight = 58;
                dgvGrades.Columns["Midterm"].FillWeight = 58;
                dgvGrades.Columns["Finals"].FillWeight = 58;
                dgvGrades.Columns["Final Grade"].FillWeight = 70;
                dgvGrades.Columns["Remarks"].FillWeight = 70;

                foreach (string col in new[] { "Prelim", "Midterm", "Finals", "Final Grade" })
                {
                    dgvGrades.Columns[col].DefaultCellStyle.Format = "0.00";
                    dgvGrades.Columns[col].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                dgvGrades.Columns["Remarks"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dt.Rows.Count == 0)
            {
                lblSummary.Text = "No grades or enrolled subjects found for the selected term.";
                return;
            }

            decimal weighted = 0, gradedUnits = 0, earnedUnits = 0, totalUnits = 0;
            foreach (DataRow row in dt.Rows)
            {
                decimal units = Convert.ToDecimal(row["Units"]);
                totalUnits += units;
                if (row["Final Grade"] != DBNull.Value)
                {
                    weighted += Convert.ToDecimal(row["Final Grade"]) * units;
                    gradedUnits += units;
                }
                if (row["Remarks"].ToString() == "Passed")
                    earnedUnits += units;
            }

            string gwa = gradedUnits == 0 ? "-" : (weighted / gradedUnits).ToString("0.00");
            lblSummary.Text = dt.Rows.Count + " subject(s)   •   Units earned: " +
                              earnedUnits.ToString("0.0") + " of " + totalUnits.ToString("0.0") +
                              "   •   GWA: " + gwa;
        }

        private void dgvGrades_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null || e.Value == DBNull.Value) return;
            string col = dgvGrades.Columns[e.ColumnIndex].Name;

            if (col == "Remarks")
            {
                switch (e.Value.ToString())
                {
                    case "Passed": e.CellStyle.ForeColor = AppTheme.ButtonUpdate; break;
                    case "Failed": e.CellStyle.ForeColor = AppTheme.ButtonDelete; break;
                    case "INC": e.CellStyle.ForeColor = Color.FromArgb(217, 119, 6); break;
                    default: e.CellStyle.ForeColor = AppTheme.TextMuted; break;
                }
                e.CellStyle.Font = AppTheme.FontBold;
            }
            else if (col == "Final Grade")
            {
                e.CellStyle.Font = AppTheme.FontBold;
                if (Convert.ToDecimal(e.Value) < PassingGrade)
                    e.CellStyle.ForeColor = AppTheme.ButtonDelete;
            }
        }
    }
}
