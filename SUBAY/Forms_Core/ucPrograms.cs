using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using SUBAY.DataAccess;
using SUBAY.Helpers;

namespace SUBAY.Forms_Core
{
    /// <summary>
    /// Programs screen (BSIT, BSCS, ...). Works with the "Programs" table:
    ///   ProgramID (auto number), ProgramCode (unique), ProgramName,
    ///   Description (optional), Status ('Active' / 'Inactive')
    ///
    /// THIS SCREEN IS THE TEMPLATE for the other data screens.
    /// The pattern is always:
    ///   LoadData()      -> SELECT, fill the table
    ///   Row click       -> copy the row into the input boxes
    ///   ValidateInput() -> check the boxes before saving
    ///   Add / Update / Delete -> INSERT / UPDATE / DELETE, then reload
    ///   ClearForm()     -> empty the boxes, back to "Add" mode
    /// </summary>
    public partial class ucPrograms : UserControl
    {
        // 0 = nothing selected ("Add" mode).
        // Any other number = the ProgramID of the row being edited ("Edit" mode).
        private int selectedProgramId = 0;

        public ucPrograms()
        {
            InitializeComponent();
        }

        private void ucPrograms_Load(object sender, EventArgs e)
        {
            AppTheme.StyleGrid(dgvPrograms);
            ClearForm();
            LoadPrograms();
        }

        // =====================================================================
        //  READ: load the table (with optional search)
        // =====================================================================
        private void LoadPrograms()
        {
            string search = txtSearch.Text.Trim();

            // "AS [Code]" renames the column header shown in the table.
            // The WHERE line means: if the search box is empty, show everything;
            // otherwise show rows whose code OR name contains the search text.
            string query =
                "SELECT ProgramID, ProgramCode AS [Code], ProgramName AS [Program Name], " +
                "       Description, Status " +
                "FROM Programs " +
                "WHERE @Search = '' OR ProgramCode LIKE @Like OR ProgramName LIKE @Like " +
                "ORDER BY ProgramCode";

            SqlParameter[] parameters =
            {
                new SqlParameter("@Search", search),
                new SqlParameter("@Like", "%" + search + "%")   // % means "anything here"
            };

            dgvPrograms.DataSource = DatabaseHelper.ExecuteQuery(query, parameters);

            // The ID is needed by the code, but users don't need to see it.
            if (dgvPrograms.Columns.Contains("ProgramID"))
                dgvPrograms.Columns["ProgramID"].Visible = false;

            // Give the long text columns more room.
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
            // Re-run the search every time the user types a letter.
            LoadPrograms();
        }

        private void dgvPrograms_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            // The grid auto-selects the first row after loading; we don't want that.
            dgvPrograms.ClearSelection();
        }

        // =====================================================================
        //  Clicking a row copies it into the input boxes ("Edit" mode)
        // =====================================================================
        private void dgvPrograms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   // -1 = the header row was clicked

            DataGridViewRow row = dgvPrograms.Rows[e.RowIndex];

            selectedProgramId = Convert.ToInt32(row.Cells["ProgramID"].Value);
            txtCode.Text = row.Cells["Code"].Value.ToString();
            txtName.Text = row.Cells["Program Name"].Value.ToString();
            txtDescription.Text = row.Cells["Description"].Value.ToString();   // NULL becomes ""
            cboStatus.SelectedItem = row.Cells["Status"].Value.ToString();

            SetEditMode(true);
        }

        // =====================================================================
        //  CREATE: Add button
        // =====================================================================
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

        // =====================================================================
        //  UPDATE: Update button
        // =====================================================================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedProgramId == 0) return;
            if (!ValidateInput()) return;

            // The WHERE line is VERY important: without it, EVERY row would change!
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

        // =====================================================================
        //  DELETE: Delete button
        // =====================================================================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProgramId == 0) return;

            // A program can't be deleted while students, subjects or sections
            // still point to it (the database's FOREIGN KEYs would refuse anyway).
            // We check first so we can show a friendly message.
            string usageQuery =
                "SELECT (SELECT COUNT(*) FROM Students WHERE ProgramID = @ID) + " +
                "       (SELECT COUNT(*) FROM Subjects WHERE ProgramID = @ID) + " +
                "       (SELECT COUNT(*) FROM Sections WHERE ProgramID = @ID)";

            object usage = DatabaseHelper.ExecuteScalar(usageQuery,
                new[] { new SqlParameter("@ID", selectedProgramId) });

            if (usage == null) return;   // a database error was already shown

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

        // =====================================================================
        //  Helpers
        // =====================================================================

        /// <summary>
        /// Checks the input boxes. Returns true if everything is OK.
        /// The rules come from the Programs table in SubayDB_Init.sql.
        /// </summary>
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

            // ProgramCode is UNIQUE in the database: no two programs may share a code.
            // "ProgramID <> @ID" ignores the row we are currently editing.
            object count = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Programs WHERE ProgramCode = @Code AND ProgramID <> @ID",
                new[]
                {
                    new SqlParameter("@Code", code),
                    new SqlParameter("@ID", selectedProgramId)
                });

            if (count == null) return false;   // database error already shown

            if (Convert.ToInt32(count) > 0)
                return Warn("The Program Code \"" + code + "\" already exists.", txtCode);

            return true;
        }

        /// <summary>Shows a warning, moves the cursor to the problem box, returns false.</summary>
        private bool Warn(string message, Control focusControl)
        {
            MessageBox.Show(message, "SUBAY - Check Input",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            focusControl.Focus();
            return false;
        }

        /// <summary>
        /// Builds the @parameters used by INSERT and UPDATE.
        /// A NEW array is made every time, because one SqlParameter
        /// can't be used by two different commands.
        /// </summary>
        private SqlParameter[] BuildParameters()
        {
            string description = txtDescription.Text.Trim();

            return new[]
            {
                new SqlParameter("@ID", selectedProgramId),
                new SqlParameter("@Code", txtCode.Text.Trim()),
                new SqlParameter("@Name", txtName.Text.Trim()),
                // Description is optional: save NULL (empty) instead of ""
                new SqlParameter("@Description", description == "" ? (object)DBNull.Value : description),
                new SqlParameter("@Status", cboStatus.SelectedItem.ToString())
            };
        }

        /// <summary>Empties the boxes and returns to "Add" mode.</summary>
        private void ClearForm()
        {
            selectedProgramId = 0;
            txtCode.Clear();
            txtName.Clear();
            txtDescription.Clear();
            cboStatus.SelectedItem = "Active";   // new programs are Active by default
            dgvPrograms.ClearSelection();
            SetEditMode(false);
            txtCode.Focus();
        }

        /// <summary>
        /// Add mode  (editing = false): only Add works.
        /// Edit mode (editing = true) : Update and Delete work, Add is off
        ///                              (so you don't add a duplicate by mistake).
        /// </summary>
        private void SetEditMode(bool editing)
        {
            AppTheme.SetButtonEnabled(btnAdd, !editing, AppTheme.ButtonAdd);
            AppTheme.SetButtonEnabled(btnUpdate, editing, AppTheme.ButtonUpdate);
            AppTheme.SetButtonEnabled(btnDelete, editing, AppTheme.ButtonDelete);
            lblFormTitle.Text = editing ? "Edit Program" : "Add New Program";
        }
    }
}
