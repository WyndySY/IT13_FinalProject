using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using SUBAY.DataAccess;
using SUBAY.Helpers;

namespace SUBAY.Forms_Core
{
    public partial class ucPrograms : UserControl
    {
        private int selectedProgramId = 0;

        public ucPrograms()
        {
            InitializeComponent();
        }

        private void ucPrograms_Load(object sender, EventArgs e)
        {
            AppTheme.StyleMasterScreen(
                pnlForm, pnlList, lblFormTitle,
                txtSearch, "Search by program code or name...",
                dgvPrograms, btnAdd, btnUpdate, btnDelete, btnClear);
            ClearForm();
            LoadPrograms();
        }

        private void LoadPrograms()
        {
            string search = txtSearch.Text.Trim();

            string query =
                "SELECT ProgramID, ProgramCode AS [Code], ProgramName AS [Program Name], " +
                "       Description, Status " +
                "FROM Programs " +
                "WHERE @Search = '' OR ProgramCode LIKE @Like OR ProgramName LIKE @Like " +
                "ORDER BY ProgramCode";

            SqlParameter[] parameters =
            {
                new SqlParameter("@Search", search),
                new SqlParameter("@Like", "%" + search + "%")
            };

            dgvPrograms.DataSource = DatabaseHelper.ExecuteQuery(query, parameters);

            if (dgvPrograms.Columns.Contains("ProgramID"))
                dgvPrograms.Columns["ProgramID"].Visible = false;

            if (dgvPrograms.Columns.Contains("Code"))
            {
                dgvPrograms.Columns["Code"].FillWeight = 50;
                dgvPrograms.Columns["Program Name"].FillWeight = 140;
                dgvPrograms.Columns["Description"].FillWeight = 140;
                dgvPrograms.Columns["Status"].FillWeight = 50;
            }

            lblCount.Text = dgvPrograms.Rows.Count + " record(s)";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadPrograms();
        }

        private void dgvPrograms_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvPrograms.ClearSelection();
        }

        private void dgvPrograms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvPrograms.Rows[e.RowIndex];

            selectedProgramId = Convert.ToInt32(row.Cells["ProgramID"].Value);
            txtCode.Text = row.Cells["Code"].Value.ToString();
            txtName.Text = row.Cells["Program Name"].Value.ToString();
            txtDescription.Text = row.Cells["Description"].Value.ToString();
            cboStatus.SelectedItem = row.Cells["Status"].Value.ToString();

            SetEditMode(true);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            string query =
                "INSERT INTO Programs (ProgramCode, ProgramName, Description, Status) " +
                "VALUES (@Code, @Name, @Description, @Status)";

            int rows = DatabaseHelper.ExecuteNonQuery(query, BuildParameters());

            if (rows > 0)
            {
                MessageBox.Show("Program added successfully.", "SUBAY",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadPrograms();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedProgramId == 0) return;
            if (!ValidateInput()) return;

            string query =
                "UPDATE Programs SET ProgramCode = @Code, ProgramName = @Name, " +
                "       Description = @Description, Status = @Status " +
                "WHERE ProgramID = @ID";

            int rows = DatabaseHelper.ExecuteNonQuery(query, BuildParameters());

            if (rows > 0)
            {
                MessageBox.Show("Program updated successfully.", "SUBAY",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadPrograms();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProgramId == 0) return;

            string usageQuery =
                "SELECT (SELECT COUNT(*) FROM Students WHERE ProgramID = @ID) + " +
                "       (SELECT COUNT(*) FROM Subjects WHERE ProgramID = @ID) + " +
                "       (SELECT COUNT(*) FROM Sections WHERE ProgramID = @ID)";

            object usage = DatabaseHelper.ExecuteScalar(usageQuery,
                new[] { new SqlParameter("@ID", selectedProgramId) });

            if (usage == null) return;

            if (Convert.ToInt32(usage) > 0)
            {
                MessageBox.Show(
                    "This program cannot be deleted because students, subjects or sections are using it.\n\n" +
                    "Tip: set its Status to \"Inactive\" instead.",
                    "SUBAY - Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Delete the program \"" + txtCode.Text + "\"?\nThis cannot be undone.",
                "SUBAY - Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes) return;

            int rows = DatabaseHelper.ExecuteNonQuery(
                "DELETE FROM Programs WHERE ProgramID = @ID",
                new[] { new SqlParameter("@ID", selectedProgramId) });

            if (rows > 0)
            {
                MessageBox.Show("Program deleted.", "SUBAY",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadPrograms();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private bool ValidateInput()
        {
            string code = txtCode.Text.Trim();
            string name = txtName.Text.Trim();

            if (code == "")
                return Warn("Please enter the Program Code (e.g. BSIT).", txtCode);

            if (name == "")
                return Warn("Please enter the Program Name.", txtName);

            if (cboStatus.SelectedIndex < 0)
                return Warn("Please choose a Status.", cboStatus);

            object count = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Programs WHERE ProgramCode = @Code AND ProgramID <> @ID",
                new[]
                {
                    new SqlParameter("@Code", code),
                    new SqlParameter("@ID", selectedProgramId)
                });

            if (count == null) return false;

            if (Convert.ToInt32(count) > 0)
                return Warn("The Program Code \"" + code + "\" already exists.", txtCode);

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
            string description = txtDescription.Text.Trim();

            return new[]
            {
                new SqlParameter("@ID", selectedProgramId),
                new SqlParameter("@Code", txtCode.Text.Trim()),
                new SqlParameter("@Name", txtName.Text.Trim()),
                new SqlParameter("@Description", description == "" ? (object)DBNull.Value : description),
                new SqlParameter("@Status", cboStatus.SelectedItem.ToString())
            };
        }

        private void ClearForm()
        {
            selectedProgramId = 0;
            txtCode.Clear();
            txtName.Clear();
            txtDescription.Clear();
            cboStatus.SelectedItem = "Active";
            dgvPrograms.ClearSelection();
            SetEditMode(false);
            txtCode.Focus();
        }

        private void SetEditMode(bool editing)
        {
            AppTheme.SetButtonEnabled(btnAdd, !editing, AppTheme.ButtonAdd);
            AppTheme.SetButtonEnabled(btnUpdate, editing, AppTheme.ButtonUpdate);
            AppTheme.SetButtonEnabled(btnDelete, editing, AppTheme.ButtonDelete);
            lblFormTitle.Text = editing ? "Edit Program" : "Add New Program";
            AppTheme.UpdateFormModeBadge(pnlForm, lblFormTitle, editing);
        }
    }
}
