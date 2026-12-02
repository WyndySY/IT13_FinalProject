using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using SUBAY.DataAccess;
using SUBAY.Helpers;

namespace SUBAY.Forms_Core
{
    /// <summary>
    /// Sections screen (e.g. "1-A" of BSIT, 2026-2027, 1st Semester).
    /// Works with the "Sections" table:
    ///   SectionID (auto), SectionName, ProgramID (-> Programs), YearLevel (1-5),
    ///   SchoolYear, Semester, MaxCapacity (> 0, default 40)
    ///   UNIQUE (SectionName, ProgramID, SchoolYear, Semester)
    ///
    /// NEW on this screen:
    ///   - a UNIQUE rule over FOUR columns together
    ///   - a "Students" column counted from ANOTHER table (Enrollments)
    /// </summary>
    public partial class ucSections : UserControl
    {
        // 0 = "Add" mode; otherwise the SectionID being edited.
        private int selectedSectionId = 0;

        public ucSections()
        {
            InitializeComponent();
        }

        private void ucSections_Load(object sender, EventArgs e)
        {
            AppTheme.StyleGrid(dgvSections);
            LoadProgramDropdown();
            LoadSchoolYearDropdown();
            ClearForm();
            LoadSections();
        }

        // =====================================================================
        //  Dropdowns
        // =====================================================================
        private void LoadProgramDropdown()
        {
            // Same technique as the Subjects screen:
            // SHOW the code + name, SAVE the ProgramID.
            DataTable programs = DatabaseHelper.ExecuteQuery(
                "SELECT ProgramID, " +
                "       ProgramCode + ' - ' + ProgramName + " +
                "       CASE WHEN Status = 'Inactive' THEN ' (Inactive)' ELSE '' END AS Display " +
                "FROM Programs ORDER BY ProgramCode");

            cboProgram.DataSource = programs;
            cboProgram.DisplayMember = "Display";
            cboProgram.ValueMember = "ProgramID";
            cboProgram.SelectedIndex = -1;
        }

        private void LoadSchoolYearDropdown()
        {
            cboSchoolYear.Items.Clear();
            foreach (string sy in SchoolYear.Choices())
                cboSchoolYear.Items.Add(sy);
        }

        // =====================================================================
        //  READ
        // =====================================================================
        private void LoadSections()
        {
            string search = txtSearch.Text.Trim();

            // The (SELECT COUNT(*) ...) inside the SELECT is a "subquery":
            // for EACH section it counts the students currently enrolled in it.
            string query =
                "SELECT sec.SectionID, sec.ProgramID, sec.YearLevel, sec.MaxCapacity, " +
                "       sec.SectionName AS [Section], p.ProgramCode AS [Program], " +
                "       CAST(sec.YearLevel AS VARCHAR(1)) + " +
                "       CASE sec.YearLevel WHEN 1 THEN 'st' WHEN 2 THEN 'nd' WHEN 3 THEN 'rd' ELSE 'th' END " +
                "       + ' Year' AS [Year], " +
                "       sec.SchoolYear AS [School Year], sec.Semester, " +
                "       CAST((SELECT COUNT(*) FROM Enrollments e " +
                "             WHERE e.SectionID = sec.SectionID AND e.EnrollmentStatus = 'Enrolled') AS VARCHAR(10)) " +
                "       + ' / ' + CAST(sec.MaxCapacity AS VARCHAR(10)) AS [Students] " +
                "FROM Sections sec " +
                "INNER JOIN Programs p ON sec.ProgramID = p.ProgramID " +
                "WHERE @Search = '' OR sec.SectionName LIKE @Like OR p.ProgramCode LIKE @Like " +
                "   OR sec.SchoolYear LIKE @Like " +
                "ORDER BY sec.SchoolYear DESC, sec.Semester, p.ProgramCode, sec.YearLevel, sec.SectionName";

            SqlParameter[] parameters =
            {
                new SqlParameter("@Search", search),
                new SqlParameter("@Like", "%" + search + "%")
            };

            dgvSections.DataSource = DatabaseHelper.ExecuteQuery(query, parameters);

            foreach (string col in new[] { "SectionID", "ProgramID", "YearLevel", "MaxCapacity" })
                if (dgvSections.Columns.Contains(col))
                    dgvSections.Columns[col].Visible = false;

            if (dgvSections.Columns.Contains("Section"))
            {
                dgvSections.Columns["Section"].FillWeight = 70;
                dgvSections.Columns["Program"].FillWeight = 70;
                dgvSections.Columns["Year"].FillWeight = 65;
                dgvSections.Columns["School Year"].FillWeight = 85;
                dgvSections.Columns["Semester"].FillWeight = 90;
                dgvSections.Columns["Students"].FillWeight = 65;
            }

            lblCount.Text = dgvSections.Rows.Count + " record(s)";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadSections();
        }

        private void dgvSections_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvSections.ClearSelection();
        }

        // =====================================================================
        //  Row click -> "Edit" mode
        // =====================================================================
        private void dgvSections_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvSections.Rows[e.RowIndex];

            selectedSectionId = Convert.ToInt32(row.Cells["SectionID"].Value);
            txtSectionName.Text = row.Cells["Section"].Value.ToString();
            cboProgram.SelectedValue = Convert.ToInt32(row.Cells["ProgramID"].Value);
            cboYearLevel.SelectedIndex = Convert.ToInt32(row.Cells["YearLevel"].Value) - 1;
            cboSemester.SelectedItem = row.Cells["Semester"].Value.ToString();

            // An old section may have a school year that is no longer in the
            // short dropdown list; add it so it can still be shown.
            string sy = row.Cells["School Year"].Value.ToString();
            if (!cboSchoolYear.Items.Contains(sy))
                cboSchoolYear.Items.Add(sy);
            cboSchoolYear.SelectedItem = sy;

            int capacity = Convert.ToInt32(row.Cells["MaxCapacity"].Value);
            nudCapacity.Value = Math.Max(nudCapacity.Minimum, Math.Min(nudCapacity.Maximum, capacity));

            SetEditMode(true);
        }

        // =====================================================================
        //  CREATE
        // =====================================================================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            string query =
                "INSERT INTO Sections (SectionName, ProgramID, YearLevel, SchoolYear, Semester, MaxCapacity) " +
                "VALUES (@Name, @ProgramID, @YearLevel, @SchoolYear, @Semester, @Capacity)";

            if (DatabaseHelper.ExecuteNonQuery(query, BuildParameters()) > 0)
            {
                MessageBox.Show("Section added successfully.", "SUBAY",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadSections();
            }
        }

        // =====================================================================
        //  UPDATE
        // =====================================================================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedSectionId == 0) return;
            if (!ValidateInput()) return;

            string query =
                "UPDATE Sections SET SectionName = @Name, ProgramID = @ProgramID, YearLevel = @YearLevel, " +
                "       SchoolYear = @SchoolYear, Semester = @Semester, MaxCapacity = @Capacity " +
                "WHERE SectionID = @ID";

            if (DatabaseHelper.ExecuteNonQuery(query, BuildParameters()) > 0)
            {
                MessageBox.Show("Section updated successfully.", "SUBAY",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadSections();
            }
        }

        // =====================================================================
        //  DELETE
        // =====================================================================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedSectionId == 0) return;

            // Sections are linked to ClassSchedules AND Enrollments.
            object usage = DatabaseHelper.ExecuteScalar(
                "SELECT (SELECT COUNT(*) FROM ClassSchedules WHERE SectionID = @ID) + " +
                "       (SELECT COUNT(*) FROM Enrollments WHERE SectionID = @ID)",
                new[] { new SqlParameter("@ID", selectedSectionId) });

            if (usage == null) return;

            if (Convert.ToInt32(usage) > 0)
            {
                MessageBox.Show(
                    "This section cannot be deleted because it has class schedules or enrolled students.",
                    "SUBAY - Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete the section \"" + txtSectionName.Text + "\"?\nThis cannot be undone.",
                    "SUBAY - Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            if (DatabaseHelper.ExecuteNonQuery("DELETE FROM Sections WHERE SectionID = @ID",
                    new[] { new SqlParameter("@ID", selectedSectionId) }) > 0)
            {
                MessageBox.Show("Section deleted.", "SUBAY",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadSections();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // =====================================================================
        //  Validation (rules come from the Sections table)
        // =====================================================================
        private bool ValidateInput()
        {
            string name = txtSectionName.Text.Trim();

            if (cboProgram.Items.Count == 0)
            {
                MessageBox.Show("There are no programs yet.\nPlease add a Program first (Programs screen).",
                    "SUBAY - No Programs", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            if (name == "")
                return Warn("Please enter the Section Name (e.g. 1-A).", txtSectionName);
            if (cboProgram.SelectedIndex < 0)
                return Warn("Please choose a Program.", cboProgram);
            if (cboYearLevel.SelectedIndex < 0)
                return Warn("Please choose a Year Level.", cboYearLevel);
            if (cboSemester.SelectedIndex < 0)
                return Warn("Please choose a Semester.", cboSemester);
            if (cboSchoolYear.SelectedIndex < 0)
                return Warn("Please choose a School Year.", cboSchoolYear);

            // UNIQUE (SectionName, ProgramID, SchoolYear, Semester):
            // all FOUR must match for it to count as a duplicate.
            object count = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Sections " +
                "WHERE SectionName = @Name AND ProgramID = @ProgramID " +
                "  AND SchoolYear = @SchoolYear AND Semester = @Semester AND SectionID <> @ID",
                BuildParameters());
            if (count == null) return false;
            if (Convert.ToInt32(count) > 0)
                return Warn("Section \"" + name + "\" already exists for this program in " +
                            cboSchoolYear.SelectedItem + ", " + cboSemester.SelectedItem + ".", txtSectionName);

            // When editing: capacity can't go below the number already enrolled.
            if (selectedSectionId != 0)
            {
                object enrolled = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Enrollments WHERE SectionID = @ID AND EnrollmentStatus = 'Enrolled'",
                    new[] { new SqlParameter("@ID", selectedSectionId) });
                if (enrolled == null) return false;
                if (nudCapacity.Value < Convert.ToInt32(enrolled))
                    return Warn("Max Capacity can't be lower than the " + enrolled +
                                " student(s) already enrolled in this section.", nudCapacity);
            }

            return true;
        }

        private bool Warn(string message, Control focusControl)
        {
            MessageBox.Show(message, "SUBAY - Check Input",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            focusControl.Focus();
            return false;
        }

        private SqlParameter[] BuildParameters()
        {
            return new[]
            {
                new SqlParameter("@ID", selectedSectionId),
                new SqlParameter("@Name", txtSectionName.Text.Trim()),
                new SqlParameter("@ProgramID", Convert.ToInt32(cboProgram.SelectedValue)),
                new SqlParameter("@YearLevel", cboYearLevel.SelectedIndex + 1),
                new SqlParameter("@SchoolYear", cboSchoolYear.SelectedItem.ToString()),
                new SqlParameter("@Semester", cboSemester.SelectedItem.ToString()),
                new SqlParameter("@Capacity", (int)nudCapacity.Value)
            };
        }

        private void ClearForm()
        {
            selectedSectionId = 0;
            txtSectionName.Clear();
            cboProgram.SelectedIndex = -1;
            cboYearLevel.SelectedIndex = 0;
            cboSemester.SelectedIndex = 0;
            cboSchoolYear.SelectedItem = SchoolYear.Current();   // default: this school year
            nudCapacity.Value = 40;                              // database default is 40
            dgvSections.ClearSelection();
            SetEditMode(false);
            txtSectionName.Focus();
        }

        private void SetEditMode(bool editing)
        {
            AppTheme.SetButtonEnabled(btnAdd, !editing, AppTheme.ButtonAdd);
            AppTheme.SetButtonEnabled(btnUpdate, editing, AppTheme.ButtonUpdate);
            AppTheme.SetButtonEnabled(btnDelete, editing, AppTheme.ButtonDelete);
            lblFormTitle.Text = editing ? "Edit Section" : "Add New Section";
        }
    }
}
