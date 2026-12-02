using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using SUBAY.DataAccess;
using SUBAY.Helpers;

namespace SUBAY
{
    /// <summary>
    /// The login window. It checks the username and password against
    /// the Users table in SubayDB.
    ///
    /// If login succeeds, this form closes with DialogResult.OK and
    /// Program.cs then opens the main window (frmMain).
    /// </summary>
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            // Put the blinking cursor in the Username box right away.
            ActiveControl = txtUsername;
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            // Checked = show the real letters; unchecked = show dots.
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            string username = txtUsername.Text.Trim();   // Trim() removes spaces at the start/end
            string password = txtPassword.Text;          // passwords are NOT trimmed

            // ---- STEP 1: Make sure both boxes are filled in ----
            if (username == "")
            {
                ShowError("Please enter your username.", txtUsername);
                return;
            }
            if (password == "")
            {
                ShowError("Please enter your password.", txtPassword);
                return;
            }

            Cursor = Cursors.WaitCursor;   // spinning cursor while we talk to the database
            try
            {
                // ---- STEP 2: Make sure we can reach the database ----
                if (!CanConnectToDatabase())
                    return;

                // ---- STEP 3: Look up the user by username ----
                // @Username is a "parameter". We NEVER glue user input directly
                // into SQL text, because that allows "SQL injection" attacks.
                string query =
                    "SELECT UserID, Username, PasswordHash, FullName, Role, Status " +
                    "FROM Users WHERE Username = @Username";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@Username", username)
                };

                DataTable result = DatabaseHelper.ExecuteQuery(query, parameters);

                // No row found = that username does not exist.
                if (result.Rows.Count == 0)
                {
                    ShowError("Invalid username or password.", txtPassword);
                    return;
                }

                DataRow user = result.Rows[0];

                // ---- STEP 4: Check the password ----
                // We compare in C# (not in SQL) so the check is CASE-SENSITIVE:
                // "admin123" works, "ADMIN123" does not.
                // NOTE: the database currently stores the password as plain text
                // (column PasswordHash = 'admin123'). See the TODO at the bottom.
                string storedPassword = user["PasswordHash"].ToString();
                if (!string.Equals(password, storedPassword, StringComparison.Ordinal))
                {
                    // Same message as "user not found" on purpose: we don't tell
                    // strangers which part (username or password) was wrong.
                    ShowError("Invalid username or password.", txtPassword);
                    return;
                }

                // ---- STEP 5: Block inactive accounts ----
                if (user["Status"].ToString() != "Active")
                {
                    ShowError("This account is inactive. Please contact the administrator.", txtUsername);
                    return;
                }

                // ---- STEP 6: Success! Remember who logged in, then close ----
                CurrentUser.SignIn(
                    Convert.ToInt32(user["UserID"]),
                    user["Username"].ToString(),
                    user["FullName"].ToString(),
                    user["Role"].ToString());

                DialogResult = DialogResult.OK;   // tells Program.cs "login worked"
                Close();
            }
            finally
            {
                Cursor = Cursors.Default;   // "finally" always runs, even after a return
            }
        }

        /// <summary>
        /// Tries to open a connection. If SQL Server is off or SubayDB is
        /// missing, shows a helpful message instead of a confusing error.
        /// </summary>
        private bool CanConnectToDatabase()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Cannot connect to the SUBAY database.\n\n" +
                    "Please check that:\n" +
                    "  1. SQL Server (SQLEXPRESS) is running\n" +
                    "  2. The SubayDB database was created (run SubayDB_Init.sql)\n" +
                    "  3. The connection string in App.config is correct\n\n" +
                    "Details: " + ex.Message,
                    "SUBAY - Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// Shows a red message under the password box and moves the cursor
        /// to the box that needs fixing.
        /// </summary>
        private void ShowError(string message, TextBox focusBox)
        {
            lblError.Text = message;
            if (focusBox == txtPassword)
                txtPassword.Clear();
            focusBox.Focus();
        }

        // TODO (later, for better security): store a HASH of the password
        // instead of the password itself, e.g. using SHA-256 or BCrypt, and
        // compare hashes here. The column is already named PasswordHash for this.
    }
}
