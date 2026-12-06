using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using SUBAY.DataAccess;
using SUBAY.Helpers;

namespace SUBAY
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            ActiveControl = txtUsername;
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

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

            Cursor = Cursors.WaitCursor;
            try
            {
                if (!CanConnectToDatabase())
                    return;

                string query =
                    "SELECT UserID, Username, PasswordHash, FullName, Role, Status " +
                    "FROM Users WHERE Username = @Username";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@Username", username)
                };

                DataTable result = DatabaseHelper.ExecuteQuery(query, parameters);

                if (result.Rows.Count == 0)
                {
                    ShowError("Invalid username or password.", txtPassword);
                    return;
                }

                DataRow user = result.Rows[0];

                string storedPassword = user["PasswordHash"].ToString();
                if (!string.Equals(password, storedPassword, StringComparison.Ordinal))
                {
                    ShowError("Invalid username or password.", txtPassword);
                    return;
                }

                if (user["Status"].ToString() != "Active")
                {
                    ShowError("This account is inactive. Please contact the administrator.", txtUsername);
                    return;
                }

                CurrentUser.SignIn(
                    Convert.ToInt32(user["UserID"]),
                    user["Username"].ToString(),
                    user["FullName"].ToString(),
                    user["Role"].ToString());

                DialogResult = DialogResult.OK;
                Close();
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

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

        private void ShowError(string message, TextBox focusBox)
        {
            lblError.Text = message;
            if (focusBox == txtPassword)
                txtPassword.Clear();
            focusBox.Focus();
        }
    }
}
