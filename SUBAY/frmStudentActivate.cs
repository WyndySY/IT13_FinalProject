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
    public class frmStudentActivate : Form
    {
        private const int MinPasswordLength = 6;

        private TextBox txtStudentNo;
        private TextBox txtLastName;
        private DateTimePicker dtpBirthDate;
        private TextBox txtPassword;
        private TextBox txtConfirm;
        private CheckBox chkShowPassword;
        private Label lblError;
        private Button btnActivate;
        private Button btnCancel;

        public string ActivatedUsername { get; private set; }

        public frmStudentActivate()
        {
            InitializeUi();
        }

        private void InitializeUi()
        {
            Text = "SUBAY - Activate Student Account";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(440, 505);
            BackColor = Color.White;
            Icon = BrandAssets.GetAppIcon();
            AppTheme.EnableDoubleBuffer(this);

            Label lblTitle = new Label
            {
                Text = "Activate Student Portal Account",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = AppTheme.TextDark,
                Location = new Point(28, 22),
                AutoSize = true
            };

            Label lblSub = new Label
            {
                Text = "Verify your official student record to create your login.",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = AppTheme.TextMuted,
                Location = new Point(30, 52),
                AutoSize = true
            };

            Label lblStudentNo = MakeFieldLabel("Student No *", 90);
            txtStudentNo = MakeTextBox(112, 20);
            AppTheme.SetPlaceholder(txtStudentNo, "e.g. 2026-0001");

            Label lblLastName = MakeFieldLabel("Last Name *", 150);
            txtLastName = MakeTextBox(172, 50);
            AppTheme.SetPlaceholder(txtLastName, "Enter your registered last name");

            Label lblBirthDate = MakeFieldLabel("Birth Date *", 210);
            dtpBirthDate = new DateTimePicker
            {
                Location = new Point(30, 232),
                Size = new Size(380, 29),
                Font = new Font("Segoe UI", 11F),
                Format = DateTimePickerFormat.Short,
                MaxDate = DateTime.Today,
                Value = new DateTime(2005, 1, 1),
                TabIndex = 2
            };

            Label lblPassword = MakeFieldLabel("New Password *", 270);
            txtPassword = MakeTextBox(292, 255);
            txtPassword.UseSystemPasswordChar = true;
            AppTheme.SetPlaceholder(txtPassword, "At least 6 characters, no spaces");

            Label lblConfirm = MakeFieldLabel("Confirm Password *", 330);
            txtConfirm = MakeTextBox(352, 255);
            txtConfirm.UseSystemPasswordChar = true;
            AppTheme.SetPlaceholder(txtConfirm, "Re-enter your password");

            chkShowPassword = new CheckBox
            {
                Text = "Show password",
                AutoSize = true,
                Location = new Point(30, 388),
                Font = new Font("Segoe UI", 9F),
                ForeColor = AppTheme.TextMuted,
                Cursor = Cursors.Hand,
                TabIndex = 5
            };
            chkShowPassword.CheckedChanged += (s, e) =>
            {
                txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
                txtConfirm.UseSystemPasswordChar = !chkShowPassword.Checked;
            };

            lblError = new Label
            {
                Location = new Point(30, 412),
                Size = new Size(380, 28),
                Font = new Font("Segoe UI", 8.75F),
                BackColor = Color.FromArgb(254, 242, 242),
                ForeColor = Color.FromArgb(185, 28, 28),
                Padding = new Padding(8, 0, 8, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                Visible = false
            };

            btnActivate = new Button
            {
                Text = "Activate Account",
                Location = new Point(30, 448),
                Size = new Size(254, 40),
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                TabIndex = 6
            };
            AppTheme.StyleButton(btnActivate, AppTheme.Accent, AppTheme.AccentHover);
            btnActivate.Click += btnActivate_Click;

            btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(294, 448),
                Size = new Size(116, 40),
                Font = AppTheme.FontNormal,
                DialogResult = DialogResult.Cancel,
                TabIndex = 7
            };
            AppTheme.StyleButton(btnCancel, Color.White, Color.FromArgb(241, 245, 249), isSecondary: true);

            Controls.AddRange(new Control[]
            {
                lblTitle, lblSub,
                lblStudentNo, txtStudentNo,
                lblLastName, txtLastName,
                lblBirthDate, dtpBirthDate,
                lblPassword, txtPassword,
                lblConfirm, txtConfirm,
                chkShowPassword, lblError,
                btnActivate, btnCancel
            });

            txtStudentNo.TabIndex = 0;
            txtLastName.TabIndex = 1;
            txtPassword.TabIndex = 3;
            txtConfirm.TabIndex = 4;

            AppTheme.StyleInputBorders(this);
            AcceptButton = btnActivate;
            CancelButton = btnCancel;
            ActiveControl = txtStudentNo;
        }

        private static Label MakeFieldLabel(string text, int top)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Font = AppTheme.FontBold,
                ForeColor = Color.FromArgb(51, 65, 85),
                Location = new Point(28, top)
            };
        }

        private static TextBox MakeTextBox(int top, int maxLength)
        {
            return new TextBox
            {
                Location = new Point(30, top),
                Size = new Size(380, 29),
                Font = new Font("Segoe UI", 11F),
                BorderStyle = BorderStyle.FixedSingle,
                MaxLength = maxLength
            };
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
