using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SUBAY.DataAccess;
using SUBAY.Helpers;

namespace SUBAY.Forms_Transactions
{
    public partial class ucEnrollment : UserControl
    {
        private int selectedEnrollmentId = 0;
        private ComboBox cboFilterSchoolYear;
        private ComboBox cboFilterSemester;
        private ComboBox cboFilterSection;

        // Per-subject enrollment controls
        private ComboBox cboEnrollSY;
        private ComboBox cboEnrollSem;
        private DataTable termClassesTable;
        private bool loadingTermClasses = false;

        public ucEnrollment()
        {
            InitializeComponent();
        }

        private void ucEnrollment_Load(object sender, EventArgs e)
        {
            SetupPerSubjectControls();

            AppTheme.StyleMasterScreen(
                pnlForm, pnlList, lblFormTitle,
                txtSearch, "Search by student, section, or term...",
                dgvEnrollments, btnEnroll, btnUpdate, btnDelete, btnClear);
            AppTheme.StyleCard(pnlClasses);
            AppTheme.StyleGrid(dgvClasses);
            dgvClasses.ReadOnly = false;

            cboFilterStatus.SelectedIndex = 0;
            LoadStudentDropdown();
            SetupFilters();
            ClearForm();
            LoadEnrollments();
        }

        private void SetupPerSubjectControls()
        {
            lblTerm.Visible = false;
            lblSlots.Visible = false;

            Label lblEnrollTerm = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9.75F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85),
                Location = new Point(18, 116),
                Text = "Academic Term *"
            };

            cboEnrollSY = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10.5F),
                Location = new Point(20, 138),
                Size = new Size(140, 27)
            };
            foreach (string sy in SchoolYear.Choices())
                cboEnrollSY.Items.Add(sy);
            cboEnrollSY.SelectionChangeCommitted += (s, e) => OnEnrollmentTermChanged();

            cboEnrollSem = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10.5F),
                Location = new Point(170, 138),
                Size = new Size(140, 27)
            };
            cboEnrollSem.Items.AddRange(new object[] { "1st Semester", "2nd Semester", "Summer" });
            cboEnrollSem.SelectionChangeCommitted += (s, e) => OnEnrollmentTermChanged();

            pnlForm.Controls.Add(lblEnrollTerm);
            pnlForm.Controls.Add(cboEnrollSY);
            pnlForm.Controls.Add(cboEnrollSem);

            lblSection.Text = "Filter Classes by Section";
            lblSection.Location = new Point(18, 176);
            cboSection.Location = new Point(20, 198);

            lblStatus.Location = new Point(18, 238);
            cboStatus.Location = new Point(20, 260);
            lblSummary.Location = new Point(18, 300);
            lblRequired.Location = new Point(18, 328);
            btnEnroll.Location = new Point(20, 354);
            btnUpdate.Location = new Point(170, 354);
            btnDelete.Location = new Point(20, 400);
            btnClear.Location = new Point(170, 400);
        }

        private void SetupFilters()
        {
            FlowLayoutPanel bar = AppTheme.CreateFilterBar(pnlList, pnlListTop);

            cboFilterSchoolYear = AppTheme.AddFilterDropdown(bar, "SY:", 100, 120, (s, e) => LoadEnrollments());
            cboFilterSchoolYear.Items.Add("All Years");
            foreach (string sy in SchoolYear.Choices())
                cboFilterSchoolYear.Items.Add(sy);
            cboFilterSchoolYear.SelectedIndex = 0;

            cboFilterSemester = AppTheme.AddFilterDropdown(bar, "Semester:", 112, 140, (s, e) => LoadEnrollments());
            cboFilterSemester.Items.AddRange(new object[] { "All Semesters", "1st Semester", "2nd Semester", "Summer" });
            cboFilterSemester.SelectedIndex = 0;

            cboFilterSection = AppTheme.AddFilterDropdown(bar, "Section:", 130, 260, (s, e) => LoadEnrollments());
            DataTable sections = DatabaseHelper.ExecuteQuery(
                "SELECT sec.SectionID, p.ProgramCode + ' ' + sec.SectionName + ' (' + sec.SchoolYear + ', ' + sec.Semester + ')' AS Display " +
                "FROM Sections sec INNER JOIN Programs p ON sec.ProgramID = p.ProgramID " +
                "ORDER BY sec.SchoolYear DESC, p.ProgramCode, sec.SectionName");
            AppTheme.BindAllOption(cboFilterSection, sections, "SectionID", "Display", "All Sections");

            AppTheme.AddFilterResetButton(bar, (s, e) =>
            {
                cboFilterStatus.SelectedIndex = 0;
                cboFilterSchoolYear.SelectedIndex = 0;
                cboFilterSemester.SelectedIndex = 0;
                cboFilterSection.SelectedIndex = 0;
                txtSearch.Clear();
                LoadEnrollments();
            });
        }

        private void LoadStudentDropdown()
        {
            DataTable students = DatabaseHelper.ExecuteQuery(
                "SELECT s.StudentID, s.ProgramID, s.AcademicStatus, " +
                "       s.StudentNo + ' - ' + s.LastName + ', ' + s.FirstName + " +
                "       ' (' + p.ProgramCode + ' ' + CAST(s.YearLevel AS VARCHAR(2)) + ')' + " +
                "       CASE WHEN s.AcademicStatus IN ('Inactive', 'Graduated') " +
                "            THEN ' [' + s.AcademicStatus + ']' ELSE '' END AS Display " +
                "FROM Students s INNER JOIN Programs p ON s.ProgramID = p.ProgramID " +
                "ORDER BY s.LastName, s.FirstName");

            cboStudent.DataSource = students;
            cboStudent.DisplayMember = "Display";
            cboStudent.ValueMember = "StudentID";
            cboStudent.SelectedIndex = -1;
        }

        private void LoadSectionFilterDropdown(string schoolYear, string semester)
        {
            DataTable sections = DatabaseHelper.ExecuteQuery(
                "SELECT sec.SectionID, " +
                "       p.ProgramCode + ' ' + sec.SectionName + ' (' + p.ProgramName + ')' AS Display " +
                "FROM Sections sec INNER JOIN Programs p ON sec.ProgramID = p.ProgramID " +
                "WHERE sec.SchoolYear = @SY AND sec.Semester = @Sem " +
                "ORDER BY p.ProgramCode, sec.YearLevel, sec.SectionName",
                new[]
                {
                    new SqlParameter("@SY", schoolYear ?? ""),
                    new SqlParameter("@Sem", semester ?? "")
                });

            AppTheme.BindAllOption(cboSection, sections, "SectionID", "Display", "All Sections (Any Program)");
        }

        private void cboStudent_SelectionChangeCommitted(object sender, EventArgs e)
        {
            // No home section required in per-subject enrollment mode.
        }

        private void cboSection_SelectionChangeCommitted(object sender, EventArgs e)
        {
            ApplySectionFilterToClasses();
        }

        private void OnEnrollmentTermChanged()
        {
            string sy = cboEnrollSY.SelectedItem != null ? cboEnrollSY.SelectedItem.ToString() : ActiveTerm.SchoolYear;
            string sem = cboEnrollSem.SelectedItem != null ? cboEnrollSem.SelectedItem.ToString() : ActiveTerm.Semester;
            LoadSectionFilterDropdown(sy, sem);
            LoadClassesForTerm(sy, sem, selectedEnrollmentId);
        }

        private void LoadClassesForTerm(string schoolYear, string semester, int enrollmentId)
        {
            loadingTermClasses = true;
            try
            {
                string query =
                    "SELECT CAST(CASE WHEN @EnrollmentID > 0 AND EXISTS ( " +
                    "            SELECT 1 FROM EnrollmentDetails d " +
                    "            WHERE d.EnrollmentID = @EnrollmentID AND d.ScheduleID = cs.ScheduleID) THEN 1 " +
                    "            ELSE 0 END AS BIT) AS [Take], " +
                    "       cs.ScheduleID, cs.SubjectID, cs.SectionID, cs.TimeStart, cs.TimeEnd, " +
                    "       sec.MaxCapacity, " +
                    "       (SELECT COUNT(DISTINCT e2.StudentID) " +
                    "        FROM EnrollmentDetails d2 " +
                    "        INNER JOIN Enrollments e2 ON d2.EnrollmentID = e2.EnrollmentID " +
                    "        WHERE d2.ScheduleID = cs.ScheduleID AND e2.EnrollmentStatus = 'Enrolled' " +
                    "          AND e2.EnrollmentID <> @EnrollmentID) AS [UsedSlots], " +
                    "       p.ProgramCode + ' ' + sec.SectionName AS [Section], " +
                    "       sub.SubjectCode AS [Subject], sub.SubjectTitle AS [Title], sub.Units, " +
                    "       cs.DayOfWeek AS [Day], " +
                    "       FORMAT(CAST(cs.TimeStart AS DATETIME), 'hh:mm tt') + ' - ' + " +
                    "       FORMAT(CAST(cs.TimeEnd AS DATETIME), 'hh:mm tt') AS [Time], " +
                    "       cs.Room, " +
                    "       i.LastName + ', ' + i.FirstName AS [Instructor] " +
                    "FROM ClassSchedules cs " +
                    "INNER JOIN Sections sec  ON cs.SectionID = sec.SectionID " +
                    "INNER JOIN Programs p    ON sec.ProgramID = p.ProgramID " +
                    "INNER JOIN Subjects sub  ON cs.SubjectID = sub.SubjectID " +
                    "INNER JOIN Instructors i ON cs.InstructorID = i.InstructorID " +
                    "WHERE sec.SchoolYear = @SY AND sec.Semester = @Sem " +
                    "ORDER BY p.ProgramCode, sec.SectionName, sub.SubjectCode, " +
                    "         CASE cs.DayOfWeek WHEN 'Monday' THEN 1 WHEN 'Tuesday' THEN 2 WHEN 'Wednesday' THEN 3 " +
                    "                           WHEN 'Thursday' THEN 4 WHEN 'Friday' THEN 5 ELSE 6 END, cs.TimeStart";

                termClassesTable = DatabaseHelper.ExecuteQuery(query, new[]
                {
                    new SqlParameter("@EnrollmentID", enrollmentId),
                    new SqlParameter("@SY", schoolYear ?? ""),
                    new SqlParameter("@Sem", semester ?? "")
                });

                dgvClasses.DataSource = termClassesTable;

                foreach (string col in new[] { "ScheduleID", "SubjectID", "SectionID", "TimeStart", "TimeEnd", "MaxCapacity", "UsedSlots" })
                    if (dgvClasses.Columns.Contains(col))
                        dgvClasses.Columns[col].Visible = false;

                if (dgvClasses.Columns.Contains("Take"))
                {
                    foreach (DataGridViewColumn col in dgvClasses.Columns)
                        col.ReadOnly = col.Name != "Take";

                    dgvClasses.Columns["Take"].FillWeight = 36;
                    dgvClasses.Columns["Section"].FillWeight = 75;
                    dgvClasses.Columns["Subject"].FillWeight = 65;
                    dgvClasses.Columns["Title"].FillWeight = 130;
                    dgvClasses.Columns["Units"].FillWeight = 42;
                    dgvClasses.Columns["Day"].FillWeight = 70;
                    dgvClasses.Columns["Time"].FillWeight = 120;
                    dgvClasses.Columns["Room"].FillWeight = 55;
                    dgvClasses.Columns["Instructor"].FillWeight = 95;
                }

                ApplySectionFilterToClasses();
                UpdateSummary();
            }
            finally
            {
                loadingTermClasses = false;
            }
        }

        private void ApplySectionFilterToClasses()
        {
            if (termClassesTable == null) return;

            int secId = AppTheme.SelectedIntValue(cboSection);
            termClassesTable.DefaultView.RowFilter = secId == 0 ? "" : "SectionID = " + secId;

            if (termClassesTable.DefaultView.Count == 0)
                lblClassesTitle.Text = "Available Classes  (no schedules found for this term/filter)";
            else
                lblClassesTitle.Text = "Available Classes  (tick subjects to enroll across any section)";
        }

        private void dgvClasses_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvClasses.IsCurrentCellDirty)
                dgvClasses.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgvClasses_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (!loadingTermClasses)
                UpdateSummary();
        }

        private void dgvClasses_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvClasses.ClearSelection();
        }

        private List<DataRow> CheckedClasses()
        {
            List<DataRow> result = new List<DataRow>();
            if (termClassesTable == null || !termClassesTable.Columns.Contains("Take")) return result;

            foreach (DataRow row in termClassesTable.Rows)
                if (row["Take"] != DBNull.Value && Convert.ToBoolean(row["Take"]))
                    result.Add(row);
            return result;
        }

        private void UpdateSummary()
        {
            Dictionary<int, decimal> subjects = new Dictionary<int, decimal>();
            foreach (DataRow row in CheckedClasses())
                subjects[Convert.ToInt32(row["SubjectID"])] = Convert.ToDecimal(row["Units"]);

            decimal units = 0;
            foreach (decimal u in subjects.Values) units += u;

            lblSummary.Text = subjects.Count + " subject(s), " + units.ToString("0.0") + " units";
        }

        private void LoadEnrollments()
        {
            string search = txtSearch.Text.Trim();
            string status = cboFilterStatus.SelectedIndex <= 0 ? "" : cboFilterStatus.SelectedItem.ToString();
            string filterSY = cboFilterSchoolYear != null && cboFilterSchoolYear.SelectedIndex > 0
                ? cboFilterSchoolYear.SelectedItem.ToString() : "";
            string filterSem = cboFilterSemester != null && cboFilterSemester.SelectedIndex > 0
                ? cboFilterSemester.SelectedItem.ToString() : "";
            int filterSectionId = AppTheme.SelectedIntValue(cboFilterSection);

            string query =
                "SELECT e.EnrollmentID, e.StudentID, " +
                "       s.StudentNo AS [Student No], " +
                "       s.LastName + ', ' + s.FirstName AS [Student], " +
                "       ISNULL(STUFF((SELECT DISTINCT ', ' + p2.ProgramCode + ' ' + sec2.SectionName " +
                "                     FROM EnrollmentDetails d2 " +
                "                     INNER JOIN ClassSchedules cs2 ON d2.ScheduleID = cs2.ScheduleID " +
                "                     INNER JOIN Sections sec2 ON cs2.SectionID = sec2.SectionID " +
                "                     INNER JOIN Programs p2 ON sec2.ProgramID = p2.ProgramID " +
                "                     WHERE d2.EnrollmentID = e.EnrollmentID " +
                "                     FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, ''), '-') AS [Sections], " +
                "       e.SchoolYear AS [School Year], e.Semester, " +
                "       (SELECT COUNT(DISTINCT cs.SubjectID) FROM EnrollmentDetails d " +
                "          INNER JOIN ClassSchedules cs ON d.ScheduleID = cs.ScheduleID " +
                "          WHERE d.EnrollmentID = e.EnrollmentID) AS [Subjects], " +
                "       ISNULL((SELECT SUM(sub.Units) FROM Subjects sub WHERE sub.SubjectID IN " +
                "          (SELECT cs.SubjectID FROM EnrollmentDetails d " +
                "             INNER JOIN ClassSchedules cs ON d.ScheduleID = cs.ScheduleID " +
                "             WHERE d.EnrollmentID = e.EnrollmentID)), 0) AS [Units], " +
                "       e.EnrollmentStatus AS [Status], " +
                "       CONVERT(VARCHAR(10), e.DateEnrolled, 120) AS [Date Enrolled] " +
                "FROM Enrollments e " +
                "INNER JOIN Students s ON e.StudentID = s.StudentID " +
                "WHERE (@Status = '' OR e.EnrollmentStatus = @Status) " +
                "  AND (@SchoolYear = '' OR e.SchoolYear = @SchoolYear) " +
                "  AND (@Semester = '' OR e.Semester = @Semester) " +
                "  AND (@SectionID = 0 OR EXISTS ( " +
                "       SELECT 1 FROM EnrollmentDetails d3 " +
                "       INNER JOIN ClassSchedules cs3 ON d3.ScheduleID = cs3.ScheduleID " +
                "       WHERE d3.EnrollmentID = e.EnrollmentID AND cs3.SectionID = @SectionID)) " +
                "  AND (@Search = '' OR s.StudentNo LIKE @Like OR s.LastName LIKE @Like " +
                "       OR s.FirstName LIKE @Like OR e.SchoolYear LIKE @Like " +
                "       OR EXISTS (SELECT 1 FROM EnrollmentDetails d4 " +
                "                  INNER JOIN ClassSchedules cs4 ON d4.ScheduleID = cs4.ScheduleID " +
                "                  INNER JOIN Sections sec4 ON cs4.SectionID = sec4.SectionID " +
                "                  INNER JOIN Programs p4 ON sec4.ProgramID = p4.ProgramID " +
                "                  WHERE d4.EnrollmentID = e.EnrollmentID " +
                "                    AND (sec4.SectionName LIKE @Like OR p4.ProgramCode LIKE @Like))) " +
                "ORDER BY e.SchoolYear DESC, e.Semester DESC, s.LastName, s.FirstName";

            dgvEnrollments.DataSource = DatabaseHelper.ExecuteQuery(query, new[]
            {
                new SqlParameter("@Status", status),
                new SqlParameter("@SchoolYear", filterSY),
                new SqlParameter("@Semester", filterSem),
                new SqlParameter("@SectionID", filterSectionId),
                new SqlParameter("@Search", search),
                new SqlParameter("@Like", "%" + search + "%")
            });

            foreach (string col in new[] { "EnrollmentID", "StudentID" })
                if (dgvEnrollments.Columns.Contains(col))
                    dgvEnrollments.Columns[col].Visible = false;

            if (dgvEnrollments.Columns.Contains("Student"))
            {
                dgvEnrollments.Columns["Student No"].FillWeight = 85;
                dgvEnrollments.Columns["Student"].FillWeight = 130;
                dgvEnrollments.Columns["Sections"].FillWeight = 95;
                dgvEnrollments.Columns["School Year"].FillWeight = 80;
                dgvEnrollments.Columns["Semester"].FillWeight = 90;
                dgvEnrollments.Columns["Subjects"].FillWeight = 60;
                dgvEnrollments.Columns["Units"].FillWeight = 50;
                dgvEnrollments.Columns["Status"].FillWeight = 70;
                dgvEnrollments.Columns["Date Enrolled"].FillWeight = 85;
            }

            lblCount.Text = dgvEnrollments.Rows.Count + " record(s)";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadEnrollments();
        }

        private void cboFilterStatus_SelectionChangeCommitted(object sender, EventArgs e)
        {
            LoadEnrollments();
        }

        private void dgvEnrollments_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvEnrollments.ClearSelection();
        }

        private void dgvEnrollments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvEnrollments.Rows[e.RowIndex];
            selectedEnrollmentId = Convert.ToInt32(row.Cells["EnrollmentID"].Value);
            int studentId = Convert.ToInt32(row.Cells["StudentID"].Value);
            string sy = row.Cells["School Year"].Value.ToString();
            string sem = row.Cells["Semester"].Value.ToString();

            cboStudent.SelectedValue = studentId;
            if (!cboEnrollSY.Items.Contains(sy))
                cboEnrollSY.Items.Add(sy);
            cboEnrollSY.SelectedItem = sy;
            cboEnrollSem.SelectedItem = sem;

            LoadSectionFilterDropdown(sy, sem);
            LoadClassesForTerm(sy, sem, selectedEnrollmentId);

            cboStatus.SelectedItem = row.Cells["Status"].Value.ToString();
            SetEditMode(true);
        }

        private void btnEnroll_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            List<int> scheduleIds = CheckedScheduleIds();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tx = conn.BeginTransaction();
                try
                {
                    SqlCommand header = new SqlCommand(
                        "INSERT INTO Enrollments (StudentID, SectionID, SchoolYear, Semester, EnrollmentStatus) " +
                        "VALUES (@StudentID, NULL, @SchoolYear, @Semester, @Status); " +
                        "SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, tx);
                    header.Parameters.AddRange(HeaderParameters());
                    int newId = (int)header.ExecuteScalar();

                    InsertDetails(conn, tx, newId, scheduleIds);

                    tx.Commit();
                }
                catch (SqlException ex)
                {
                    tx.Rollback();
                    ShowDbError(ex);
                    return;
                }
            }

            MessageBox.Show("Student enrolled successfully.\n\n" + cboStudent.Text + "\n" +
                            cboEnrollSY.Text + " • " + cboEnrollSem.Text + "\n" + lblSummary.Text,
                "SUBAY", MessageBoxButtons.OK, MessageBoxIcon.Information);
            AfterSave();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedEnrollmentId == 0) return;
            if (!ValidateInput()) return;

            List<int> scheduleIds = CheckedScheduleIds();

            string locked = ClassesWithRecordsNotIn(scheduleIds);
            if (locked != "")
            {
                MessageBox.Show("These classes already have grades or attendance, so they can't be removed:\n\n" +
                                locked + "\nTick them again, or set the Status to Dropped instead.",
                    "SUBAY - Cannot Remove", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tx = conn.BeginTransaction();
                try
                {
                    SqlCommand header = new SqlCommand(
                        "UPDATE Enrollments SET SectionID = NULL, SchoolYear = @SchoolYear, " +
                        "       Semester = @Semester, EnrollmentStatus = @Status " +
                        "WHERE EnrollmentID = @ID", conn, tx);
                    header.Parameters.AddRange(HeaderParameters());
                    header.ExecuteNonQuery();

                    SqlCommand remove = new SqlCommand(
                        "DELETE FROM EnrollmentDetails WHERE EnrollmentID = @ID AND ScheduleID NOT IN (" +
                        InList(scheduleIds) + ")", conn, tx);
                    remove.Parameters.AddWithValue("@ID", selectedEnrollmentId);
                    remove.Parameters.AddRange(InListParameters(scheduleIds));
                    remove.ExecuteNonQuery();

                    InsertDetails(conn, tx, selectedEnrollmentId, scheduleIds);

                    tx.Commit();
                }
                catch (SqlException ex)
                {
                    tx.Rollback();
                    ShowDbError(ex);
                    return;
                }
            }

            MessageBox.Show("Enrollment updated successfully.", "SUBAY",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            AfterSave();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedEnrollmentId == 0) return;

            object records = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM EnrollmentDetails d WHERE d.EnrollmentID = @ID " +
                "  AND (EXISTS (SELECT 1 FROM Grades g WHERE g.DetailID = d.DetailID) " +
                "       OR EXISTS (SELECT 1 FROM Attendance a WHERE a.DetailID = d.DetailID))",
                new[] { new SqlParameter("@ID", selectedEnrollmentId) });

            if (Convert.ToInt32(records ?? 0) > 0)
            {
                MessageBox.Show("This enrollment already has grades or attendance records, so it can't be deleted.\n\n" +
                                "Set its Status to Dropped instead, then click Update.",
                    "SUBAY - Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete this enrollment and all its classes?\n\n" +
                                cboStudent.Text + "\n" + cboEnrollSY.Text + " • " + cboEnrollSem.Text,
                    "SUBAY - Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            int rows = DatabaseHelper.ExecuteNonQuery(
                "DELETE FROM Enrollments WHERE EnrollmentID = @ID",
                new[] { new SqlParameter("@ID", selectedEnrollmentId) });

            if (rows > 0)
            {
                MessageBox.Show("Enrollment deleted.", "SUBAY", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AfterSave();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private bool ValidateInput()
        {
            DataRowView student = cboStudent.SelectedItem as DataRowView;
            if (student == null)
                return Warn("Please choose a Student.", cboStudent);

            string academicStatus = student["AcademicStatus"].ToString();
            if (selectedEnrollmentId == 0 && academicStatus != "Active" && academicStatus != "Irregular")
                return Warn("This student is " + academicStatus + " and can't be enrolled.\n" +
                            "Change the student's Academic Status in the Students screen first.", cboStudent);

            if (cboEnrollSY.SelectedItem == null || cboEnrollSem.SelectedItem == null)
                return Warn("Please choose an Academic Term.", cboEnrollSY);

            if (cboStatus.SelectedIndex < 0)
                return Warn("Please choose a Status.", cboStatus);

            List<DataRow> picked = CheckedClasses();
            if (termClassesTable == null || termClassesTable.Rows.Count == 0)
                return Warn("No classes are scheduled for " + cboEnrollSY.Text + " (" + cboEnrollSem.Text + ").\nAdd them in Class Schedules first.", cboEnrollSY);
            if (picked.Count == 0)
                return Warn("Please tick at least one class on the right.", dgvClasses);

            // Prevent enrolling in the same subject twice across different sections
            HashSet<int> seenSubjects = new HashSet<int>();
            foreach (DataRow r in picked)
            {
                int subId = Convert.ToInt32(r["SubjectID"]);
                if (!seenSubjects.Add(subId))
                    return Warn("You ticked " + r["Subject"] + " more than once.\nUntick duplicate schedules for the same subject.", dgvClasses);
            }

            // Check time conflicts across all selected classes
            for (int i = 0; i < picked.Count; i++)
            {
                for (int j = i + 1; j < picked.Count; j++)
                {
                    DataRow a = picked[i], b = picked[j];
                    if (a["Day"].ToString() != b["Day"].ToString()) continue;

                    TimeSpan aStart = (TimeSpan)a["TimeStart"], aEnd = (TimeSpan)a["TimeEnd"];
                    TimeSpan bStart = (TimeSpan)b["TimeStart"], bEnd = (TimeSpan)b["TimeEnd"];
                    if (aStart < bEnd && aEnd > bStart)
                        return Warn("Time conflict between the ticked classes:\n\n" +
                                    a["Subject"] + " (" + a["Section"] + ")  " + a["Day"] + " " + a["Time"] + "\n" +
                                    b["Subject"] + " (" + b["Section"] + ")  " + b["Day"] + " " + b["Time"] + "\n\n" +
                                    "Untick one of them.", dgvClasses);
                }
            }

            // Check per-class section capacity when Enrolled
            if (cboStatus.SelectedItem.ToString() == "Enrolled")
            {
                foreach (DataRow r in picked)
                {
                    int used = Convert.ToInt32(r["UsedSlots"]);
                    int max = Convert.ToInt32(r["MaxCapacity"]);
                    if (used >= max)
                        return Warn("Class " + r["Subject"] + " (" + r["Section"] + ") is FULL (" + used + " / " + max + ").\n" +
                                    "Choose another section or raise its Max Capacity in Sections.", dgvClasses);
                }
            }

            int studentId = Convert.ToInt32(student["StudentID"]);
            object duplicate = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Enrollments " +
                "WHERE StudentID = @StudentID AND SchoolYear = @SchoolYear AND Semester = @Semester " +
                "  AND EnrollmentID <> @ID",
                new[]
                {
                    new SqlParameter("@StudentID", studentId),
                    new SqlParameter("@SchoolYear", cboEnrollSY.SelectedItem.ToString()),
                    new SqlParameter("@Semester", cboEnrollSem.SelectedItem.ToString()),
                    new SqlParameter("@ID", selectedEnrollmentId)
                });
            if (Convert.ToInt32(duplicate ?? 0) > 0)
                return Warn("This student already has an enrollment for " + cboEnrollSY.Text + ", " +
                            cboEnrollSem.Text + ".\nFind that enrollment in the list and edit it instead.", cboEnrollSY);

            return true;
        }

        private bool Warn(string message, Control focusControl)
        {
            MessageBox.Show(message, "SUBAY - Check Input",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            focusControl.Focus();
            return false;
        }

        private void ShowDbError(SqlException ex)
        {
            MessageBox.Show("Database Error: " + ex.Message + "\n\nNothing was saved.",
                "SUBAY - SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private List<int> CheckedScheduleIds()
        {
            List<int> ids = new List<int>();
            foreach (DataRow row in CheckedClasses())
                ids.Add(Convert.ToInt32(row["ScheduleID"]));
            return ids;
        }

        private SqlParameter[] HeaderParameters()
        {
            return new[]
            {
                new SqlParameter("@ID", selectedEnrollmentId),
                new SqlParameter("@StudentID", Convert.ToInt32(cboStudent.SelectedValue)),
                new SqlParameter("@SchoolYear", cboEnrollSY.SelectedItem.ToString()),
                new SqlParameter("@Semester", cboEnrollSem.SelectedItem.ToString()),
                new SqlParameter("@Status", cboStatus.SelectedItem.ToString())
            };
        }

        private void InsertDetails(SqlConnection conn, SqlTransaction tx, int enrollmentId, List<int> scheduleIds)
        {
            foreach (int scheduleId in scheduleIds)
            {
                SqlCommand cmd = new SqlCommand(
                    "IF NOT EXISTS (SELECT 1 FROM EnrollmentDetails WHERE EnrollmentID = @E AND ScheduleID = @S) " +
                    "    INSERT INTO EnrollmentDetails (EnrollmentID, ScheduleID) VALUES (@E, @S)", conn, tx);
                cmd.Parameters.AddWithValue("@E", enrollmentId);
                cmd.Parameters.AddWithValue("@S", scheduleId);
                cmd.ExecuteNonQuery();
            }
        }

        private string InList(List<int> ids)
        {
            List<string> names = new List<string>();
            for (int i = 0; i < ids.Count; i++) names.Add("@S" + i);
            return string.Join(", ", names);
        }

        private SqlParameter[] InListParameters(List<int> ids)
        {
            SqlParameter[] list = new SqlParameter[ids.Count];
            for (int i = 0; i < ids.Count; i++) list[i] = new SqlParameter("@S" + i, ids[i]);
            return list;
        }

        private string ClassesWithRecordsNotIn(List<int> scheduleIds)
        {
            List<SqlParameter> parameters = new List<SqlParameter>(InListParameters(scheduleIds));
            parameters.Add(new SqlParameter("@ID", selectedEnrollmentId));

            DataTable locked = DatabaseHelper.ExecuteQuery(
                "SELECT sub.SubjectCode, cs.DayOfWeek " +
                "FROM EnrollmentDetails d " +
                "INNER JOIN ClassSchedules cs ON d.ScheduleID = cs.ScheduleID " +
                "INNER JOIN Subjects sub ON cs.SubjectID = sub.SubjectID " +
                "WHERE d.EnrollmentID = @ID AND d.ScheduleID NOT IN (" + InList(scheduleIds) + ") " +
                "  AND (EXISTS (SELECT 1 FROM Grades g WHERE g.DetailID = d.DetailID) " +
                "       OR EXISTS (SELECT 1 FROM Attendance a WHERE a.DetailID = d.DetailID))",
                parameters.ToArray());

            string text = "";
            foreach (DataRow row in locked.Rows)
                text += "  - " + row["SubjectCode"] + " (" + row["DayOfWeek"] + ")\n";
            return text;
        }

        private void AfterSave()
        {
            ClearForm();
            LoadEnrollments();
        }

        private void ClearForm()
        {
            selectedEnrollmentId = 0;
            cboStudent.SelectedIndex = -1;

            if (!cboEnrollSY.Items.Contains(ActiveTerm.SchoolYear))
                cboEnrollSY.Items.Add(ActiveTerm.SchoolYear);
            cboEnrollSY.SelectedItem = ActiveTerm.SchoolYear;
            cboEnrollSem.SelectedItem = ActiveTerm.Semester;

            LoadSectionFilterDropdown(ActiveTerm.SchoolYear, ActiveTerm.Semester);
            LoadClassesForTerm(ActiveTerm.SchoolYear, ActiveTerm.Semester, 0);

            cboStatus.SelectedIndex = 0;
            dgvEnrollments.ClearSelection();
            SetEditMode(false);
            cboStudent.Focus();
        }

        private void SetEditMode(bool editing)
        {
            AppTheme.SetButtonEnabled(btnEnroll, !editing, AppTheme.ButtonAdd);
            AppTheme.SetButtonEnabled(btnUpdate, editing, AppTheme.ButtonUpdate);
            AppTheme.SetButtonEnabled(btnDelete, editing, AppTheme.ButtonDelete);

            cboStudent.Enabled = !editing;
            cboEnrollSY.Enabled = !editing;
            cboEnrollSem.Enabled = !editing;
            lblFormTitle.Text = editing ? "Edit Enrollment" : "New Enrollment";
            AppTheme.UpdateFormModeBadge(pnlForm, lblFormTitle, editing);
        }
    }
}
