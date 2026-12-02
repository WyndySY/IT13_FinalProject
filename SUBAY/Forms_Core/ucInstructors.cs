using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using SUBAY.DataAccess;
using SUBAY.Helpers;

namespace SUBAY.Forms_Core
{
    /// <summary>
    /// Instructors screen. Works with the "Instructors" table:
    ///   InstructorID (auto), EmployeeNo (unique), FirstName, LastName,
    ///   Department, Email (optional, unique), ContactNo (optional), Status
    ///
    /// Same pattern as ucPrograms:
    ///   LoadData -> row click -> ValidateInput -> Add/Update/Delete -> ClearForm
    /// </summary>
    public partial class ucInstructors : UserControl
    {
        // 0 = "Add" mode; otherwise the InstructorID being edited.
        private int selectedInstructorId = 0;

        public ucInstructors()
        {
            InitializeComponent();
        }

        private void ucInstructors_Load(object sender, EventArgs e)
        {
            AppTheme.StyleGrid(dgvInstructors);
            LoadDepartments();
            ClearForm();
            LoadInstructors();
        }

        // =====================================================================
        //  READ
        // =====================================================================
        private void LoadInstructors()
        {
            string search = txtSearch.Text.Trim();

            // FirstName and LastName are loaded separately (hidden) so a row click
            // can fill the two boxes, plus a combined "Full Name" for display.
            string query =
                "SELECT InstructorID, FirstName, LastName, " +
                "       EmployeeNo AS [Employee No], " +
                "       LastName + ', ' + FirstName AS [Full Name], " +
                "       Department, Email, ContactNo AS [Contact No], Status " +
                "FROM Instructors " +
                "WHERE @Search = '' OR EmployeeNo LIKE @Like OR FirstName LIKE @Like " +
                "   OR LastName LIKE @Like OR Department LIKE @Like " +
                "ORDER BY LastName, FirstName";

            SqlParameter[] parameters =
            {
                new SqlParameter("@Search", search),
                new SqlParameter("@Like", "%" + search + "%")
            };

            dgvInstructors.DataSource = DatabaseHelper.ExecuteQuery(query, parameters);

            // Hide the columns only the code needs.
            foreach (string col in new[] { "InstructorID", "FirstName", "LastName" })
                if (dgvInstructors.Columns.Contains(col))
                    dgvInstructors.Columns[col].Visible = false;

            if (dgvInstructors.Columns.Contains("Full Name"))
            {
                dgvInstructors.Columns["Employee No"].FillWeight = 70;
                dgvInstructors.Columns["Full Name"].FillWeight = 120;
                dgvInstructors.Columns["Department"].FillWeight = 110;
                dgvInstructors.Columns["Email"].FillWeight = 130;
                dgvInstructors.Columns["Contact No"].FillWeight = 80;
                dgvInstructors.Columns["Status"].FillWeight = 55;
            }

            lblCount.Text = dgvInstructors.Rows.Count + " record(s)";
        }

        /// <summary>
        /// Fills the Department dropdown with departments already in the database.
        /// The user can still TYPE a new department (DropDownStyle = DropDown).
        /// </summary>
        private void LoadDepartments()
        {
            string typed = cboDepartment.Text;

            DataTable departments = DatabaseHelper.ExecuteQuery(
                "SELECT DISTINCT Department FROM Instructors ORDER BY Department");

            cboDepartment.Items.Clear();
            foreach (DataRow row in departments.Rows)
                cboDepartment.Items.Add(row["Department"].ToString());

            cboDepartment.Text = typed;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadInstructors();
        }

        private void dgvInstructors_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvInstructors.ClearSelection();
        }

        // =====================================================================
        //  Row click -> "Edit" mode
        // =====================================================================
        private void dgvInstructors_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvInstructors.Rows[e.RowIndex];

            selectedInstructorId = Convert.ToInt32(row.Cells["InstructorID"].Value);
            txtEmployeeNo.Text = row.Cells["Employee No"].Value.ToString();
            txtFirstName.Text = row.Cells["FirstName"].Value.ToString();
            txtLastName.Text = row.Cells["LastName"].Value.ToString();
            cboDepartment.Text = row.Cells["Department"].Value.ToString();
            txtEmail.Text = row.Cells["Email"].Value.ToString();
            txtContactNo.Text = row.Cells["Contact No"].Value.ToString();
            cboStatus.SelectedItem = row.Cells["Status"].Value.ToString();

            SetEditMode(true);
        }

        // =====================================================================
        //  CREATE
        // =====================================================================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            string query =
                "INSERT INTO Instructors (EmployeeNo, FirstName, LastName, Department, Email, ContactNo, Status) " +
                "VALUES (@EmployeeNo, @FirstName, @LastName, @Department, @Email, @ContactNo, @Status)";

            if (DatabaseHelper.ExecuteNonQuery(query, BuildParameters()) > 0)
            {
                MessageBox.Show("Instructor added successfully.", "SUBAY",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                AfterSave();
            }
        }

        // =====================================================================
        //  UPDATE
        // =====================================================================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedInstructorId == 0) return;
            if (!ValidateInput()) return;

            string query =
                "UPDATE Instructors SET EmployeeNo = @EmployeeNo, FirstName = @FirstName, " +
                "       LastName = @LastName, Department = @Department, Email = @Email, " +
                "       ContactNo = @ContactNo, Status = @Status " +
                "WHERE InstructorID = @ID";

            if (DatabaseHelper.ExecuteNonQuery(query, BuildParameters()) > 0)
            {
                MessageBox.Show("Instructor updated successfully.", "SUBAY",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                AfterSave();
            }
        }

        // =====================================================================
        //  DELETE
        // =====================================================================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedInstructorId == 0) return;

            // Instructors are linked to ClassSchedules (they teach classes).
            object usage = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM ClassSchedules WHERE InstructorID = @ID",
                new[] { new SqlParameter("@ID", selectedInstructorId) });

            if (usage == null) return;

            if (Convert.ToInt32(usage) > 0)
            {
                MessageBox.Show(
                    "This instructor cannot be deleted because they are assigned to class schedules.\n\n" +
                    "Tip: set their Status to \"Inactive\" instead.",
                    "SUBAY - Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fullName = txtFirstName.Text.Trim() + " " + txtLastName.Text.Trim();
            if (MessageBox.Show("Delete the instructor \"" + fullName + "\"?\nThis cannot be undone.",
                    "SUBAY - Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            if (DatabaseHelper.ExecuteNonQuery("DELETE FROM Instructors WHERE InstructorID = @ID",
                    new[] { new SqlParameter("@ID", selectedInstructorId) }) > 0)
            {
                MessageBox.Show("Instructor deleted.", "SUBAY",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                AfterSave();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // =====================================================================
        //  Validation (rules come from the Instructors table)
        // =====================================================================
        private bool ValidateInput()
        {
            string employeeNo = txtEmployeeNo.Text.Trim();
            string email = txtEmail.Text.Trim();
            string contact = txtContactNo.Text.Trim();

            // ---- Required fields (NOT NULL columns) ----
            if (employeeNo == "")
                return Warn("Please enter the Employee No.", txtEmployeeNo);
            if (txtFirstName.Text.Trim() == "")
                return Warn("Please enter the First Name.", txtFirstName);
            if (txtLastName.Text.Trim() == "")
                return Warn("Please enter the Last Name.", txtLastName);
            if (cboDepartment.Text.Trim() == "")
                return Warn("Please enter or choose a Department.", cboDepartment);
            if (cboDepartment.Text.Trim().Length > 100)
                return Warn("Department must be 100 characters or less.", cboDepartment);
            if (cboStatus.SelectedIndex < 0)
                return Warn("Please choose a Status.", cboStatus);

            // ---- Format checks ----
            if (email != "" && !IsValidEmail(email))
                return Warn("Please enter a valid email address (e.g. juan@school.edu).", txtEmail);

            // Digits, spaces, +, -, ( ) only. Example: 0917-123-4567 or +63 917 123 4567
            if (contact != "" && !Regex.IsMatch(contact, @"^[0-9+\-\s()]+$"))
                return Warn("Contact No may only contain numbers, spaces, +, - and ( ).", txtContactNo);

            // ---- UNIQUE: Employee No ----
            object sameEmpNo = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Instructors WHERE EmployeeNo = @EmployeeNo AND InstructorID <> @ID",
                new[] { new SqlParameter("@EmployeeNo", employeeNo), new SqlParameter("@ID", selectedInstructorId) });
            if (sameEmpNo == null) return false;
            if (Convert.ToInt32(sameEmpNo) > 0)
                return Warn("The Employee No \"" + employeeNo + "\" already exists.", txtEmployeeNo);

            // ---- UNIQUE: Email ----
            if (email != "")
            {
                object sameEmail = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Instructors WHERE Email = @Email AND InstructorID <> @ID",
                    new[] { new SqlParameter("@Email", email), new SqlParameter("@ID", selectedInstructorId) });
                if (sameEmail == null) return false;
                if (Convert.ToInt32(sameEmail) > 0)
                    return Warn("The email \"" + email + "\" is already used by another instructor.", txtEmail);
            }
            else if (!EmailFixApplied())
            {
                // DATABASE LIMIT: the Email column is "NULL UNIQUE". In SQL Server this
                // means only ONE instructor may have an empty email. The fix is in
                // Database/Fix_UniqueEmails.sql. Until it's run, we warn here instead of
                // letting SQL Server show a confusing error. Once the fix is run,
                // EmailFixApplied() returns true and this check switches itself off.
                object noEmail = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Instructors WHERE Email IS NULL AND InstructorID <> @ID",
                    new[] { new SqlParameter("@ID", selectedInstructorId) });
                if (noEmail == null) return false;
                if (Convert.ToInt32(noEmail) > 0)
                    return Warn("Please enter an email address.\n\n" +
                                "The database currently allows only ONE instructor without an email, " +
                                "and another instructor already has no email.", txtEmail);
            }

            return true;
        }

        /// <summary>
        /// True if Database/Fix_UniqueEmails.sql has been run
        /// (it creates an index named UX_Instructors_Email).
        /// </summary>
        private static bool EmailFixApplied()
        {
            object found = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM sys.indexes WHERE name = 'UX_Instructors_Email'");
            return found != null && Convert.ToInt32(found) > 0;
        }

        private static bool IsValidEmail(string email)
        {
            try
            {
                var address = new System.Net.Mail.MailAddress(email);
                return address.Address == email && email.Contains(".");
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private bool Warn(string message, Control focusControl)
        {
            MessageBox.Show(message, "SUBAY - Check Input",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            focusControl.Focus();
            return false;
        }

        /// <summary>Optional boxes become NULL in the database when left empty.</summary>
        private static object NullIfEmpty(string value)
        {
            value = value.Trim();
            return value == "" ? (object)DBNull.Value : value;
        }

        private SqlParameter[] BuildParameters()
        {
            return new[]
            {
                new SqlParameter("@ID", selectedInstructorId),
                new SqlParameter("@EmployeeNo", txtEmployeeNo.Text.Trim()),
                new SqlParameter("@FirstName", txtFirstName.Text.Trim()),
                new SqlParameter("@LastName", txtLastName.Text.Trim()),
                new SqlParameter("@Department", cboDepartment.Text.Trim()),
                new SqlParameter("@Email", NullIfEmpty(txtEmail.Text)),
                new SqlParameter("@ContactNo", NullIfEmpty(txtContactNo.Text)),
                new SqlParameter("@Status", cboStatus.SelectedItem.ToString())
            };
        }

        /// <summary>After Add/Update/Delete: reset the form and refresh everything.</summary>
        private void AfterSave()
        {
            ClearForm();
            LoadDepartments();   // a new department may have been typed
            LoadInstructors();
        }

        private void ClearForm()
        {
            selectedInstructorId = 0;
            txtEmployeeNo.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            cboDepartment.Text = "";
            txtEmail.Clear();
            txtContactNo.Clear();
            cboStatus.SelectedItem = "Active";
            dgvInstructors.ClearSelection();
            SetEditMode(false);
            txtEmployeeNo.Focus();
        }

        private void SetEditMode(bool editing)
        {
            AppTheme.SetButtonEnabled(btnAdd, !editing, AppTheme.ButtonAdd);
            AppTheme.SetButtonEnabled(btnUpdate, editing, AppTheme.ButtonUpdate);
            AppTheme.SetButtonEnabled(btnDelete, editing, AppTheme.ButtonDelete);
            lblFormTitle.Text = editing ? "Edit Instructor" : "Add New Instructor";
        }
    }
}
