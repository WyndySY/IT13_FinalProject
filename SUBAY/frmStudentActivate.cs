using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SUBAY.DataAccess;
using SUBAY.Helpers;

namespace SUBAY
{
    /// <summary>
    /// Allows an already-registered student to verify their Student No,
    /// Last Name, and Birth Date and set their own Student Portal password.
    /// </summary>
    public partial class frmStudentActivate : Form
    {
        private const int MinPasswordLength = 6;

        public string ActivatedUsername { get; private set; }

        public frmStudentActivate()
        {
            InitializeComponent();
        }

        private void frmStudentActivate_Load(object sender, EventArgs e)
        {
            Icon = BrandAssets.GetAppIcon();
            AppTheme.EnableDoubleBuffer(this);

            dtpBirthDate.MaxDate = DateTime.Today;

            AppTheme.SetPlaceholder(txtStudentNo, "e.g. 2026-0001");
            AppTheme.SetPlaceholder(txtLastName, "Enter your registered last name");
            AppTheme.SetPlaceholder(txtPassword, "At least 6 characters, no spaces");
            AppTheme.SetPlaceholder(txtConfirm, "Re-enter your password");

            AppTheme.StyleButton(btnActivate, AppTheme.Accent, AppTheme.AccentHover);
            AppTheme.StyleButton(btnCancel, Color.White, Color.FromArgb(241, 245, 249), isSecondary: true);
            AppTheme.StyleInputBorders(this);

            ActiveControl = txtStudentNo;
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            txtConfirm.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnActivate_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            string studentNo = txtStudentNo.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            DateTime birthDate = dtpBirthDate.Value.Date;
            string password = txtPassword.Text;
            string confirm = txtConfirm.Text;

            if (studentNo == "")
            {
                ShowError("Please enter your Student No.", txtStudentNo);
                return;
            }
            if (lastName == "")
            {
                ShowError("Please enter your Last Name.", txtLastName);
                return;
            }
            if (password == "")
            {
                ShowError("Please enter a password.", txtPassword);
                return;
            }
            if (password.Length < MinPasswordLength)
            {
                ShowError("Password must be at least " + MinPasswordLength + " characters.", txtPassword);
                return;
            }
            if (password.Contains(" "))
            {
                ShowError("Password must not contain spaces.", txtPassword);
                return;
            }
            if (password != confirm)
            {
                ShowError("Password and Confirm Password do not match.", txtConfirm);
                return;
            }

            Cursor = Cursors.WaitCursor;
            try
            {
                DataTable found = DatabaseHelper.ExecuteQuery(
                    "SELECT StudentID, StudentNo, FirstName, LastName, BirthDate, AcademicStatus " +
                    "FROM Students WHERE StudentNo = @StudentNo",
                    new[] { new SqlParameter("@StudentNo", studentNo) });

                if (found.Rows.Count == 0)
                {
                    ShowError("Student record not found or details do not match.", txtStudentNo);
                    return;
                }

                DataRow row = found.Rows[0];
                string dbLastName = row["LastName"].ToString().Trim();
                DateTime dbBirthDate = Convert.ToDateTime(row["BirthDate"]).Date;

                if (!string.Equals(dbLastName, lastName, StringComparison.OrdinalIgnoreCase) ||
                    dbBirthDate != birthDate)
                {
                    ShowError("Student record not found or details do not match.", txtLastName);
                    return;
                }

                string status = row["AcademicStatus"].ToString();
                if (status == "Inactive")
                {
                    ShowError("This student profile is Inactive. Please contact the Registrar.", txtStudentNo);
                    return;
                }

                int studentId = Convert.ToInt32(row["StudentID"]);
                string canonicalStudentNo = row["StudentNo"].ToString().Trim();
                string fullName = row["FirstName"].ToString().Trim() + " " + dbLastName;

                object existing = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Users WHERE StudentID = @StudentID OR Username = @Username",
                    new[]
                    {
                        new SqlParameter("@StudentID", studentId),
                        new SqlParameter("@Username", canonicalStudentNo)
                    });

                if (Convert.ToInt32(existing ?? 0) > 0)
                {
                    ShowError("Account already activated. Sign in on Login or contact Admin.", txtStudentNo);
                    return;
                }

                int rows = DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO Users (Username, PasswordHash, FullName, Role, InstructorID, StudentID, Status) " +
                    "VALUES (@Username, @Password, @FullName, 'Student', NULL, @StudentID, 'Active')",
                    new[]
                    {
                        new SqlParameter("@Username", canonicalStudentNo),
                        new SqlParameter("@Password", PasswordHasher.Hash(password)),
                        new SqlParameter("@FullName", fullName),
                        new SqlParameter("@StudentID", studentId)
                    });

                if (rows > 0)
                {
                    ActivatedUsername = canonicalStudentNo;
                    MessageBox.Show(
                        "Student account activated!\n\nUsername: " + canonicalStudentNo +
                        "\nYou can now sign in with your password.",
                        "SUBAY - Activation Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not activate student account.\n\n" + ex.Message,
                    "SUBAY - Activation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void ShowError(string message, Control focusControl)
        {
            lblError.Text = message;
            lblError.Visible = true;
            if (focusControl == txtPassword || focusControl == txtConfirm)
                ((TextBox)focusControl).Clear();
            focusControl.Focus();
        }
    }
}
