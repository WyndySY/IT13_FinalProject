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
    /// User Accounts screen (ADMIN ONLY): who can log in to SUBAY, and as what.
    /// Works with the "Users" table:
    ///   UserID (auto), Username (UNIQUE), PasswordHash, FullName,
    ///   Role ('Admin','Registrar','Instructor'), Status ('Active','Inactive'), CreatedAt
    ///
    /// What each role can open is decided in frmMain.ApplyRolePermissions().
    ///
    /// Safety rules on this screen:
    ///   - you can't delete, deactivate, or remove Admin from YOUR OWN account
    ///   - there must always be at least ONE active Admin left
    ///   - when editing, a blank password means "keep the current password"
    ///
    /// NOTE: the team's database stores the password as plain text in
    /// PasswordHash (the login screen compares it directly). Hashing can be
    /// added later in ONE place (here + frmLogin).
    /// </summary>
    public partial class ucUsers : UserControl
    {
        private const int MinPasswordLength = 6;

        // 0 = "Add" mode; otherwise the UserID being edited.
        private int selectedUserId = 0;

        public ucUsers()
        {
            InitializeComponent();
        }

        private void ucUsers_Load(object sender, EventArgs e)
        {
            AppTheme.StyleGrid(dgvUsers);
            ClearForm();
            LoadUsers();
        }

        // =====================================================================
        //  READ
        // =====================================================================
        private void LoadUsers()
        {
            string search = txtSearch.Text.Trim();

            // The password is NOT selected: it should never be shown in a table.
            string query =
                "SELECT UserID, Username, FullName AS [Full Name], Role, Status, " +
                "       CONVERT(VARCHAR(10), CreatedAt, 120) AS [Created] " +
                "FROM Users " +
                "WHERE @Search = '' OR Username LIKE @Like OR FullName LIKE @Like OR Role LIKE @Like " +
                "ORDER BY CASE Role WHEN 'Admin' THEN 1 WHEN 'Registrar' THEN 2 ELSE 3 END, Username";

            dgvUsers.DataSource = DatabaseHelper.ExecuteQuery(query, new[]
            {
                new SqlParameter("@Search", search),
                new SqlParameter("@Like", "%" + search + "%")
            });

            if (dgvUsers.Columns.Contains("UserID"))
            {
                dgvUsers.Columns["UserID"].Visible = false;
                dgvUsers.Columns["Username"].FillWeight = 90;
                dgvUsers.Columns["Full Name"].FillWeight = 140;
                dgvUsers.Columns["Role"].FillWeight = 75;
                dgvUsers.Columns["Status"].FillWeight = 65;
                dgvUsers.Columns["Created"].FillWeight = 75;
            }

            lblCount.Text = dgvUsers.Rows.Count + " record(s)";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void dgvUsers_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvUsers.ClearSelection();
        }

        // =====================================================================
        //  Row click -> "Edit" mode
        // =====================================================================
        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvUsers.Rows[e.RowIndex];
            selectedUserId = Convert.ToInt32(row.Cells["UserID"].Value);
            txtUsername.Text = row.Cells["Username"].Value.ToString();
            txtFullName.Text = row.Cells["Full Name"].Value.ToString();
            cboRole.SelectedItem = row.Cells["Role"].Value.ToString();
            cboStatus.SelectedItem = row.Cells["Status"].Value.ToString();
            txtPassword.Clear();
            txtConfirm.Clear();

            SetEditMode(true);
        }

        // =====================================================================
        //  CREATE
        // =====================================================================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            int rows = DatabaseHelper.ExecuteNonQuery(
                "INSERT INTO Users (Username, PasswordHash, FullName, Role, Status) " +
                "VALUES (@Username, @Password, @FullName, @Role, @Status)",
                BuildParameters());

            if (rows > 0)
            {
                MessageBox.Show("Account created.\n\nUsername: " + txtUsername.Text.Trim() +
                                "\nRole: " + cboRole.Text,
                    "SUBAY", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AfterSave();
            }
        }

        // =====================================================================
        //  UPDATE
        // =====================================================================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedUserId == 0) return;
            if (!ValidateInput()) return;

            // Only change the password if a new one was typed.
            bool changePassword = txtPassword.Text != "";
            string query =
                "UPDATE Users SET Username = @Username, FullName = @FullName, Role = @Role, Status = @Status" +
                (changePassword ? ", PasswordHash = @Password" : "") +
                " WHERE UserID = @ID";

            int rows = DatabaseHelper.ExecuteNonQuery(query, BuildParameters());
            if (rows > 0)
            {
                // Editing your own account -> refresh the logged-in user's details.
                if (selectedUserId == CurrentUser.UserID)
                    CurrentUser.SignIn(selectedUserId, txtUsername.Text.Trim(), txtFullName.Text.Trim(), cboRole.Text);

                MessageBox.Show("Account updated." + (changePassword ? "\nThe password was changed." : ""),
                    "SUBAY", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AfterSave();
            }
        }

        // =====================================================================
        //  DELETE
        // =====================================================================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedUserId == 0) return;

            if (selectedUserId == CurrentUser.UserID)
            {
                MessageBox.Show("You can't delete your own account while you are logged in with it.",
                    "SUBAY - Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (IsActiveAdminInDatabase(selectedUserId) && OtherActiveAdmins(selectedUserId) == 0)
            {
                MessageBox.Show("This is the LAST active Admin account, so it can't be deleted.",
                    "SUBAY - Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete the account \"" + txtUsername.Text.Trim() + "\"?\n\n" +
                                "Tip: set Status to Inactive instead if the person may come back.",
                    "SUBAY - Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            int rows = DatabaseHelper.ExecuteNonQuery("DELETE FROM Users WHERE UserID = @ID",
                new[] { new SqlParameter("@ID", selectedUserId) });

            if (rows > 0)
            {
                MessageBox.Show("Account deleted.", "SUBAY", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AfterSave();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            txtConfirm.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        // =====================================================================
        //  Validation
        // =====================================================================
        private bool ValidateInput()
        {
            string username = txtUsername.Text.Trim();
            string fullName = txtFullName.Text.Trim();

            if (username == "")
                return Warn("Please enter a Username.", txtUsername);
            if (username.Length < 4)
                return Warn("Username must be at least 4 characters.", txtUsername);
            if (!Regex.IsMatch(username, @"^[A-Za-z0-9._]+$"))
                return Warn("Username may only contain letters, numbers, dots (.) and underscores (_).\nNo spaces.", txtUsername);

            if (fullName == "")
                return Warn("Please enter the Full Name.", txtFullName);

            if (cboRole.SelectedIndex < 0)
                return Warn("Please choose a Role.", cboRole);
            if (cboStatus.SelectedIndex < 0)
                return Warn("Please choose a Status.", cboStatus);

            // Password: required when adding; optional when editing (blank = keep).
            bool adding = selectedUserId == 0;
            if (adding || txtPassword.Text != "" || txtConfirm.Text != "")
            {
                if (txtPassword.Text == "")
                    return Warn("Please enter a Password.", txtPassword);
                if (txtPassword.Text.Length < MinPasswordLength)
                    return Warn("Password must be at least " + MinPasswordLength + " characters.", txtPassword);
                if (txtPassword.Text.Contains(" "))
                    return Warn("Password must not contain spaces.", txtPassword);
                if (txtPassword.Text != txtConfirm.Text)
                    return Warn("Password and Confirm Password do not match.", txtConfirm);
            }

            // Username must be unique (SQL Server compares without case: "Admin" = "admin").
            object count = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Users WHERE Username = @Username AND UserID <> @ID",
                new[] { new SqlParameter("@Username", username), new SqlParameter("@ID", selectedUserId) });
            if (Convert.ToInt32(count ?? 0) > 0)
                return Warn("The username \"" + username + "\" is already taken.", txtUsername);

            bool staysActiveAdmin = cboRole.Text == "Admin" && cboStatus.Text == "Active";

            // Protect your own account.
            if (selectedUserId == CurrentUser.UserID && !staysActiveAdmin)
                return Warn("You can't remove Admin rights from, or deactivate, your own account.\n" +
                            "Ask another Admin to do it.", cboRole);

            // Never leave the system without an active Admin.
            if (!adding && !staysActiveAdmin && IsActiveAdminInDatabase(selectedUserId) &&
                OtherActiveAdmins(selectedUserId) == 0)
                return Warn("This is the LAST active Admin account.\nIt must stay an active Admin.", cboRole);

            return true;
        }

        // =====================================================================
        //  Helpers
        // =====================================================================
        private bool IsActiveAdminInDatabase(int userId)
        {
            object result = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Users WHERE UserID = @ID AND Role = 'Admin' AND Status = 'Active'",
                new[] { new SqlParameter("@ID", userId) });
            return Convert.ToInt32(result ?? 0) > 0;
        }

        private int OtherActiveAdmins(int userId)
        {
            object result = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Users WHERE UserID <> @ID AND Role = 'Admin' AND Status = 'Active'",
                new[] { new SqlParameter("@ID", userId) });
            return Convert.ToInt32(result ?? 0);
        }

        private bool Warn(string message, Control focusControl)
        {
            MessageBox.Show(message, "SUBAY - Check Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            focusControl.Focus();
            return false;
        }

        private SqlParameter[] BuildParameters()
        {
            return new[]
            {
                new SqlParameter("@ID", selectedUserId),
                new SqlParameter("@Username", txtUsername.Text.Trim()),
                new SqlParameter("@Password", txtPassword.Text),
                new SqlParameter("@FullName", txtFullName.Text.Trim()),
                new SqlParameter("@Role", cboRole.Text),
                new SqlParameter("@Status", cboStatus.Text)
            };
        }

        private void AfterSave()
        {
            ClearForm();
            LoadUsers();
        }

        private void ClearForm()
        {
            selectedUserId = 0;
            txtUsername.Clear();
            txtFullName.Clear();
            cboRole.SelectedIndex = 1;     // Registrar (the most common new account)
            cboStatus.SelectedIndex = 0;   // Active
            txtPassword.Clear();
            txtConfirm.Clear();
            chkShowPassword.Checked = false;
            dgvUsers.ClearSelection();
            SetEditMode(false);
            txtUsername.Focus();
        }

        private void SetEditMode(bool editing)
        {
            AppTheme.SetButtonEnabled(btnAdd, !editing, AppTheme.ButtonAdd);
            AppTheme.SetButtonEnabled(btnUpdate, editing, AppTheme.ButtonUpdate);
            AppTheme.SetButtonEnabled(btnDelete, editing, AppTheme.ButtonDelete);

            lblFormTitle.Text = editing ? "Edit Account" : "Add New Account";
            lblPassword.Text = editing ? "New Password" : "Password *";
            lblConfirm.Text = editing ? "Confirm New Password" : "Confirm Password *";
            lblPasswordHint.Text = editing
                ? "Leave both password boxes blank to keep the current password."
                : "At least " + MinPasswordLength + " characters, no spaces.";
        }
    }
}
