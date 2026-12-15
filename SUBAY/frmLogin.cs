using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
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
            Icon = BrandAssets.GetAppIcon();
            AppTheme.EnableDoubleBuffer(this);
            AppTheme.EnableDoubleBuffer(pnlBrand);

            picLogo.Image = BrandAssets.GetLogoImage();
            AppTheme.SetPlaceholder(txtUsername, "Enter username or student no");
            AppTheme.SetPlaceholder(txtPassword, "Enter your password");
            AppTheme.StyleInputBorders(this);
            AppTheme.StyleButton(btnLogin, AppTheme.Accent, AppTheme.AccentHover);
            AppTheme.StyleButton(btnExit, Color.White, Color.FromArgb(241, 245, 249), isSecondary: true);

            lblError.Visible = false;

            // Put the blinking cursor in the Username box right away.
            ActiveControl = txtUsername;
        }

        private void pnlBrand_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            SmoothingMode prev = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = pnlBrand.ClientRectangle;
            using (LinearGradientBrush bg = new LinearGradientBrush(
                rect,
                Color.FromArgb(15, 23, 42),
                Color.FromArgb(30, 41, 59),
                LinearGradientMode.Vertical))
            {
                g.FillRectangle(bg, rect);
            }

            // Subtle decorative radar/tracking arcs
            using (Pen arcPen = new Pen(Color.FromArgb(24, 6, 182, 212), 1.5F))
            {
                g.DrawEllipse(arcPen, rect.Width - 130, -80, 220, 220);
                g.DrawEllipse(arcPen, rect.Width - 170, -120, 300, 300);
                g.DrawEllipse(arcPen, -90, rect.Height - 130, 220, 220);
                g.DrawEllipse(arcPen, -130, rect.Height - 170, 300, 300);
            }

            // Crisp right-edge cyan-to-blue accent stripe
            Rectangle stripe = new Rectangle(rect.Width - 3, 0, 3, rect.Height);
            using (LinearGradientBrush stripeBrush = new LinearGradientBrush(
                stripe,
                AppTheme.AccentCyan,
                AppTheme.Accent,
                LinearGradientMode.Vertical))
            {
                g.FillRectangle(stripeBrush, stripe);
            }

            g.SmoothingMode = prev;
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            // Checked = show the real letters; unchecked = show dots.
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            lblError.Visible = false;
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
                    "SELECT UserID, Username, PasswordHash, FullName, Role, Status, InstructorID, StudentID " +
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
                string storedPassword = user["PasswordHash"].ToString();
                if (!PasswordHasher.Verify(password, storedPassword))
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

                // Transparently upgrade legacy plain-text passwords to PBKDF2 on login.
                int userId = Convert.ToInt32(user["UserID"]);
                if (!PasswordHasher.IsHashed(storedPassword))
                {
                    DatabaseHelper.ExecuteNonQuery(
                        "UPDATE Users SET PasswordHash = @Hash WHERE UserID = @ID",
                        new[]
                        {
                            new SqlParameter("@Hash", PasswordHasher.Hash(password)),
                            new SqlParameter("@ID", userId)
                        });
                }

                int? instructorId = user["InstructorID"] == DBNull.Value
                    ? (int?)null
                    : Convert.ToInt32(user["InstructorID"]);
                int? studentId = user.Table.Columns.Contains("StudentID") && user["StudentID"] != DBNull.Value
                    ? Convert.ToInt32(user["StudentID"])
                    : (int?)null;

                // ---- STEP 6: Success! Remember who logged in, then close ----
                CurrentUser.SignIn(
                    userId,
                    user["Username"].ToString(),
                    user["FullName"].ToString(),
                    user["Role"].ToString(),
                    instructorId,
                    studentId);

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
            lblError.BackColor = Color.FromArgb(254, 242, 242);
            lblError.ForeColor = Color.FromArgb(185, 28, 28);
            lblError.Text = message;
            lblError.Visible = true;
            if (focusBox == txtPassword)
                txtPassword.Clear();
            focusBox.Focus();
        }

        private void lnkStudentActivate_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (frmStudentActivate dlg = new frmStudentActivate())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && !string.IsNullOrEmpty(dlg.ActivatedUsername))
                {
                    txtUsername.Text = dlg.ActivatedUsername;
                    txtPassword.Clear();
                    lblError.BackColor = Color.FromArgb(240, 253, 244);
                    lblError.ForeColor = Color.FromArgb(21, 128, 61);
                    lblError.Text = "Account activated! Enter your password to sign in.";
                    lblError.Visible = true;
                    txtPassword.Focus();
                }
            }
        }
    }
}
