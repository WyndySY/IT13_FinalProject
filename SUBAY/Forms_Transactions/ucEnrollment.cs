using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using SUBAY.DataAccess;
using SUBAY.Helpers;

namespace SUBAY.Forms_Transactions
{
    /// <summary>
    /// Enrollment screen: puts a STUDENT into a SECTION for one term, and
    /// records WHICH CLASSES (ClassSchedules rows) the student will attend.
    ///
    /// It uses TWO tables at once (a "header + details" pattern, like a receipt):
    ///   Enrollments        (the header)  : EnrollmentID, StudentID, SectionID,
    ///                                      SchoolYear, Semester, DateEnrolled,
    ///                                      EnrollmentStatus (Enrolled/Dropped/Completed)
    ///   EnrollmentDetails  (the lines)   : DetailID, EnrollmentID, ScheduleID
    ///
    /// NEW on this screen:
    ///   - a grid with CHECKBOXES (tick the classes to take)
    ///   - a SQL TRANSACTION: the header and all detail rows are saved together;
    ///     if anything fails, NOTHING is saved (no half-saved enrollment)
    ///   - rules: one enrollment per student per term, section capacity,
    ///     no time conflicts between the ticked classes
    /// </summary>
    public partial class ucEnrollment : UserControl
    {
        // 0 = "New" mode; otherwise the EnrollmentID being edited.
        private int selectedEnrollmentId = 0;

        public ucEnrollment()
        {
            InitializeComponent();
        }

        private void ucEnrollment_Load(object sender, EventArgs e)
        {
            AppTheme.StyleGrid(dgvEnrollments);
            AppTheme.StyleGrid(dgvClasses);
            dgvClasses.ReadOnly = false;   // the checkbox column must be clickable

            cboFilterStatus.SelectedIndex = 0;   // "All"
            LoadStudentDropdown();
            ClearForm();
            LoadEnrollments();
        }

        // =====================================================================
        //  Dropdowns
        // =====================================================================

        /// <summary>
        /// All students, shown as "2026-0001 - Dela Cruz, Juan (BSIT 1)".
        /// ProgramID and AcademicStatus are kept in the table (not shown)
        /// because we need them later.
        /// </summary>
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

        /// <summary>
        /// Only the sections of the student's PROGRAM (a BSIT student can't
        /// join a BSCS section). keepSectionId: when editing, also include the
        /// enrollment's current section so it can still be shown.
        /// </summary>
        private void LoadSectionDropdown(int programId, int keepSectionId)
        {
            DataTable sections = DatabaseHelper.ExecuteQuery(
                "SELECT sec.SectionID, sec.SchoolYear, sec.Semester, sec.MaxCapacity, " +
                "       p.ProgramCode + ' ' + sec.SectionName + " +
                "       ' (' + sec.SchoolYear + ', ' + sec.Semester + ')' AS Display " +
                "FROM Sections sec INNER JOIN Programs p ON sec.ProgramID = p.ProgramID " +
                "WHERE sec.ProgramID = @ProgramID OR sec.SectionID = @Keep " +
                "ORDER BY sec.SchoolYear DESC, sec.Semester, sec.SectionName",
                new[]
                {
                    new SqlParameter("@ProgramID", programId),
                    new SqlParameter("@Keep", keepSectionId)
                });

            cboSection.DataSource = sections;
            cboSection.DisplayMember = "Display";
            cboSection.ValueMember = "SectionID";
            cboSection.SelectedIndex = -1;
        }

        private void cboStudent_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DataRowView student = cboStudent.SelectedItem as DataRowView;
            if (student == null) return;

            // New student picked -> show only the sections of their program.
            LoadSectionDropdown(Convert.ToInt32(student["ProgramID"]), 0);
            ShowSectionInfo();
            LoadClasses(0, 0);

            if (cboSection.Items.Count == 0)
                lblTerm.Text = "No sections yet for this student's program.";
        }

        private void cboSection_SelectionChangeCommitted(object sender, EventArgs e)
        {
            ShowSectionInfo();
            LoadClasses(SelectedSectionId(), selectedEnrollmentId);
        }

        /// <summary>Shows the section's term and how many slots are used.</summary>
        private void ShowSectionInfo()
        {
            DataRowView section = cboSection.SelectedItem as DataRowView;
            if (section == null)
            {
                lblTerm.Text = "Term: -";
                lblSlots.Text = "Slots used: -";
                return;
            }

            lblTerm.Text = "Term: " + section["SchoolYear"] + "  •  " + section["Semester"];

            object used = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Enrollments WHERE SectionID = @SectionID AND EnrollmentStatus = 'Enrolled'",
                new[] { new SqlParameter("@SectionID", Convert.ToInt32(section["SectionID"])) });

            lblSlots.Text = "Slots used: " + Convert.ToInt32(used ?? 0) + " / " + section["MaxCapacity"];
        }

        // =====================================================================
        //  The classes grid (with checkboxes)
        // =====================================================================

        /// <summary>
        /// Loads every class scheduled for the section.
        /// The "Take" column (true/false) becomes a CHECKBOX in the grid.
        ///   - New enrollment  : every class starts ticked.
        ///   - Editing         : ticked only if the student already has it.
        /// </summary>
        private void LoadClasses(int sectionId, int enrollmentId)
        {
            string query =
                "SELECT CAST(CASE WHEN @EnrollmentID = 0 THEN 1 " +
                "                 WHEN EXISTS (SELECT 1 FROM EnrollmentDetails d " +
                "                              WHERE d.EnrollmentID = @EnrollmentID AND d.ScheduleID = cs.ScheduleID) THEN 1 " +
                "                 ELSE 0 END AS BIT) AS [Take], " +
                "       cs.ScheduleID, cs.SubjectID, cs.TimeStart, cs.TimeEnd, " +
                "       sub.SubjectCode AS [Subject], sub.SubjectTitle AS [Title], sub.Units, " +
                "       cs.DayOfWeek AS [Day], " +
                "       FORMAT(CAST(cs.TimeStart AS DATETIME), 'hh:mm tt') + ' - ' + " +
                "       FORMAT(CAST(cs.TimeEnd AS DATETIME), 'hh:mm tt') AS [Time], " +
                "       cs.Room, " +
                "       i.LastName + ', ' + i.FirstName AS [Instructor] " +
                "FROM ClassSchedules cs " +
                "INNER JOIN Subjects sub  ON cs.SubjectID = sub.SubjectID " +
                "INNER JOIN Instructors i ON cs.InstructorID = i.InstructorID " +
                "WHERE cs.SectionID = @SectionID " +
                "ORDER BY CASE cs.DayOfWeek WHEN 'Monday' THEN 1 WHEN 'Tuesday' THEN 2 WHEN 'Wednesday' THEN 3 " +
                "                           WHEN 'Thursday' THEN 4 WHEN 'Friday' THEN 5 ELSE 6 END, cs.TimeStart";

            dgvClasses.DataSource = DatabaseHelper.ExecuteQuery(query, new[]
            {
                new SqlParameter("@SectionID", sectionId),
                new SqlParameter("@EnrollmentID", enrollmentId)
            });

            foreach (string col in new[] { "ScheduleID", "SubjectID", "TimeStart", "TimeEnd" })
                if (dgvClasses.Columns.Contains(col))
                    dgvClasses.Columns[col].Visible = false;

            if (dgvClasses.Columns.Contains("Take"))
            {
                // Only the checkbox can be changed; everything else is read-only.
                foreach (DataGridViewColumn col in dgvClasses.Columns)
                    col.ReadOnly = col.Name != "Take";

                dgvClasses.Columns["Take"].FillWeight = 40;
                dgvClasses.Columns["Subject"].FillWeight = 70;
                dgvClasses.Columns["Title"].FillWeight = 140;
                dgvClasses.Columns["Units"].FillWeight = 45;
                dgvClasses.Columns["Day"].FillWeight = 75;
                dgvClasses.Columns["Time"].FillWeight = 130;
                dgvClasses.Columns["Room"].FillWeight = 55;
                dgvClasses.Columns["Instructor"].FillWeight = 100;
            }

            if (sectionId != 0 && dgvClasses.Rows.Count == 0)
                lblClassesTitle.Text = "Classes in Section  (none yet - add them in Class Schedules first)";
            else
                lblClassesTitle.Text = "Classes in Section  (tick the classes to take)";

            UpdateSummary();
        }

        // A checkbox click normally waits until you leave the cell.
        // CommitEdit makes the tick count immediately.
        private void dgvClasses_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvClasses.IsCurrentCellDirty)
                dgvClasses.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgvClasses_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            UpdateSummary();
        }

        private void dgvClasses_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvClasses.ClearSelection();
        }

        /// <summary>The rows of the classes grid whose box is ticked.</summary>
        private List<DataRow> CheckedClasses()
        {
            List<DataRow> result = new List<DataRow>();
            DataTable table = dgvClasses.DataSource as DataTable;
            if (table == null || !table.Columns.Contains("Take")) return result;

            foreach (DataRow row in table.Rows)
                if (row["Take"] != DBNull.Value && Convert.ToBoolean(row["Take"]))
                    result.Add(row);
            return result;
        }

        /// <summary>
        /// "3 subject(s), 9.0 units". A subject that meets twice a week
        /// (2 schedule rows) is counted ONCE.
        /// </summary>
        private void UpdateSummary()
        {
            Dictionary<int, decimal> subjects = new Dictionary<int, decimal>();
            foreach (DataRow row in CheckedClasses())
                subjects[Convert.ToInt32(row["SubjectID"])] = Convert.ToDecimal(row["Units"]);

            decimal units = 0;
            foreach (decimal u in subjects.Values) units += u;

            lblSummary.Text = subjects.Count + " subject(s), " + units.ToString("0.0") + " units";
        }

        // =====================================================================
        //  READ - the enrollments list
        // =====================================================================
        private void LoadEnrollments()
        {
            string search = txtSearch.Text.Trim();
            string status = cboFilterStatus.SelectedIndex <= 0 ? "" : cboFilterStatus.SelectedItem.ToString();

            // Subjects / Units are SUBQUERIES: they count the detail rows of
            // each enrollment (a subject meeting twice a week counts once).
            string query =
                "SELECT e.EnrollmentID, e.StudentID, e.SectionID, " +
                "       s.StudentNo AS [Student No], " +
                "       s.LastName + ', ' + s.FirstName AS [Student], " +
                "       p.ProgramCode + ' ' + sec.SectionName AS [Section], " +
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
                "INNER JOIN Students s   ON e.StudentID = s.StudentID " +
                "INNER JOIN Sections sec ON e.SectionID = sec.SectionID " +
                "INNER JOIN Programs p   ON sec.ProgramID = p.ProgramID " +
                "WHERE (@Status = '' OR e.EnrollmentStatus = @Status) " +
                "  AND (@Search = '' OR s.StudentNo LIKE @Like OR s.LastName LIKE @Like " +
                "       OR s.FirstName LIKE @Like OR sec.SectionName LIKE @Like " +
                "       OR p.ProgramCode LIKE @Like OR e.SchoolYear LIKE @Like) " +
                "ORDER BY e.SchoolYear DESC, e.Semester DESC, s.LastName, s.FirstName";

            dgvEnrollments.DataSource = DatabaseHelper.ExecuteQuery(query, new[]
            {
                new SqlParameter("@Status", status),
                new SqlParameter("@Search", search),
                new SqlParameter("@Like", "%" + search + "%")
            });

            foreach (string col in new[] { "EnrollmentID", "StudentID", "SectionID" })
                if (dgvEnrollments.Columns.Contains(col))
                    dgvEnrollments.Columns[col].Visible = false;

            if (dgvEnrollments.Columns.Contains("Student"))
            {
                dgvEnrollments.Columns["Student No"].FillWeight = 85;
                dgvEnrollments.Columns["Student"].FillWeight = 130;
                dgvEnrollments.Columns["Section"].FillWeight = 85;
                dgvEnrollments.Columns["School Year"].FillWeight = 80;
                dgvEnrollments.Columns["Semester"].FillWeight = 95;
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

        // =====================================================================
        //  Row click -> "Edit" mode
        // =====================================================================
        private void dgvEnrollments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvEnrollments.Rows[e.RowIndex];
            selectedEnrollmentId = Convert.ToInt32(row.Cells["EnrollmentID"].Value);
            int studentId = Convert.ToInt32(row.Cells["StudentID"].Value);
            int sectionId = Convert.ToInt32(row.Cells["SectionID"].Value);

            // Order matters: student FIRST, then the student's sections,
            // then pick the section, then load its classes.
            cboStudent.SelectedValue = studentId;
            DataRowView student = cboStudent.SelectedItem as DataRowView;
            int programId = student == null ? 0 : Convert.ToInt32(student["ProgramID"]);

            LoadSectionDropdown(programId, sectionId);
            cboSection.SelectedValue = sectionId;
            ShowSectionInfo();
            LoadClasses(sectionId, selectedEnrollmentId);

            cboStatus.SelectedItem = row.Cells["Status"].Value.ToString();

            SetEditMode(true);
        }

        // =====================================================================
        //  CREATE
        // =====================================================================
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
                    // 1) The header row. SCOPE_IDENTITY() gives back the new EnrollmentID.
                    SqlCommand header = new SqlCommand(
                        "INSERT INTO Enrollments (StudentID, SectionID, SchoolYear, Semester, EnrollmentStatus) " +
                        "VALUES (@StudentID, @SectionID, @SchoolYear, @Semester, @Status); " +
                        "SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, tx);
                    header.Parameters.AddRange(HeaderParameters());
                    int newId = (int)header.ExecuteScalar();

                    // 2) One detail row per ticked class.
                    InsertDetails(conn, tx, newId, scheduleIds);

                    tx.Commit();   // everything worked -> save it all
                }
                catch (SqlException ex)
                {
                    tx.Rollback();   // something failed -> save nothing
                    ShowDbError(ex);
                    return;
                }
            }

            MessageBox.Show("Student enrolled successfully.\n\n" + cboStudent.Text + "\n" +
                            cboSection.Text + "\n" + lblSummary.Text,
                "SUBAY", MessageBoxButtons.OK, MessageBoxIcon.Information);
            AfterSave();
        }

        // =====================================================================
        //  UPDATE
        // =====================================================================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedEnrollmentId == 0) return;
            if (!ValidateInput()) return;

            List<int> scheduleIds = CheckedScheduleIds();

            // Un-ticking a class deletes its detail row. Don't allow that if the
            // class already has grades or attendance (that history would be lost).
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
                    // 1) Update the header.
                    SqlCommand header = new SqlCommand(
                        "UPDATE Enrollments SET SectionID = @SectionID, SchoolYear = @SchoolYear, " +
                        "       Semester = @Semester, EnrollmentStatus = @Status " +
                        "WHERE EnrollmentID = @ID", conn, tx);
                    header.Parameters.AddRange(HeaderParameters());
                    header.ExecuteNonQuery();

                    // 2) Delete the details of classes that were UN-ticked.
                    SqlCommand remove = new SqlCommand(
                        "DELETE FROM EnrollmentDetails WHERE EnrollmentID = @ID AND ScheduleID NOT IN (" +
                        InList(scheduleIds) + ")", conn, tx);
                    remove.Parameters.AddWithValue("@ID", selectedEnrollmentId);
                    remove.Parameters.AddRange(InListParameters(scheduleIds));
                    remove.ExecuteNonQuery();

                    // 3) Add details for newly ticked classes (existing ones are skipped).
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

        // =====================================================================
        //  DELETE
        // =====================================================================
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
                                cboStudent.Text + "\n" + cboSection.Text,
                    "SUBAY - Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            // EnrollmentDetails rows are removed automatically (ON DELETE CASCADE).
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

        // =====================================================================
        //  Validation
        // =====================================================================
        private bool ValidateInput()
        {
            DataRowView student = cboStudent.SelectedItem as DataRowView;
            if (student == null)
                return Warn("Please choose a Student.", cboStudent);

            // Only Active / Irregular students may be enrolled (checked for NEW enrollments).
            string academicStatus = student["AcademicStatus"].ToString();
            if (selectedEnrollmentId == 0 && academicStatus != "Active" && academicStatus != "Irregular")
                return Warn("This student is " + academicStatus + " and can't be enrolled.\n" +
                            "Change the student's Academic Status in the Students screen first.", cboStudent);

            DataRowView section = cboSection.SelectedItem as DataRowView;
            if (section == null)
                return Warn("Please choose a Section.", cboSection);

            if (cboStatus.SelectedIndex < 0)
                return Warn("Please choose a Status.", cboStatus);

            List<DataRow> picked = CheckedClasses();
            if (dgvClasses.Rows.Count == 0)
                return Warn("This section has no classes yet.\nAdd them in the Class Schedules screen first.", cboSection);
            if (picked.Count == 0)
                return Warn("Please tick at least one class on the right.", dgvClasses);

            // Time conflicts between the ticked classes (same day + overlapping time).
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
                                    a["Subject"] + "  " + a["Day"] + " " + a["Time"] + "\n" +
                                    b["Subject"] + "  " + b["Day"] + " " + b["Time"] + "\n\n" +
                                    "Untick one of them.", dgvClasses);
                }
            }

            int studentId = Convert.ToInt32(student["StudentID"]);
            int sectionId = Convert.ToInt32(section["SectionID"]);

            // One enrollment per student per term (matches UQ_Student_Enrollment).
            object duplicate = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Enrollments " +
                "WHERE StudentID = @StudentID AND SchoolYear = @SchoolYear AND Semester = @Semester " +
                "  AND EnrollmentID <> @ID",
                new[]
                {
                    new SqlParameter("@StudentID", studentId),
                    new SqlParameter("@SchoolYear", section["SchoolYear"].ToString()),
                    new SqlParameter("@Semester", section["Semester"].ToString()),
                    new SqlParameter("@ID", selectedEnrollmentId)
                });
            if (Convert.ToInt32(duplicate ?? 0) > 0)
                return Warn("This student is already enrolled for " + section["SchoolYear"] + ", " +
                            section["Semester"] + ".\nFind that enrollment in the list and edit it instead.", cboSection);

            // Capacity: only students with status "Enrolled" take up a slot.
            if (cboStatus.SelectedItem.ToString() == "Enrolled")
            {
                object used = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Enrollments " +
                    "WHERE SectionID = @SectionID AND EnrollmentStatus = 'Enrolled' AND EnrollmentID <> @ID",
                    new[]
                    {
                        new SqlParameter("@SectionID", sectionId),
                        new SqlParameter("@ID", selectedEnrollmentId)
                    });
                int max = Convert.ToInt32(section["MaxCapacity"]);
                if (Convert.ToInt32(used ?? 0) >= max)
                    return Warn("This section is FULL (" + max + " / " + max + ").\n" +
                                "Choose another section, or raise its Max Capacity in the Sections screen.", cboSection);
            }

            return true;
        }

        // =====================================================================
        //  Helpers
        // =====================================================================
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

        private int SelectedSectionId()
        {
            return cboSection.SelectedValue == null ? 0 : Convert.ToInt32(cboSection.SelectedValue);
        }

        private List<int> CheckedScheduleIds()
        {
            List<int> ids = new List<int>();
            foreach (DataRow row in CheckedClasses())
                ids.Add(Convert.ToInt32(row["ScheduleID"]));
            return ids;
        }

        /// <summary>Parameters for the Enrollments header (INSERT and UPDATE).</summary>
        private SqlParameter[] HeaderParameters()
        {
            DataRowView section = (DataRowView)cboSection.SelectedItem;
            return new[]
            {
                new SqlParameter("@ID", selectedEnrollmentId),
                new SqlParameter("@StudentID", Convert.ToInt32(cboStudent.SelectedValue)),
                new SqlParameter("@SectionID", Convert.ToInt32(section["SectionID"])),
                new SqlParameter("@SchoolYear", section["SchoolYear"].ToString()),
                new SqlParameter("@Semester", section["Semester"].ToString()),
                new SqlParameter("@Status", cboStatus.SelectedItem.ToString())
            };
        }

        /// <summary>
        /// Adds one EnrollmentDetails row per ScheduleID, skipping ones that
        /// already exist (so it is safe to use when updating).
        /// </summary>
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

        // "NOT IN (@S0, @S1, @S2)" - one parameter per ID (still safe from SQL injection).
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

        /// <summary>
        /// Subject codes of classes this enrollment has, that are NOT ticked
        /// anymore, AND already have grades or attendance. Empty text = none.
        /// </summary>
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
            cboSection.DataSource = null;
            cboSection.Items.Clear();
            ShowSectionInfo();
            LoadClasses(0, 0);   // empty grid until a section is chosen
            cboStatus.SelectedIndex = 0;   // Enrolled
            dgvEnrollments.ClearSelection();
            SetEditMode(false);
            cboStudent.Focus();
        }

        private void SetEditMode(bool editing)
        {
            AppTheme.SetButtonEnabled(btnEnroll, !editing, AppTheme.ButtonAdd);
            AppTheme.SetButtonEnabled(btnUpdate, editing, AppTheme.ButtonUpdate);
            AppTheme.SetButtonEnabled(btnDelete, editing, AppTheme.ButtonDelete);

            // The student can't be changed on an existing enrollment
            // (delete it and enroll the right student instead).
            cboStudent.Enabled = !editing;
            lblFormTitle.Text = editing ? "Edit Enrollment" : "New Enrollment";
        }
    }
}
