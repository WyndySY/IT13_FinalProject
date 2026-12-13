using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using SUBAY.DataAccess;
using SUBAY.Helpers;

namespace SUBAY.Forms_Core
{
    public partial class ucSubjects : UserControl
    {
        private int selectedSubjectId = 0;

        public ucSubjects()
        {
            InitializeComponent();
        }

        private void ucSubjects_Load(object sender, EventArgs e)
        {
            AppTheme.StyleMasterScreen(
                pnlForm, pnlList, lblFormTitle,
                txtSearch, "Search by subject code, title, or program...",
                dgvSubjects, btnAdd, btnUpdate, btnDelete, btnClear);
            LoadProgramDropdown();
            ClearForm();
            LoadSubjects();
        }

        private void LoadProgramDropdown()
        {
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

        private void LoadSubjects()
        {
            string search = txtSearch.Text.Trim();

            string query =
                "SELECT s.SubjectID, s.ProgramID, s.YearLevel, " +
                "       s.SubjectCode AS [Code], s.SubjectTitle AS [Subject Title], s.Units, " +
                "       p.ProgramCode AS [Program], " +
                "       CAST(s.YearLevel AS VARCHAR(1)) + " +
                "       CASE s.YearLevel WHEN 1 THEN 'st' WHEN 2 THEN 'nd' WHEN 3 THEN 'rd' ELSE 'th' END " +
                "       + ' Year' AS [Year], " +
                "       s.Semester " +
                "FROM Subjects s " +
                "INNER JOIN Programs p ON s.ProgramID = p.ProgramID " +
                "WHERE @Search = '' OR s.SubjectCode LIKE @Like OR s.SubjectTitle LIKE @Like " +
                "   OR p.ProgramCode LIKE @Like " +
                "ORDER BY p.ProgramCode, s.YearLevel, s.Semester, s.SubjectCode";

            SqlParameter[] parameters =
            {
                new SqlParameter("@Search", search),
                new SqlParameter("@Like", "%" + search + "%")
            };

            dgvSubjects.DataSource = DatabaseHelper.ExecuteQuery(query, parameters);

            foreach (string col in new[] { "SubjectID", "ProgramID", "YearLevel" })
                if (dgvSubjects.Columns.Contains(col))
                    dgvSubjects.Columns[col].Visible = false;

            if (dgvSubjects.Columns.Contains("Code"))
            {
                dgvSubjects.Columns["Code"].FillWeight = 70;
                dgvSubjects.Columns["Subject Title"].FillWeight = 170;
                dgvSubjects.Columns["Units"].FillWeight = 45;
                dgvSubjects.Columns["Program"].FillWeight = 60;
                dgvSubjects.Columns["Year"].FillWeight = 60;
                dgvSubjects.Columns["Semester"].FillWeight = 85;
            }

            lblCount.Text = dgvSubjects.Rows.Count + " record(s)";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadSubjects();
        }

        private void dgvSubjects_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvSubjects.ClearSelection();
        }

        private void dgvSubjects_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvSubjects.Rows[e.RowIndex];

            selectedSubjectId = Convert.ToInt32(row.Cells["SubjectID"].Value);
            txtCode.Text = row.Cells["Code"].Value.ToString();
            txtTitle.Text = row.Cells["Subject Title"].Value.ToString();

            cboProgram.SelectedValue = Convert.ToInt32(row.Cells["ProgramID"].Value);

            nudUnits.Value = Clamp(Convert.ToDecimal(row.Cells["Units"].Value), nudUnits.Minimum, nudUnits.Maximum);

            cboYearLevel.SelectedIndex = Convert.ToInt32(row.Cells["YearLevel"].Value) - 1;
            cboSemester.SelectedItem = row.Cells["Semester"].Value.ToString();

            SetEditMode(true);
        }

        private static decimal Clamp(decimal value, decimal min, decimal max)
        {
            return Math.Max(min, Math.Min(max, value));
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            string query =
                "INSERT INTO Subjects (SubjectCode, SubjectTitle, Units, ProgramID, YearLevel, Semester) " +
                "VALUES (@Code, @Title, @Units, @ProgramID, @YearLevel, @Semester)";

            if (DatabaseHelper.ExecuteNonQuery(query, BuildParameters()) > 0)
            {
                MessageBox.Show("Subject added successfully.", "SUBAY",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadSubjects();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedSubjectId == 0) return;
            if (!ValidateInput()) return;

            string query =
                "UPDATE Subjects SET SubjectCode = @Code, SubjectTitle = @Title, Units = @Units, " +
                "       ProgramID = @ProgramID, YearLevel = @YearLevel, Semester = @Semester " +
                "WHERE SubjectID = @ID";

            if (DatabaseHelper.ExecuteNonQuery(query, BuildParameters()) > 0)
            {
                MessageBox.Show("Subject updated successfully.", "SUBAY",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadSubjects();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedSubjectId == 0) return;

            object usage = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM ClassSchedules WHERE SubjectID = @ID",
                new[] { new SqlParameter("@ID", selectedSubjectId) });

            if (usage == null) return;

            if (Convert.ToInt32(usage) > 0)
            {
                MessageBox.Show(
                    "This subject cannot be deleted because it is used in class schedules.",
                    "SUBAY - Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete the subject \"" + txtCode.Text + "\"?\nThis cannot be undone.",
                    "SUBAY - Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            if (DatabaseHelper.ExecuteNonQuery("DELETE FROM Subjects WHERE SubjectID = @ID",
                    new[] { new SqlParameter("@ID", selectedSubjectId) }) > 0)
            {
                MessageBox.Show("Subject deleted.", "SUBAY",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadSubjects();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private bool ValidateInput()
        {
            string code = txtCode.Text.Trim();

            if (cboProgram.Items.Count == 0)
            {
                MessageBox.Show("There are no programs yet.\nPlease add a Program first (Programs screen).",
                    "SUBAY - No Programs", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            if (code == "")
                return Warn("Please enter the Subject Code (e.g. IT101).", txtCode);
            if (txtTitle.Text.Trim() == "")
                return Warn("Please enter the Subject Title.", txtTitle);
            if (cboProgram.SelectedIndex < 0)
                return Warn("Please choose a Program.", cboProgram);
            if (nudUnits.Value <= 0)
                return Warn("Units must be greater than 0.", nudUnits);
            if (cboYearLevel.SelectedIndex < 0)
                return Warn("Please choose a Year Level.", cboYearLevel);
            if (cboSemester.SelectedIndex < 0)
                return Warn("Please choose a Semester.", cboSemester);

            object count = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Subjects WHERE SubjectCode = @Code AND SubjectID <> @ID",
                new[] { new SqlParameter("@Code", code), new SqlParameter("@ID", selectedSubjectId) });
            if (count == null) return false;
            if (Convert.ToInt32(count) > 0)
                return Warn("The Subject Code \"" + code + "\" already exists.", txtCode);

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
                new SqlParameter("@ID", selectedSubjectId),
                new SqlParameter("@Code", txtCode.Text.Trim()),
                new SqlParameter("@Title", txtTitle.Text.Trim()),
                new SqlParameter("@Units", nudUnits.Value),
                new SqlParameter("@ProgramID", Convert.ToInt32(cboProgram.SelectedValue)),
                new SqlParameter("@YearLevel", cboYearLevel.SelectedIndex + 1),
                new SqlParameter("@Semester", cboSemester.SelectedItem.ToString())
            };
        }

        private void ClearForm()
        {
            selectedSubjectId = 0;
            txtCode.Clear();
            txtTitle.Clear();
            cboProgram.SelectedIndex = -1;
            nudUnits.Value = 3;
            cboYearLevel.SelectedIndex = 0;
            cboSemester.SelectedIndex = 0;
            dgvSubjects.ClearSelection();
            SetEditMode(false);
            txtCode.Focus();
        }

        private void SetEditMode(bool editing)
        {
            AppTheme.SetButtonEnabled(btnAdd, !editing, AppTheme.ButtonAdd);
            AppTheme.SetButtonEnabled(btnUpdate, editing, AppTheme.ButtonUpdate);
            AppTheme.SetButtonEnabled(btnDelete, editing, AppTheme.ButtonDelete);
            lblFormTitle.Text = editing ? "Edit Subject" : "Add New Subject";
            AppTheme.UpdateFormModeBadge(pnlForm, lblFormTitle, editing);
        }
    }
}
