using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SUBAY.DataAccess;
using SUBAY.Helpers;

namespace SUBAY.Forms_Transactions
{
    /// <summary>
    /// Attendance screen: a "roll call" sheet.
    ///   1. Choose a CLASS (one ClassSchedules row, e.g. IT101 every Monday 9-10)
    ///   2. Choose a DATE
    ///   3. Every student enrolled in that class appears; set each one's status
    ///   4. Click Save -> the whole sheet is saved at once
    ///
    /// Works with the "Attendance" table:
    ///   AttendanceID (auto), DetailID, AttendanceDate (DATE),
    ///   Status ('Present','Absent','Late','Excused'), Remarks (optional)
    ///   UNIQUE (DetailID, AttendanceDate) -> one record per student per class per day
    ///
    /// DetailID = one EnrollmentDetails row = "this student takes this class".
    ///
    /// NEW on this screen:
    ///   - an EDITABLE grid with a DROPDOWN column (Status) and a text column (Remarks)
    ///   - "save or update" (IF EXISTS ... UPDATE ... ELSE INSERT) for many rows
    ///   - colored cells (CellFormatting) and a GROUP BY summary
    /// </summary>
    public partial class ucAttendance : UserControl
    {
        private static readonly string[] Statuses = { "Present", "Absent", "Late", "Excused" };

        // True while the code itself changes the date, so ValueChanged doesn't reload twice.
        private bool settingDate = false;

        // True when the chosen class + date already has saved attendance.
        private bool alreadyRecorded = false;

        public ucAttendance()
        {
            InitializeComponent();
        }

        private void ucAttendance_Load(object sender, EventArgs e)
        {
            SetupRosterGrid();
            AppTheme.StyleGrid(dgvSummary);

            settingDate = true;
            dtpDate.MaxDate = DateTime.Today;   // attendance can't be taken for the future
            dtpDate.Value = DateTime.Today;
            settingDate = false;

            LoadClassDropdown();
            LoadRoster();
            LoadSummary();
        }

        // =====================================================================
        //  Setup
        // =====================================================================

        /// <summary>
        /// The roster grid has its columns made BY HAND (AutoGenerateColumns = false),
        /// because we want Status to be a DROPDOWN column, not a plain text column.
        /// DataPropertyName links each column to a column of the DataTable.
        /// </summary>
        private void SetupRosterGrid()
        {
            AppTheme.StyleGrid(dgvRoster);
            dgvRoster.ReadOnly = false;                                  // StyleGrid made it read-only
            dgvRoster.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvRoster.EditMode = DataGridViewEditMode.EditOnEnter;       // 1 click opens the dropdown
            dgvRoster.AutoGenerateColumns = false;

            dgvRoster.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colStudentNo", HeaderText = "Student No", DataPropertyName = "StudentNo",
                ReadOnly = true, FillWeight = 80
            });
            dgvRoster.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colStudent", HeaderText = "Student", DataPropertyName = "Student",
                ReadOnly = true, FillWeight = 130
            });

            DataGridViewComboBoxColumn status = new DataGridViewComboBoxColumn
            {
                Name = "colStatus", HeaderText = "Status", DataPropertyName = "Status",
                FlatStyle = FlatStyle.Flat, FillWeight = 80
            };
            status.Items.AddRange(Statuses);
            dgvRoster.Columns.Add(status);

            dgvRoster.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colRemarks", HeaderText = "Remarks (optional)", DataPropertyName = "Remarks",
                MaxInputLength = 150, FillWeight = 120
            });
        }

        /// <summary>
        /// Every class schedule, shown as
        /// "IT101 | BSIT 1-A | Monday 09:00 AM - 10:00 AM (2026-2027, 1st Semester)".
        /// DayOfWeek is kept so we can check the date matches the class day.
        /// </summary>
        private void LoadClassDropdown()
        {
            DataTable classes = DatabaseHelper.ExecuteQuery(
                "SELECT cs.ScheduleID, cs.DayOfWeek, " +
                "       sub.SubjectCode + ' | ' + p.ProgramCode + ' ' + sec.SectionName + ' | ' + cs.DayOfWeek + ' ' + " +
                "       FORMAT(CAST(cs.TimeStart AS DATETIME), 'hh:mm tt') + ' - ' + " +
                "       FORMAT(CAST(cs.TimeEnd AS DATETIME), 'hh:mm tt') + " +
                "       ' (' + sec.SchoolYear + ', ' + sec.Semester + ')' AS Display " +
                "FROM ClassSchedules cs " +
                "INNER JOIN Sections sec ON cs.SectionID = sec.SectionID " +
                "INNER JOIN Programs p    ON sec.ProgramID = p.ProgramID " +
                "INNER JOIN Subjects sub  ON cs.SubjectID = sub.SubjectID " +
                "ORDER BY sec.SchoolYear DESC, sec.Semester, sub.SubjectCode, p.ProgramCode, sec.SectionName, " +
                "         CASE cs.DayOfWeek WHEN 'Monday' THEN 1 WHEN 'Tuesday' THEN 2 WHEN 'Wednesday' THEN 3 " +
                "                           WHEN 'Thursday' THEN 4 WHEN 'Friday' THEN 5 ELSE 6 END, cs.TimeStart");

            cboClass.DataSource = classes;
            cboClass.DisplayMember = "Display";
            cboClass.ValueMember = "ScheduleID";
            cboClass.SelectedIndex = -1;
        }

        private void cboClass_SelectionChangeCommitted(object sender, EventArgs e)
        {
            // Jump the date to the latest day this class actually meets
            // (e.g. a Monday class -> the most recent Monday, up to today).
            string classDay = ClassDay();
            if (classDay != "")
            {
                DateTime date = DateTime.Today;
                while (date.DayOfWeek.ToString() != classDay)
                    date = date.AddDays(-1);

                settingDate = true;
                dtpDate.Value = date;
                settingDate = false;
            }

            LoadRoster();
            LoadSummary();
        }

        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            if (settingDate) return;
            LoadRoster();
        }

        // =====================================================================
        //  READ - the roster for one class on one date
        // =====================================================================
        private void LoadRoster()
        {
            int scheduleId = SelectedScheduleId();

            // LEFT JOIN: every enrolled student appears, even with no attendance yet.
            // If there is no record for this date, Status shows "Present" as the default.
            string query =
                "SELECT d.DetailID, a.AttendanceID, s.StudentNo, " +
                "       s.LastName + ', ' + s.FirstName AS Student, " +
                "       ISNULL(a.Status, 'Present') AS Status, " +
                "       ISNULL(a.Remarks, '') AS Remarks " +
                "FROM EnrollmentDetails d " +
                "INNER JOIN Enrollments e ON d.EnrollmentID = e.EnrollmentID " +
                "INNER JOIN Students s    ON e.StudentID = s.StudentID " +
                "LEFT JOIN Attendance a   ON a.DetailID = d.DetailID AND a.AttendanceDate = @Date " +
                "WHERE d.ScheduleID = @ScheduleID " +
                "  AND (e.EnrollmentStatus = 'Enrolled' OR a.AttendanceID IS NOT NULL) " +
                "ORDER BY s.LastName, s.FirstName";

            DataTable roster = DatabaseHelper.ExecuteQuery(query, new[]
            {
                new SqlParameter("@ScheduleID", scheduleId),
                DateParameter()
            });
            dgvRoster.DataSource = roster;

            alreadyRecorded = false;
            foreach (DataRow row in roster.Rows)
                if (row["AttendanceID"] != DBNull.Value) alreadyRecorded = true;

            ShowInfo(roster.Rows.Count);
            UpdateCounts();
        }

        /// <summary>The message beside the buttons + which buttons can be used.</summary>
        private void ShowInfo(int studentCount)
        {
            string classDay = ClassDay();

            if (classDay == "")
            {
                lblInfo.Text = "Choose a class first.";
                lblInfo.ForeColor = AppTheme.TextMuted;
            }
            else if (studentCount == 0)
            {
                lblInfo.Text = "No students are enrolled in this class yet.";
                lblInfo.ForeColor = AppTheme.TextMuted;
            }
            else if (dtpDate.Value.DayOfWeek.ToString() != classDay)
            {
                lblInfo.Text = "Note: this class meets on " + classDay + ", but the date is a " +
                               dtpDate.Value.DayOfWeek + ".";
                lblInfo.ForeColor = Color.FromArgb(217, 119, 6);   // amber
            }
            else if (alreadyRecorded)
            {
                lblInfo.Text = "Already recorded for this date - you are editing it.";
                lblInfo.ForeColor = AppTheme.ButtonUpdate;
            }
            else
            {
                lblInfo.Text = "Not recorded yet - new attendance sheet.";
                lblInfo.ForeColor = AppTheme.Accent;
            }

            bool hasStudents = studentCount > 0;
            AppTheme.SetButtonEnabled(btnSave, hasStudents, AppTheme.ButtonAdd);
            AppTheme.SetButtonEnabled(btnDeleteDate, alreadyRecorded, AppTheme.ButtonDelete);
            btnMarkAll.Enabled = hasStudents;
        }

        /// <summary>"3 student(s)  -  Present 2, Late 1, Absent 0, Excused 0"</summary>
        private void UpdateCounts()
        {
            DataTable roster = dgvRoster.DataSource as DataTable;
            if (roster == null) { lblCounts.Text = "0 student(s)"; return; }

            int present = 0, absent = 0, late = 0, excused = 0;
            foreach (DataRow row in roster.Rows)
            {
                switch (row["Status"].ToString())
                {
                    case "Present": present++; break;
                    case "Absent": absent++; break;
                    case "Late": late++; break;
                    case "Excused": excused++; break;
                }
            }

            lblCounts.Text = roster.Rows.Count + " student(s)   -   Present " + present + ",  Late " + late +
                             ",  Absent " + absent + ",  Excused " + excused;
        }

        // =====================================================================
        //  READ - summary for the whole term (GROUP BY)
        // =====================================================================
        private void LoadSummary()
        {
            int scheduleId = SelectedScheduleId();

            // One row per student. SUM(CASE ...) counts each status.
            // Rate = (Present + Late) / all recorded meetings.
            string query =
                "SELECT s.LastName + ', ' + s.FirstName AS [Student], " +
                "       SUM(CASE WHEN a.Status = 'Present' THEN 1 ELSE 0 END) AS [Pres], " +
                "       SUM(CASE WHEN a.Status = 'Late'    THEN 1 ELSE 0 END) AS [Late], " +
                "       SUM(CASE WHEN a.Status = 'Absent'  THEN 1 ELSE 0 END) AS [Abs], " +
                "       SUM(CASE WHEN a.Status = 'Excused' THEN 1 ELSE 0 END) AS [Exc], " +
                "       CASE WHEN COUNT(a.AttendanceID) = 0 THEN '-' " +
                "            ELSE CAST(CAST(100.0 * SUM(CASE WHEN a.Status IN ('Present', 'Late') THEN 1 ELSE 0 END) " +
                "                      / COUNT(a.AttendanceID) AS DECIMAL(5,1)) AS VARCHAR(10)) + '%' END AS [Rate] " +
                "FROM EnrollmentDetails d " +
                "INNER JOIN Enrollments e ON d.EnrollmentID = e.EnrollmentID " +
                "INNER JOIN Students s    ON e.StudentID = s.StudentID " +
                "LEFT JOIN Attendance a   ON a.DetailID = d.DetailID " +
                "WHERE d.ScheduleID = @ScheduleID " +
                "GROUP BY d.DetailID, s.LastName, s.FirstName " +
                "ORDER BY s.LastName, s.FirstName";

            dgvSummary.DataSource = DatabaseHelper.ExecuteQuery(query,
                new[] { new SqlParameter("@ScheduleID", scheduleId) });

            if (dgvSummary.Columns.Contains("Student"))
            {
                dgvSummary.Columns["Student"].FillWeight = 150;
                foreach (string col in new[] { "Pres", "Late", "Abs", "Exc" })
                    dgvSummary.Columns[col].FillWeight = 45;
                dgvSummary.Columns["Rate"].FillWeight = 65;
            }

            // How many different days have been recorded for this class.
            DataTable sessions = DatabaseHelper.ExecuteQuery(
                "SELECT COUNT(DISTINCT a.AttendanceDate) AS Meetings, MAX(a.AttendanceDate) AS LastDate " +
                "FROM Attendance a INNER JOIN EnrollmentDetails d ON a.DetailID = d.DetailID " +
                "WHERE d.ScheduleID = @ScheduleID",
                new[] { new SqlParameter("@ScheduleID", scheduleId) });

            if (sessions.Rows.Count > 0 && sessions.Rows[0]["LastDate"] != DBNull.Value)
                lblSessions.Text = sessions.Rows[0]["Meetings"] + " meeting(s) recorded   -   last: " +
                                   Convert.ToDateTime(sessions.Rows[0]["LastDate"]).ToString("MMM dd, yyyy");
            else
                lblSessions.Text = "0 meeting(s) recorded";
        }

        private void dgvSummary_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvSummary.ClearSelection();
        }

        // =====================================================================
        //  Roster grid events
        // =====================================================================

        // Make a dropdown choice count right away (not only when leaving the cell).
        private void dgvRoster_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvRoster.IsCurrentCellDirty && dgvRoster.CurrentCell is DataGridViewComboBoxCell)
                dgvRoster.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgvRoster_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            UpdateCounts();
        }

        /// <summary>Colors the Status text: green / red / amber / gray.</summary>
        private void dgvRoster_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvRoster.Columns[e.ColumnIndex].Name != "colStatus" || e.Value == null)
                return;

            switch (e.Value.ToString())
            {
                case "Present": e.CellStyle.ForeColor = AppTheme.ButtonUpdate; break;
                case "Absent": e.CellStyle.ForeColor = AppTheme.ButtonDelete; break;
                case "Late": e.CellStyle.ForeColor = Color.FromArgb(217, 119, 6); break;
                default: e.CellStyle.ForeColor = AppTheme.TextMuted; break;
            }
            e.CellStyle.Font = AppTheme.FontBold;
        }

        // Stops the big default error box if a dropdown value is ever invalid.
        private void dgvRoster_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        // =====================================================================
        //  Buttons
        // =====================================================================
        private void btnMarkAll_Click(object sender, EventArgs e)
        {
            DataTable roster = dgvRoster.DataSource as DataTable;
            if (roster == null) return;

            dgvRoster.EndEdit();
            foreach (DataRow row in roster.Rows)
                row["Status"] = "Present";
            UpdateCounts();
        }

        /// <summary>
        /// SAVE (create + update in one): for every student,
        /// if a record for this date exists -> UPDATE it, otherwise -> INSERT it.
        /// All rows are saved in ONE transaction (all or nothing).
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            DataTable roster = dgvRoster.DataSource as DataTable;
            if (SelectedScheduleId() == 0 || roster == null || roster.Rows.Count == 0) return;

            dgvRoster.EndEdit();   // finish any cell still being typed in

            foreach (DataRow row in roster.Rows)
            {
                if (Array.IndexOf(Statuses, row["Status"].ToString()) < 0)
                {
                    MessageBox.Show("Please choose a Status for " + row["Student"] + ".",
                        "SUBAY - Check Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // Wrong weekday is allowed (make-up classes happen) but must be confirmed.
            if (dtpDate.Value.DayOfWeek.ToString() != ClassDay())
            {
                if (MessageBox.Show("This class meets on " + ClassDay() + ", but " +
                                    dtpDate.Value.ToString("MMM dd, yyyy") + " is a " + dtpDate.Value.DayOfWeek + ".\n\n" +
                                    "Save anyway (for example, a make-up class)?",
                        "SUBAY - Check Date", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
            }

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tx = conn.BeginTransaction();
                try
                {
                    foreach (DataRow row in roster.Rows)
                    {
                        SqlCommand cmd = new SqlCommand(
                            "IF EXISTS (SELECT 1 FROM Attendance WHERE DetailID = @DetailID AND AttendanceDate = @Date) " +
                            "    UPDATE Attendance SET Status = @Status, Remarks = @Remarks " +
                            "    WHERE DetailID = @DetailID AND AttendanceDate = @Date " +
                            "ELSE " +
                            "    INSERT INTO Attendance (DetailID, AttendanceDate, Status, Remarks) " +
                            "    VALUES (@DetailID, @Date, @Status, @Remarks)", conn, tx);

                        string remarks = row["Remarks"].ToString().Trim();
                        cmd.Parameters.AddWithValue("@DetailID", Convert.ToInt32(row["DetailID"]));
                        cmd.Parameters.Add(DateParameter());
                        cmd.Parameters.AddWithValue("@Status", row["Status"].ToString());
                        cmd.Parameters.AddWithValue("@Remarks", remarks == "" ? (object)DBNull.Value : remarks);
                        cmd.ExecuteNonQuery();
                    }

                    tx.Commit();
                }
                catch (SqlException ex)
                {
                    tx.Rollback();
                    MessageBox.Show("Database Error: " + ex.Message + "\n\nNothing was saved.",
                        "SUBAY - SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            MessageBox.Show("Attendance saved for " + roster.Rows.Count + " student(s) on " +
                            dtpDate.Value.ToString("MMM dd, yyyy") + ".",
                "SUBAY", MessageBoxButtons.OK, MessageBoxIcon.Information);

            LoadRoster();
            LoadSummary();
        }

        /// <summary>DELETE: removes this class's attendance for the chosen date only.</summary>
        private void btnDeleteDate_Click(object sender, EventArgs e)
        {
            if (!alreadyRecorded) return;

            if (MessageBox.Show("Delete ALL attendance records of this class for " +
                                dtpDate.Value.ToString("MMM dd, yyyy") + "?\n\n" + cboClass.Text,
                    "SUBAY - Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            int rows = DatabaseHelper.ExecuteNonQuery(
                "DELETE a FROM Attendance a " +
                "INNER JOIN EnrollmentDetails d ON a.DetailID = d.DetailID " +
                "WHERE d.ScheduleID = @ScheduleID AND a.AttendanceDate = @Date",
                new[] { new SqlParameter("@ScheduleID", SelectedScheduleId()), DateParameter() });

            MessageBox.Show(rows + " record(s) deleted.", "SUBAY", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadRoster();
            LoadSummary();
        }

        // =====================================================================
        //  Helpers
        // =====================================================================
        private int SelectedScheduleId()
        {
            return cboClass.SelectedValue == null ? 0 : Convert.ToInt32(cboClass.SelectedValue);
        }

        /// <summary>"Monday", "Tuesday", ... of the chosen class, or "" if none.</summary>
        private string ClassDay()
        {
            DataRowView row = cboClass.SelectedItem as DataRowView;
            return row == null ? "" : row["DayOfWeek"].ToString();
        }

        /// <summary>A DATE parameter (date only, no time).</summary>
        private SqlParameter DateParameter()
        {
            return new SqlParameter("@Date", SqlDbType.Date) { Value = dtpDate.Value.Date };
        }
    }
}
