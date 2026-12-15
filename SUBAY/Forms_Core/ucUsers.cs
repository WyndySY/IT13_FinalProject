using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using SUBAY.DataAccess;
using SUBAY.Helpers;

namespace SUBAY.Forms_Core
{
    public partial class ucUsers : UserControl
    {
        private const int MinPasswordLength = 6;

        private int selectedUserId = 0;

        public ucUsers()
        {
            InitializeComponent();
        }

        private string loadedProfileRole = "";

        private void ucUsers_Load(object sender, EventArgs e)
        {
            AppTheme.StyleMasterScreen(
                pnlForm, pnlList, lblFormTitle,
                txtSearch, "Search by username, full name, or role...",
                dgvUsers, btnAdd, btnUpdate, btnDelete, btnClear);
            ClearForm();
            LoadUsers();
        }

        private void LoadProfileDropdown(string role)
        {
            if (loadedProfileRole == role && cboLinkedInstructor.DataSource != null)
                return;

            loadedProfileRole = role;

            if (role == "Instructor")
            {
                lblLinkedInstructor.Text = "Linked Instructor";
                cboLinkedInstructor.Enabled = true;
                DataTable instructors = DatabaseHelper.ExecuteQuery(
                    "SELECT InstructorID AS ProfileID, EmployeeNo + ' - ' + LastName + ', ' + FirstName AS Display " +
                    "FROM Instructors ORDER BY LastName, FirstName");
                AppTheme.BindAllOption(cboLinkedInstructor, instructors, "ProfileID", "Display", "-- None (Not Linked) --");
            }
            else if (role == "Student")
            {
                lblLinkedInstructor.Text = "Linked Student";
                cboLinkedInstructor.Enabled = true;
                DataTable students = DatabaseHelper.ExecuteQuery(
                    "SELECT StudentID AS ProfileID, StudentNo + ' - ' + LastName + ', ' + FirstName AS Display " +
                    "FROM Students ORDER BY LastName, FirstName");
                AppTheme.BindAllOption(cboLinkedInstructor, students, "ProfileID", "Display", "-- None (Not Linked) --");
            }
            else
            {
                lblLinkedInstructor.Text = "Linked Profile";
                cboLinkedInstructor.Enabled = false;
                DataTable empty = new DataTable();
                empty.Columns.Add("ProfileID", typeof(int));
                empty.Columns.Add("Display", typeof(string));
                AppTheme.BindAllOption(cboLinkedInstructor, empty, "ProfileID", "Display", "-- None (Not Applicable) --");
            }
        }

        private void cboRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadProfileDropdown(cboRole.Text);
        }

        private void LoadUsers()
        {
            string search = txtSearch.Text.Trim();

            string query =
                "SELECT u.UserID, u.InstructorID, u.StudentID, u.Username, u.FullName AS [Full Name], u.Role, " +
                "       CASE " +
                "           WHEN u.Role = 'Instructor' AND i.InstructorID IS NOT NULL THEN i.LastName + ', ' + i.FirstName " +
                "           WHEN u.Role = 'Student' AND st.StudentID IS NOT NULL THEN st.StudentNo + ' - ' + st.LastName + ', ' + st.FirstName " +
                "           ELSE '-' " +
                "       END AS [Linked Profile], " +
                "       u.Status, " +
                "       CONVERT(VARCHAR(10), u.CreatedAt, 120) AS [Created] " +
                "FROM Users u " +
                "LEFT JOIN Instructors i ON u.InstructorID = i.InstructorID " +
                "LEFT JOIN Students st ON u.StudentID = st.StudentID " +
                "WHERE @Search = '' OR u.Username LIKE @Like OR u.FullName LIKE @Like OR u.Role LIKE @Like " +
                "ORDER BY CASE u.Role WHEN 'Admin' THEN 1 WHEN 'Registrar' THEN 2 WHEN 'Instructor' THEN 3 ELSE 4 END, u.Username";

            dgvUsers.DataSource = DatabaseHelper.ExecuteQuery(query, new[]
            {
                new SqlParameter("@Search", search),
                new SqlParameter("@Like", "%" + search + "%")
            });

            foreach (string col in new[] { "UserID", "InstructorID", "StudentID" })
                if (dgvUsers.Columns.Contains(col))
                    dgvUsers.Columns[col].Visible = false;

            if (dgvUsers.Columns.Contains("Username"))
            {
                dgvUsers.Columns["Username"].FillWeight = 85;
                dgvUsers.Columns["Full Name"].FillWeight = 120;
                dgvUsers.Columns["Role"].FillWeight = 65;
                dgvUsers.Columns["Linked Profile"].FillWeight = 120;
                dgvUsers.Columns["Status"].FillWeight = 60;
                dgvUsers.Columns["Created"].FillWeight = 70;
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

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvUsers.Rows[e.RowIndex];
            selectedUserId = Convert.ToInt32(row.Cells["UserID"].Value);
            txtUsername.Text = row.Cells["Username"].Value.ToString();
            txtFullName.Text = row.Cells["Full Name"].Value.ToString();
            cboRole.SelectedItem = row.Cells["Role"].Value.ToString();
            cboStatus.SelectedItem = row.Cells["Status"].Value.ToString();
            object profileVal = cboRole.Text == "Instructor"
                ? row.Cells["InstructorID"].Value
                : (cboRole.Text == "Student" ? row.Cells["StudentID"].Value : DBNull.Value);

            if ((cboRole.Text == "Instructor" || cboRole.Text == "Student") &&
                profileVal != null && profileVal != DBNull.Value)
                cboLinkedInstructor.SelectedValue = Convert.ToInt32(profileVal);
            else if (cboLinkedInstructor.Items.Count > 0)
                cboLinkedInstructor.SelectedIndex = 0;
            txtPassword.Clear();
            txtConfirm.Clear();

            SetEditMode(true);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            int rows = DatabaseHelper.ExecuteNonQuery(
                "INSERT INTO Users (Username, PasswordHash, FullName, Role, InstructorID, StudentID, Status) " +
                "VALUES (@Username, @Password, @FullName, @Role, @InstructorID, @StudentID, @Status)",
                BuildParameters());

            if (rows > 0)
            {
                MessageBox.Show("Account created.\n\nUsername: " + txtUsername.Text.Trim() +
                                "\nRole: " + cboRole.Text,
                    "SUBAY", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AfterSave();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedUserId == 0) return;
            if (!ValidateInput()) return;

            bool changePassword = txtPassword.Text != "";
            string query =
                "UPDATE Users SET Username = @Username, FullName = @FullName, Role = @Role, " +
                "       InstructorID = @InstructorID, StudentID = @StudentID, Status = @Status" +
                (changePassword ? ", PasswordHash = @Password" : "") +
                " WHERE UserID = @ID";

            int rows = DatabaseHelper.ExecuteNonQuery(query, BuildParameters());
            if (rows > 0)
            {
                if (selectedUserId == CurrentUser.UserID)
                {
                    int linkedId = AppTheme.SelectedIntValue(cboLinkedInstructor);
                    int? instId = (cboRole.Text == "Instructor" && linkedId > 0) ? linkedId : (int?)null;
                    int? stuId = (cboRole.Text == "Student" && linkedId > 0) ? linkedId : (int?)null;
                    CurrentUser.SignIn(selectedUserId, txtUsername.Text.Trim(), txtFullName.Text.Trim(), cboRole.Text, instId, stuId);
                }

                MessageBox.Show("Account updated." + (changePassword ? "\nThe password was changed." : ""),
                    "SUBAY", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AfterSave();
            }
        }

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

        private bool ValidateInput()
        {
            string username = txtUsername.Text.Trim();
            string fullName = txtFullName.Text.Trim();

            if (username == "")
                return Warn("Please enter a Username.", txtUsername);
            if (username.Length < 4)
                return Warn("Username must be at least 4 characters.", txtUsername);
            if (!Regex.IsMatch(username, @"^[A-Za-z0-9._-]+$"))
                return Warn("Username may only contain letters, numbers, dots (.), underscores (_), and hyphens (-).\nNo spaces.", txtUsername);

            if (fullName == "")
                return Warn("Please enter the Full Name.", txtFullName);

            if (cboRole.SelectedIndex < 0)
                return Warn("Please choose a Role.", cboRole);
            if (cboStatus.SelectedIndex < 0)
                return Warn("Please choose a Status.", cboStatus);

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

            object count = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Users WHERE Username = @Username AND UserID <> @ID",
                new[] { new SqlParameter("@Username", username), new SqlParameter("@ID", selectedUserId) });
            if (Convert.ToInt32(count ?? 0) > 0)
                return Warn("The username \"" + username + "\" is already taken.", txtUsername);

            if (cboRole.Text == "Student")
            {
                int linkedStudentId = AppTheme.SelectedIntValue(cboLinkedInstructor);
                if (linkedStudentId > 0)
                {
                    object stuTaken = DatabaseHelper.ExecuteScalar(
                        "SELECT COUNT(*) FROM Users WHERE StudentID = @StudentID AND UserID <> @ID",
                        new[] { new SqlParameter("@StudentID", linkedStudentId), new SqlParameter("@ID", selectedUserId) });
                    if (Convert.ToInt32(stuTaken ?? 0) > 0)
                        return Warn("That student is already linked to another user account.", cboLinkedInstructor);
                }
            }

            bool staysActiveAdmin = cboRole.Text == "Admin" && cboStatus.Text == "Active";

            if (selectedUserId == CurrentUser.UserID && !staysActiveAdmin)
                return Warn("You can't remove Admin rights from, or deactivate, your own account.\n" +
                            "Ask another Admin to do it.", cboRole);

            if (!adding && !staysActiveAdmin && IsActiveAdminInDatabase(selectedUserId) &&
                OtherActiveAdmins(selectedUserId) == 0)
                return Warn("This is the LAST active Admin account.\nIt must stay an active Admin.", cboRole);

            return true;
        }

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
            string hashedPassword = string.IsNullOrEmpty(txtPassword.Text)
                ? ""
                : PasswordHasher.Hash(txtPassword.Text);

            int linkedId = AppTheme.SelectedIntValue(cboLinkedInstructor);
            object instructorParam = (cboRole.Text == "Instructor" && linkedId > 0)
                ? (object)linkedId
                : DBNull.Value;
            object studentParam = (cboRole.Text == "Student" && linkedId > 0)
                ? (object)linkedId
                : DBNull.Value;

            return new[]
            {
                new SqlParameter("@ID", selectedUserId),
                new SqlParameter("@Username", txtUsername.Text.Trim()),
                new SqlParameter("@Password", hashedPassword),
                new SqlParameter("@FullName", txtFullName.Text.Trim()),
                new SqlParameter("@Role", cboRole.Text),
                new SqlParameter("@InstructorID", instructorParam),
                new SqlParameter("@StudentID", studentParam),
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
            cboRole.SelectedIndex = 1;
            cboStatus.SelectedIndex = 0;
            if (cboLinkedInstructor.Items.Count > 0)
                cboLinkedInstructor.SelectedIndex = 0;
            cboRole_SelectedIndexChanged(cboRole, EventArgs.Empty);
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
            AppTheme.UpdateFormModeBadge(pnlForm, lblFormTitle, editing);
            lblPassword.Text = editing ? "New Password" : "Password *";
            lblConfirm.Text = editing ? "Confirm New Password" : "Confirm Password *";
            lblPasswordHint.Text = editing
                ? "Leave both password boxes blank to keep the current password."
                : "At least " + MinPasswordLength + " characters, no spaces.";
        }
    }
}
