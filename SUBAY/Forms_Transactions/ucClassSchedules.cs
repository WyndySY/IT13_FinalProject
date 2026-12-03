using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using SUBAY.DataAccess;
using SUBAY.Helpers;

namespace SUBAY.Forms_Transactions
{
    /// <summary>
    /// Class Schedules screen: which SUBJECT a SECTION takes, taught by which
    /// INSTRUCTOR, on which DAY, at what TIME, in which ROOM.
    /// Works with the "ClassSchedules" table:
    ///   ScheduleID (auto), SectionID, SubjectID, InstructorID,
    ///   DayOfWeek, TimeStart (TIME), TimeEnd (TIME), Room
    ///   CHECK (TimeEnd > TimeStart)
    ///
    /// One row = one meeting. A subject that meets Mon AND Wed = 2 rows.
    ///
    /// NEW on this screen:
    ///   - three dropdowns from three tables (Sections, Subjects, Instructors)
    ///   - the Subject list CHANGES when you pick a Section
    ///   - CONFLICT CHECKING: no overlapping times for the same section,
    ///     the same instructor, or the same room (in the same term)
    ///   - a dropdown FILTER above the list
    /// </summary>
    public partial class ucClassSchedules : UserControl
    {
        // 0 = "Add" mode; otherwise the ScheduleID being edited.
        private int selectedScheduleId = 0;

        public ucClassSchedules()
        {
            InitializeComponent();
        }

        private void ucClassSchedules_Load(object sender, EventArgs e)
        {
            AppTheme.StyleGrid(dgvSchedules);
            LoadSectionDropdowns();
            LoadInstructorDropdown();
            LoadRoomDropdown();
            ClearForm();
            LoadSchedules();
        }

        // =====================================================================
        //  Dropdowns
        // =====================================================================

        /// <summary>
        /// Fills BOTH section dropdowns: the one in the form, and the filter
        /// above the list (which also has an "All Sections" choice).
        /// SchoolYear and Semester are kept in the table because the conflict
        /// check needs them.
        /// </summary>
        private void LoadSectionDropdowns()
        {
            DataTable sections = DatabaseHelper.ExecuteQuery(
                "SELECT sec.SectionID, sec.ProgramID, sec.SchoolYear, sec.Semester, " +
                "       p.ProgramCode + ' ' + sec.SectionName + " +
                "       ' (' + sec.SchoolYear + ', ' + sec.Semester + ')' AS Display " +
                "FROM Sections sec INNER JOIN Programs p ON sec.ProgramID = p.ProgramID " +
                "ORDER BY sec.SchoolYear DESC, p.ProgramCode, sec.SectionName");

            cboSection.DataSource = sections;
            cboSection.DisplayMember = "Display";
            cboSection.ValueMember = "SectionID";
            cboSection.SelectedIndex = -1;

            // Filter dropdown = a COPY of the same rows + "All Sections" on top.
            DataTable filter = sections.Copy();
            DataRow all = filter.NewRow();
            all["SectionID"] = 0;
            all["Display"] = "All Sections";
            filter.Rows.InsertAt(all, 0);

            cboFilterSection.DataSource = filter;
            cboFilterSection.DisplayMember = "Display";
            cboFilterSection.ValueMember = "SectionID";
            cboFilterSection.SelectedIndex = 0;
        }

        /// <summary>
        /// Shows only subjects that belong to the chosen section's PROGRAM and
        /// SEMESTER (a BSIT 1st-semester section can't take a BSCS subject).
        /// keepSubjectId: when editing, also include the schedule's current
        /// subject so it can still be displayed.
        /// </summary>
        private void LoadSubjectDropdown(int keepSubjectId)
        {
            DataRowView section = cboSection.SelectedItem as DataRowView;
            if (section == null)
            {
                cboSubject.DataSource = null;
                cboSubject.Items.Clear();
                return;
            }

            DataTable subjects = DatabaseHelper.ExecuteQuery(
                "SELECT SubjectID, " +
                "       SubjectCode + ' - ' + SubjectTitle + ' (' + CAST(Units AS VARCHAR(5)) + ' units)' AS Display " +
                "FROM Subjects " +
                "WHERE (ProgramID = @ProgramID AND Semester = @Semester) OR SubjectID = @Keep " +
                "ORDER BY YearLevel, SubjectCode",
                new[]
                {
                    new SqlParameter("@ProgramID", Convert.ToInt32(section["ProgramID"])),
                    new SqlParameter("@Semester", section["Semester"].ToString()),
                    new SqlParameter("@Keep", keepSubjectId)
                });

            cboSubject.DataSource = subjects;
            cboSubject.DisplayMember = "Display";
            cboSubject.ValueMember = "SubjectID";
            cboSubject.SelectedIndex = -1;
        }

        private void LoadInstructorDropdown()
        {
            DataTable instructors = DatabaseHelper.ExecuteQuery(
                "SELECT InstructorID, Status, " +
                "       LastName + ', ' + FirstName + ' - ' + Department + " +
                "       CASE WHEN Status = 'Inactive' THEN ' (Inactive)' ELSE '' END AS Display " +
                "FROM Instructors ORDER BY LastName, FirstName");

            cboInstructor.DataSource = instructors;
            cboInstructor.DisplayMember = "Display";
            cboInstructor.ValueMember = "InstructorID";
            cboInstructor.SelectedIndex = -1;
        }

        /// <summary>Rooms already used, as suggestions. A new room can be typed.</summary>
        private void LoadRoomDropdown()
        {
            string typed = cboRoom.Text;
            DataTable rooms = DatabaseHelper.ExecuteQuery(
                "SELECT DISTINCT Room FROM ClassSchedules ORDER BY Room");

            cboRoom.Items.Clear();
            foreach (DataRow row in rooms.Rows)
                cboRoom.Items.Add(row["Room"].ToString());
            cboRoom.Text = typed;
        }

        private void cboSection_SelectionChangeCommitted(object sender, EventArgs e)
        {
            // A different section may have a different program/semester,
            // so the subject list must be refreshed.
            LoadSubjectDropdown(0);
        }

        // =====================================================================
        //  READ
        // =====================================================================
        private void LoadSchedules()
        {
            string search = txtSearch.Text.Trim();
            int filterSectionId = cboFilterSection.SelectedValue == null
                ? 0 : Convert.ToInt32(cboFilterSection.SelectedValue);

            // FORMAT(... 'hh:mm tt') turns 07:30:00 into "07:30 AM".
            // The CASE in ORDER BY sorts days Monday -> Saturday instead of A -> Z.
            string query =
                "SELECT cs.ScheduleID, cs.SectionID, cs.SubjectID, cs.InstructorID, cs.TimeStart, cs.TimeEnd, " +
                "       p.ProgramCode + ' ' + sec.SectionName AS [Section], " +
                "       sub.SubjectCode AS [Subject], " +
                "       i.LastName + ', ' + i.FirstName AS [Instructor], " +
                "       cs.DayOfWeek AS [Day], " +
                "       FORMAT(CAST(cs.TimeStart AS DATETIME), 'hh:mm tt') + ' - ' + " +
                "       FORMAT(CAST(cs.TimeEnd AS DATETIME), 'hh:mm tt') AS [Time], " +
                "       cs.Room " +
                "FROM ClassSchedules cs " +
                "INNER JOIN Sections sec   ON cs.SectionID = sec.SectionID " +
                "INNER JOIN Programs p     ON sec.ProgramID = p.ProgramID " +
                "INNER JOIN Subjects sub   ON cs.SubjectID = sub.SubjectID " +
                "INNER JOIN Instructors i  ON cs.InstructorID = i.InstructorID " +
                "WHERE (@SectionID = 0 OR cs.SectionID = @SectionID) " +
                "  AND (@Search = '' OR sub.SubjectCode LIKE @Like OR sub.SubjectTitle LIKE @Like " +
                "       OR i.LastName LIKE @Like OR i.FirstName LIKE @Like " +
                "       OR cs.Room LIKE @Like OR cs.DayOfWeek LIKE @Like) " +
                "ORDER BY sec.SchoolYear DESC, p.ProgramCode, sec.SectionName, " +
                "         CASE cs.DayOfWeek WHEN 'Monday' THEN 1 WHEN 'Tuesday' THEN 2 WHEN 'Wednesday' THEN 3 " +
                "                           WHEN 'Thursday' THEN 4 WHEN 'Friday' THEN 5 ELSE 6 END, " +
                "         cs.TimeStart";

            SqlParameter[] parameters =
            {
                new SqlParameter("@SectionID", filterSectionId),
                new SqlParameter("@Search", search),
                new SqlParameter("@Like", "%" + search + "%")
            };

            dgvSchedules.DataSource = DatabaseHelper.ExecuteQuery(query, parameters);

            foreach (string col in new[] { "ScheduleID", "SectionID", "SubjectID", "InstructorID", "TimeStart", "TimeEnd" })
                if (dgvSchedules.Columns.Contains(col))
                    dgvSchedules.Columns[col].Visible = false;

            if (dgvSchedules.Columns.Contains("Section"))
            {
                dgvSchedules.Columns["Section"].FillWeight = 85;
                dgvSchedules.Columns["Subject"].FillWeight = 70;
                dgvSchedules.Columns["Instructor"].FillWeight = 110;
                dgvSchedules.Columns["Day"].FillWeight = 75;
                dgvSchedules.Columns["Time"].FillWeight = 130;
                dgvSchedules.Columns["Room"].FillWeight = 60;
            }

            lblCount.Text = dgvSchedules.Rows.Count + " record(s)";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadSchedules();
        }

        private void cboFilterSection_SelectionChangeCommitted(object sender, EventArgs e)
        {
            LoadSchedules();
        }

        private void dgvSchedules_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvSchedules.ClearSelection();
        }

        // =====================================================================
        //  Row click -> "Edit" mode
        // =====================================================================
        private void dgvSchedules_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvSchedules.Rows[e.RowIndex];

            selectedScheduleId = Convert.ToInt32(row.Cells["ScheduleID"].Value);
            int subjectId = Convert.ToInt32(row.Cells["SubjectID"].Value);

            // Order matters: pick the section FIRST, then load its subjects,
            // THEN pick the subject.
            cboSection.SelectedValue = Convert.ToInt32(row.Cells["SectionID"].Value);
            LoadSubjectDropdown(subjectId);
            cboSubject.SelectedValue = subjectId;

            cboInstructor.SelectedValue = Convert.ToInt32(row.Cells["InstructorID"].Value);
            cboDay.SelectedItem = row.Cells["Day"].Value.ToString();
            cboRoom.Text = row.Cells["Room"].Value.ToString();

            // TIME columns come back as TimeSpan; the pickers need a DateTime.
            dtpTimeStart.Value = DateTime.Today.Add((TimeSpan)row.Cells["TimeStart"].Value);
            dtpTimeEnd.Value = DateTime.Today.Add((TimeSpan)row.Cells["TimeEnd"].Value);

            SetEditMode(true);
        }

        // =====================================================================
        //  CREATE
        // =====================================================================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            string query =
                "INSERT INTO ClassSchedules (SectionID, SubjectID, InstructorID, DayOfWeek, TimeStart, TimeEnd, Room) " +
                "VALUES (@SectionID, @SubjectID, @InstructorID, @Day, @Start, @End, @Room)";

            if (DatabaseHelper.ExecuteNonQuery(query, BuildParameters()) > 0)
            {
                MessageBox.Show("Schedule added successfully.", "SUBAY",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                AfterSave();
            }
        }

        // =====================================================================
        //  UPDATE
        // =====================================================================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedScheduleId == 0) return;
            if (!ValidateInput()) return;

            string query =
                "UPDATE ClassSchedules SET SectionID = @SectionID, SubjectID = @SubjectID, " +
                "       InstructorID = @InstructorID, DayOfWeek = @Day, TimeStart = @Start, " +
                "       TimeEnd = @End, Room = @Room " +
                "WHERE ScheduleID = @ID";

            if (DatabaseHelper.ExecuteNonQuery(query, BuildParameters()) > 0)
            {
                MessageBox.Show("Schedule updated successfully.", "SUBAY",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                AfterSave();
            }
        }

        // =====================================================================
        //  DELETE
        // =====================================================================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedScheduleId == 0) return;

            // Schedules are linked to EnrollmentDetails (students enrolled in this class).
            object usage = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM EnrollmentDetails WHERE ScheduleID = @ID",
                new[] { new SqlParameter("@ID", selectedScheduleId) });

            if (usage == null) return;

            if (Convert.ToInt32(usage) > 0)
            {
                MessageBox.Show(
                    "This schedule cannot be deleted because " + usage + " student(s) are enrolled in it.",
                    "SUBAY - Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete this schedule?\n\n" + DescribeForm() + "\n\nThis cannot be undone.",
                    "SUBAY - Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            if (DatabaseHelper.ExecuteNonQuery("DELETE FROM ClassSchedules WHERE ScheduleID = @ID",
                    new[] { new SqlParameter("@ID", selectedScheduleId) }) > 0)
            {
                MessageBox.Show("Schedule deleted.", "SUBAY",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (cboSection.Items.Count == 0)
            {
                MessageBox.Show("There are no sections yet.\nPlease add a Section first (Sections screen).",
                    "SUBAY - No Sections", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            // ---- Required fields ----
            if (cboSection.SelectedIndex < 0)
                return Warn("Please choose a Section.", cboSection);

            if (cboSubject.Items.Count == 0)
                return Warn("There are no subjects for this section's program and semester.\n" +
                            "Add one first in the Subjects screen.", cboSection);
            if (cboSubject.SelectedIndex < 0)
                return Warn("Please choose a Subject.", cboSubject);

            if (cboInstructor.SelectedIndex < 0)
                return Warn("Please choose an Instructor.", cboInstructor);

            DataRowView instructor = (DataRowView)cboInstructor.SelectedItem;
            if (instructor["Status"].ToString() != "Active")
                return Warn("This instructor is Inactive. Please choose an active instructor.", cboInstructor);

            if (cboDay.SelectedIndex < 0)
                return Warn("Please choose a Day.", cboDay);
            if (RoomText() == "")
                return Warn("Please enter or choose a Room.", cboRoom);
            if (RoomText().Length > 30)
                return Warn("Room must be 30 characters or less.", cboRoom);

            // ---- Time range: CHECK (TimeEnd > TimeStart) ----
            TimeSpan start = StartTime();
            TimeSpan end = EndTime();
            if (end <= start)
                return Warn("Time End must be later than Time Start.", dtpTimeEnd);
            if ((end - start).TotalMinutes < 30)
                return Warn("A class must be at least 30 minutes long.", dtpTimeEnd);

            // ---- Conflicts (no overlapping times) ----
            string conflict =
                FindConflict("cs.SectionID = @SectionID", "section") ??
                FindConflict("cs.InstructorID = @InstructorID", "instructor") ??
                FindConflict("cs.Room = @Room", "room");

            if (conflict != null)
            {
                MessageBox.Show(conflict, "SUBAY - Schedule Conflict",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        /// <summary>
        /// Looks for an existing schedule that OVERLAPS the one in the form.
        ///
        /// Two time ranges overlap when:   existingStart < newEnd  AND  existingEnd > newStart
        ///   e.g. 8:00-9:30 and 9:00-10:00 overlap  (8:00 < 10:00 and 9:30 > 9:00)
        ///        8:00-9:00 and 9:00-10:00 do NOT    (9:00 > 9:00 is false) -> back-to-back is OK
        ///
        /// Only schedules on the SAME DAY and in the SAME school year + semester count.
        /// "extraCondition" says WHAT must be shared: the section, the instructor, or the room.
        /// Returns a message describing the conflict, or null if there is none.
        /// </summary>
        private string FindConflict(string extraCondition, string kind)
        {
            DataRowView section = (DataRowView)cboSection.SelectedItem;

            string query =
                "SELECT TOP 1 sub.SubjectCode, p.ProgramCode + ' ' + sec.SectionName AS SectionName, " +
                "       i.FirstName + ' ' + i.LastName AS InstructorName, cs.Room, cs.DayOfWeek, " +
                "       FORMAT(CAST(cs.TimeStart AS DATETIME), 'hh:mm tt') + ' - ' + " +
                "       FORMAT(CAST(cs.TimeEnd AS DATETIME), 'hh:mm tt') AS TimeRange " +
                "FROM ClassSchedules cs " +
                "INNER JOIN Sections sec  ON cs.SectionID = sec.SectionID " +
                "INNER JOIN Programs p    ON sec.ProgramID = p.ProgramID " +
                "INNER JOIN Subjects sub  ON cs.SubjectID = sub.SubjectID " +
                "INNER JOIN Instructors i ON cs.InstructorID = i.InstructorID " +
                "WHERE cs.ScheduleID <> @ID " +                       // ignore the row being edited
                "  AND cs.DayOfWeek = @Day " +
                "  AND cs.TimeStart < @End AND cs.TimeEnd > @Start " +  // the overlap rule
                "  AND sec.SchoolYear = @SchoolYear AND sec.Semester = @Semester " +
                "  AND " + extraCondition;

            SqlParameter[] parameters = BuildParameters();
            Array.Resize(ref parameters, parameters.Length + 2);
            parameters[parameters.Length - 2] = new SqlParameter("@SchoolYear", section["SchoolYear"].ToString());
            parameters[parameters.Length - 1] = new SqlParameter("@Semester", section["Semester"].ToString());

            DataTable found = DatabaseHelper.ExecuteQuery(query, parameters);
            if (found.Rows.Count == 0) return null;

            DataRow r = found.Rows[0];
            string when = r["DayOfWeek"] + ", " + r["TimeRange"];

            switch (kind)
            {
                case "section":
                    return "Schedule conflict for the SECTION:\n\n" +
                           r["SectionName"] + " already has " + r["SubjectCode"] + " on " + when + ".";
                case "instructor":
                    return "Schedule conflict for the INSTRUCTOR:\n\n" +
                           r["InstructorName"] + " is already teaching " + r["SubjectCode"] +
                           " (" + r["SectionName"] + ") on " + when + ".";
                default:
                    return "Schedule conflict for the ROOM:\n\n" +
                           "Room " + r["Room"] + " is already used by " + r["SubjectCode"] +
                           " (" + r["SectionName"] + ") on " + when + ".";
            }
        }

        private bool Warn(string message, Control focusControl)
        {
            MessageBox.Show(message, "SUBAY - Check Input",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            focusControl.Focus();
            return false;
        }

        // Rooms are saved in CAPITALS so "rm 101" and "RM 101" count as the same room.
        private string RoomText() { return cboRoom.Text.Trim().ToUpper(); }

        // Only hours and minutes matter (seconds are dropped).
        private TimeSpan StartTime() { return new TimeSpan(dtpTimeStart.Value.Hour, dtpTimeStart.Value.Minute, 0); }
        private TimeSpan EndTime()   { return new TimeSpan(dtpTimeEnd.Value.Hour, dtpTimeEnd.Value.Minute, 0); }

        private SqlParameter[] BuildParameters()
        {
            // TIME columns need SqlDbType.Time and a TimeSpan value.
            SqlParameter start = new SqlParameter("@Start", SqlDbType.Time) { Value = StartTime() };
            SqlParameter end = new SqlParameter("@End", SqlDbType.Time) { Value = EndTime() };

            return new[]
            {
                new SqlParameter("@ID", selectedScheduleId),
                new SqlParameter("@SectionID", Convert.ToInt32(cboSection.SelectedValue)),
                new SqlParameter("@SubjectID", Convert.ToInt32(cboSubject.SelectedValue)),
                new SqlParameter("@InstructorID", Convert.ToInt32(cboInstructor.SelectedValue)),
                new SqlParameter("@Day", cboDay.SelectedItem.ToString()),
                start,
                end,
                new SqlParameter("@Room", RoomText())
            };
        }

        /// <summary>Short text of what's in the form, for the delete question.</summary>
        private string DescribeForm()
        {
            return cboSubject.Text + "\n" + cboSection.Text + "\n" +
                   cboDay.Text + ", " + dtpTimeStart.Text + " - " + dtpTimeEnd.Text + ", Room " + RoomText();
        }

        private void AfterSave()
        {
            ClearForm();
            LoadRoomDropdown();   // a new room may have been typed
            LoadSchedules();
        }

        private void ClearForm()
        {
            selectedScheduleId = 0;
            cboSection.SelectedIndex = -1;
            LoadSubjectDropdown(0);   // empties the subject list until a section is chosen
            cboInstructor.SelectedIndex = -1;
            cboDay.SelectedIndex = 0;   // Monday
            cboRoom.Text = "";
            dtpTimeStart.Value = DateTime.Today.AddHours(7).AddMinutes(30);   // 07:30 AM
            dtpTimeEnd.Value = DateTime.Today.AddHours(9);                    // 09:00 AM
            dgvSchedules.ClearSelection();
            SetEditMode(false);
            cboSection.Focus();
        }

        private void SetEditMode(bool editing)
        {
            AppTheme.SetButtonEnabled(btnAdd, !editing, AppTheme.ButtonAdd);
            AppTheme.SetButtonEnabled(btnUpdate, editing, AppTheme.ButtonUpdate);
            AppTheme.SetButtonEnabled(btnDelete, editing, AppTheme.ButtonDelete);
            lblFormTitle.Text = editing ? "Edit Schedule" : "Add New Schedule";
        }
    }
}
