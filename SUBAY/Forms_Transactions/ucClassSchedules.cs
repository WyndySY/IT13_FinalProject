using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using SUBAY.DataAccess;
using SUBAY.Helpers;

namespace SUBAY.Forms_Transactions
{
    public partial class ucClassSchedules : UserControl
    {
        private int selectedScheduleId = 0;
        private ComboBox cboFilterInstructor;
        private ComboBox cboFilterDay;

        public ucClassSchedules()
        {
            InitializeComponent();
        }

        private void ucClassSchedules_Load(object sender, EventArgs e)
        {
            AppTheme.StyleMasterScreen(
                pnlForm, pnlList, lblFormTitle,
                txtSearch, "Search by subject, instructor, day, or room...",
                dgvSchedules, btnAdd, btnUpdate, btnDelete, btnClear);
            LoadSectionDropdowns();
            LoadInstructorDropdown();
            LoadRoomDropdown();
            SetupFilters();
            ClearForm();
            LoadSchedules();
        }

        private void SetupFilters()
        {
            FlowLayoutPanel bar = AppTheme.CreateFilterBar(pnlList, pnlListTop);

            cboFilterInstructor = AppTheme.AddFilterDropdown(bar, "Instructor:", 150, 240, (s, e) => LoadSchedules());
            DataTable instructors = DatabaseHelper.ExecuteQuery(
                "SELECT InstructorID, LastName + ', ' + FirstName AS Display FROM Instructors ORDER BY LastName, FirstName");
            AppTheme.BindAllOption(cboFilterInstructor, instructors, "InstructorID", "Display", "All Instructors");

            cboFilterDay = AppTheme.AddFilterDropdown(bar, "Day:", 110, 140, (s, e) => LoadSchedules());
            cboFilterDay.Items.AddRange(new object[] { "All Days", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" });
            cboFilterDay.SelectedIndex = 0;

            AppTheme.AddFilterResetButton(bar, (s, e) =>
            {
                if (cboFilterSection.Items.Count > 0) cboFilterSection.SelectedIndex = 0;
                cboFilterInstructor.SelectedIndex = 0;
                cboFilterDay.SelectedIndex = 0;
                txtSearch.Clear();
                LoadSchedules();
            });
        }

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
            LoadSubjectDropdown(0);
        }

        private void LoadSchedules()
        {
            string search = txtSearch.Text.Trim();
            int filterSectionId = AppTheme.SelectedIntValue(cboFilterSection);
            int filterInstructorId = AppTheme.SelectedIntValue(cboFilterInstructor);
            string filterDay = cboFilterDay != null && cboFilterDay.SelectedIndex > 0
                ? cboFilterDay.SelectedItem.ToString() : "";

            string query =
                "SELECT cs.ScheduleID, cs.SectionID, cs.SubjectID, cs.InstructorID, cs.TimeStart, cs.TimeEnd, " +
                "       p.ProgramCode + ' ' + sec.SectionName AS [Section], " +
                "       sub.SubjectCode + ' - ' + sub.SubjectTitle AS [Subject], " +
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
                "  AND (@InstructorID = 0 OR cs.InstructorID = @InstructorID) " +
                "  AND (@Day = '' OR cs.DayOfWeek = @Day) " +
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
                new SqlParameter("@InstructorID", filterInstructorId),
                new SqlParameter("@Day", filterDay),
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
                dgvSchedules.Columns["Subject"].FillWeight = 150;
                dgvSchedules.Columns["Instructor"].FillWeight = 105;
                dgvSchedules.Columns["Day"].FillWeight = 70;
                dgvSchedules.Columns["Time"].FillWeight = 120;
                dgvSchedules.Columns["Room"].FillWeight = 65;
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

        private void dgvSchedules_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvSchedules.Rows[e.RowIndex];

            selectedScheduleId = Convert.ToInt32(row.Cells["ScheduleID"].Value);
            int subjectId = Convert.ToInt32(row.Cells["SubjectID"].Value);

            cboSection.SelectedValue = Convert.ToInt32(row.Cells["SectionID"].Value);
            LoadSubjectDropdown(subjectId);
            cboSubject.SelectedValue = subjectId;

            cboInstructor.SelectedValue = Convert.ToInt32(row.Cells["InstructorID"].Value);
            cboDay.SelectedItem = row.Cells["Day"].Value.ToString();
            cboRoom.Text = row.Cells["Room"].Value.ToString();

            dtpTimeStart.Value = DateTime.Today.Add((TimeSpan)row.Cells["TimeStart"].Value);
            dtpTimeEnd.Value = DateTime.Today.Add((TimeSpan)row.Cells["TimeEnd"].Value);

            SetEditMode(true);
        }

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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedScheduleId == 0) return;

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

        private bool ValidateInput()
        {
            if (cboSection.Items.Count == 0)
            {
                MessageBox.Show("There are no sections yet.\nPlease add a Section first (Sections screen).",
                    "SUBAY - No Sections", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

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

            TimeSpan start = StartTime();
            TimeSpan end = EndTime();
            if (end <= start)
                return Warn("Time End must be later than Time Start.", dtpTimeEnd);
            if ((end - start).TotalMinutes < 30)
                return Warn("A class must be at least 30 minutes long.", dtpTimeEnd);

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
                "WHERE cs.ScheduleID <> @ID " +
                "  AND cs.DayOfWeek = @Day " +
                "  AND cs.TimeStart < @End AND cs.TimeEnd > @Start " +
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

        private string RoomText() { return cboRoom.Text.Trim().ToUpper(); }

        private TimeSpan StartTime() { return new TimeSpan(dtpTimeStart.Value.Hour, dtpTimeStart.Value.Minute, 0); }
        private TimeSpan EndTime()   { return new TimeSpan(dtpTimeEnd.Value.Hour, dtpTimeEnd.Value.Minute, 0); }

        private SqlParameter[] BuildParameters()
        {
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

        private string DescribeForm()
        {
            return cboSubject.Text + "\n" + cboSection.Text + "\n" +
                   cboDay.Text + ", " + dtpTimeStart.Text + " - " + dtpTimeEnd.Text + ", Room " + RoomText();
        }

        private void AfterSave()
        {
            ClearForm();
            LoadRoomDropdown();
            LoadSchedules();
        }

        private void ClearForm()
        {
            selectedScheduleId = 0;
            cboSection.SelectedIndex = -1;
            LoadSubjectDropdown(0);
            cboInstructor.SelectedIndex = -1;
            cboDay.SelectedIndex = 0;
            cboRoom.Text = "";
            dtpTimeStart.Value = DateTime.Today.AddHours(7).AddMinutes(30);
            dtpTimeEnd.Value = DateTime.Today.AddHours(9);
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
            AppTheme.UpdateFormModeBadge(pnlForm, lblFormTitle, editing);
        }
    }
}
