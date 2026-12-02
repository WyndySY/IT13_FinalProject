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
    /// Students screen (registration & profile). Works with the "Students" table:
    ///   StudentID (auto), StudentNo (unique), FirstName, MiddleName (optional), LastName,
    ///   Gender ('Male'/'Female'/'Other'), BirthDate, Email (optional, unique),
    ///   ContactNo, Address, ProgramID (-> Programs), YearLevel (1-5),
    ///   AcademicStatus ('Active'/'Irregular'/'Inactive'/'Graduated'),
    ///   DateRegistered (filled in automatically by the database)
    ///
    /// NEW on this screen:
    ///   - the next Student No is suggested automatically (e.g. 2026-0001)
    ///   - a DateTimePicker for the birth date
    /// </summary>
    public partial class ucStudents : UserControl
    {
        // 0 = "Add" mode; otherwise the StudentID being edited.
        private int selectedStudentId = 0;

        public ucStudents()
        {
            InitializeComponent();
        }

        private void ucStudents_Load(object sender, EventArgs e)
        {
            AppTheme.StyleGrid(dgvStudents);

            // Birth date can't be in the future.
            dtpBirthDate.MinDate = new DateTime(1900, 1, 1);
            dtpBirthDate.MaxDate = DateTime.Today;

            LoadProgramDropdown();
            ClearForm();
            LoadStudents();
        }

        // =====================================================================
        //  Dropdown
        // =====================================================================
        private void LoadProgramDropdown()
        {
            DataTable programs = DatabaseHelper.ExecuteQuery(
                "SELECT ProgramID, " +
                "       ProgramCode + ' - ' + ProgramName + " +
                "       CASE WHEN Status = 'Inactive' THEN ' (Inactive)' ELSE '' END AS Display " +
                "FROM Programs ORDER BY ProgramCode");

            cboProgram.DataSource = programs;
            cboProgram.DisplayMember = "Display";
            cboProgram.ValueMember = "ProgramID";
            cboProgram.SelectedIndex = -1;
        }

        // =====================================================================
        //  READ
        // =====================================================================
        private void LoadStudents()
        {
            string search = txtSearch.Text.Trim();

            // Only 5 columns are SHOWN; the rest are loaded but hidden so that
            // a row click can fill every box in the form.
            // Full Name example: "Dela Cruz, Juan S."  (S. = first letter of middle name)
            string query =
                "SELECT s.StudentID, s.FirstName, s.MiddleName, s.LastName, s.Gender, s.BirthDate, " +
                "       s.Email, s.ContactNo, s.Address, s.ProgramID, s.YearLevel, " +
                "       s.StudentNo AS [Student No], " +
                "       s.LastName + ', ' + s.FirstName + ISNULL(' ' + LEFT(s.MiddleName, 1) + '.', '') AS [Full Name], " +
                "       p.ProgramCode AS [Program], " +
                "       CAST(s.YearLevel AS VARCHAR(1)) + " +
                "       CASE s.YearLevel WHEN 1 THEN 'st' WHEN 2 THEN 'nd' WHEN 3 THEN 'rd' ELSE 'th' END " +
                "       + ' Year' AS [Year], " +
                "       s.AcademicStatus AS [Status] " +
                "FROM Students s " +
                "INNER JOIN Programs p ON s.ProgramID = p.ProgramID " +
                "WHERE @Search = '' OR s.StudentNo LIKE @Like OR s.FirstName LIKE @Like " +
                "   OR s.LastName LIKE @Like OR p.ProgramCode LIKE @Like " +
                "ORDER BY s.LastName, s.FirstName";

            SqlParameter[] parameters =
            {
                new SqlParameter("@Search", search),
                new SqlParameter("@Like", "%" + search + "%")
            };

            dgvStudents.DataSource = DatabaseHelper.ExecuteQuery(query, parameters);

            string[] hidden = { "StudentID", "FirstName", "MiddleName", "LastName", "Gender", "BirthDate",
                                "Email", "ContactNo", "Address", "ProgramID", "YearLevel" };
            foreach (string col in hidden)
                if (dgvStudents.Columns.Contains(col))
                    dgvStudents.Columns[col].Visible = false;

            if (dgvStudents.Columns.Contains("Full Name"))
            {
                dgvStudents.Columns["Student No"].FillWeight = 100;
                dgvStudents.Columns["Full Name"].FillWeight = 150;
                dgvStudents.Columns["Program"].FillWeight = 70;
                dgvStudents.Columns["Year"].FillWeight = 60;
                dgvStudents.Columns["Status"].FillWeight = 65;
            }

            lblCount.Text = dgvStudents.Rows.Count + " record(s)";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void dgvStudents_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvStudents.ClearSelection();
        }

        // =====================================================================
        //  Row click -> "Edit" mode
        // =====================================================================
        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvStudents.Rows[e.RowIndex];

            selectedStudentId = Convert.ToInt32(row.Cells["StudentID"].Value);
            txtStudentNo.Text = row.Cells["Student No"].Value.ToString();
            cboStatus.SelectedItem = row.Cells["Status"].Value.ToString();
            txtFirstName.Text = row.Cells["FirstName"].Value.ToString();
            txtMiddleName.Text = row.Cells["MiddleName"].Value.ToString();   // NULL -> ""
            txtLastName.Text = row.Cells["LastName"].Value.ToString();
            cboGender.SelectedItem = row.Cells["Gender"].Value.ToString();
            dtpBirthDate.Value = Convert.ToDateTime(row.Cells["BirthDate"].Value);
            txtContactNo.Text = row.Cells["ContactNo"].Value.ToString();
            txtEmail.Text = row.Cells["Email"].Value.ToString();
            txtAddress.Text = row.Cells["Address"].Value.ToString();
            cboProgram.SelectedValue = Convert.ToInt32(row.Cells["ProgramID"].Value);
            cboYearLevel.SelectedIndex = Convert.ToInt32(row.Cells["YearLevel"].Value) - 1;

            SetEditMode(true);
        }

        // =====================================================================
        //  CREATE
        // =====================================================================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            // DateRegistered is NOT listed: the database fills it with GETDATE().
            string query =
                "INSERT INTO Students (StudentNo, FirstName, MiddleName, LastName, Gender, BirthDate, " +
                "                      Email, ContactNo, Address, ProgramID, YearLevel, AcademicStatus) " +
                "VALUES (@StudentNo, @FirstName, @MiddleName, @LastName, @Gender, @BirthDate, " +
                "        @Email, @ContactNo, @Address, @ProgramID, @YearLevel, @Status)";

            if (DatabaseHelper.ExecuteNonQuery(query, BuildParameters()) > 0)
            {
                MessageBox.Show("Student registered successfully.\nStudent No: " + txtStudentNo.Text.Trim(),
                    "SUBAY", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadStudents();
            }
        }

        // =====================================================================
        //  UPDATE
        // =====================================================================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedStudentId == 0) return;
            if (!ValidateInput()) return;

            string query =
                "UPDATE Students SET StudentNo = @StudentNo, FirstName = @FirstName, MiddleName = @MiddleName, " +
                "       LastName = @LastName, Gender = @Gender, BirthDate = @BirthDate, Email = @Email, " +
                "       ContactNo = @ContactNo, Address = @Address, ProgramID = @ProgramID, " +
                "       YearLevel = @YearLevel, AcademicStatus = @Status " +
                "WHERE StudentID = @ID";

            if (DatabaseHelper.ExecuteNonQuery(query, BuildParameters()) > 0)
            {
                MessageBox.Show("Student updated successfully.", "SUBAY",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadStudents();
            }
        }

        // =====================================================================
        //  DELETE
        // =====================================================================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedStudentId == 0) return;

            // Students are linked to Enrollments (and through them, grades/attendance).
            object usage = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Enrollments WHERE StudentID = @ID",
                new[] { new SqlParameter("@ID", selectedStudentId) });

            if (usage == null) return;

            if (Convert.ToInt32(usage) > 0)
            {
                MessageBox.Show(
                    "This student cannot be deleted because they have enrollment records.\n\n" +
                    "Tip: change their Academic Status to \"Inactive\" instead.",
                    "SUBAY - Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fullName = txtFirstName.Text.Trim() + " " + txtLastName.Text.Trim();
            if (MessageBox.Show("Delete the student \"" + fullName + "\" (" + txtStudentNo.Text + ")?\nThis cannot be undone.",
                    "SUBAY - Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            if (DatabaseHelper.ExecuteNonQuery("DELETE FROM Students WHERE StudentID = @ID",
                    new[] { new SqlParameter("@ID", selectedStudentId) }) > 0)
            {
                MessageBox.Show("Student deleted.", "SUBAY",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadStudents();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // =====================================================================
        //  Automatic Student No:  <this year>-<next number>, e.g. 2026-0001
        // =====================================================================
        private string NextStudentNo()
        {
            string prefix = DateTime.Today.Year + "-";

            // Highest number used so far this year, e.g. "2026-0007".
            // "____" = exactly 4 characters (each _ matches one character in LIKE).
            object last = DatabaseHelper.ExecuteScalar(
                "SELECT MAX(StudentNo) FROM Students WHERE StudentNo LIKE @Pattern",
                new[] { new SqlParameter("@Pattern", prefix + "____") });

            int next = 1;
            int lastNumber;
            if (last != null && last != DBNull.Value &&
                int.TryParse(last.ToString().Substring(prefix.Length), out lastNumber))
            {
                next = lastNumber + 1;
            }

            return prefix + next.ToString("0000");   // 1 -> "0001"
        }

        // =====================================================================
        //  Validation (rules come from the Students table)
        // =====================================================================
        private bool ValidateInput()
        {
            string studentNo = txtStudentNo.Text.Trim();
            string email = txtEmail.Text.Trim();
            string contact = txtContactNo.Text.Trim();

            if (cboProgram.Items.Count == 0)
            {
                MessageBox.Show("There are no programs yet.\nPlease add a Program first (Programs screen).",
                    "SUBAY - No Programs", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            // ---- Required fields (NOT NULL columns) ----
            if (studentNo == "")
                return Warn("Please enter the Student No.", txtStudentNo);
            if (cboStatus.SelectedIndex < 0)
                return Warn("Please choose an Academic Status.", cboStatus);
            if (txtFirstName.Text.Trim() == "")
                return Warn("Please enter the First Name.", txtFirstName);
            if (txtLastName.Text.Trim() == "")
                return Warn("Please enter the Last Name.", txtLastName);
            if (cboGender.SelectedIndex < 0)
                return Warn("Please choose a Gender.", cboGender);
            if (contact == "")
                return Warn("Please enter the Contact No.", txtContactNo);
            if (txtAddress.Text.Trim() == "")
                return Warn("Please enter the Address.", txtAddress);
            if (cboProgram.SelectedIndex < 0)
                return Warn("Please choose a Program.", cboProgram);
            if (cboYearLevel.SelectedIndex < 0)
                return Warn("Please choose a Year Level.", cboYearLevel);

            // ---- Birth date: a college student should be at least 10 years old ----
            if (AgeOn(dtpBirthDate.Value.Date, DateTime.Today) < 10)
                return Warn("Please check the Birth Date (the student must be at least 10 years old).", dtpBirthDate);

            // ---- Format checks ----
            if (!Regex.IsMatch(contact, @"^[0-9+\-\s()]+$"))
                return Warn("Contact No may only contain numbers, spaces, +, - and ( ).", txtContactNo);
            if (email != "" && !IsValidEmail(email))
                return Warn("Please enter a valid email address (e.g. juan@school.edu).", txtEmail);

            // ---- UNIQUE: Student No ----
            object sameNo = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Students WHERE StudentNo = @StudentNo AND StudentID <> @ID",
                new[] { new SqlParameter("@StudentNo", studentNo), new SqlParameter("@ID", selectedStudentId) });
            if (sameNo == null) return false;
            if (Convert.ToInt32(sameNo) > 0)
                return Warn("The Student No \"" + studentNo + "\" already exists.", txtStudentNo);

            // ---- UNIQUE: Email ----
            if (email != "")
            {
                object sameEmail = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Students WHERE Email = @Email AND StudentID <> @ID",
                    new[] { new SqlParameter("@Email", email), new SqlParameter("@ID", selectedStudentId) });
                if (sameEmail == null) return false;
                if (Convert.ToInt32(sameEmail) > 0)
                    return Warn("The email \"" + email + "\" is already used by another student.", txtEmail);
            }
            else if (!EmailFixApplied())
            {
                // Same database limit as Instructors (Email is "NULL UNIQUE"):
                // only ONE student may have an empty email until
                // Database/Fix_UniqueEmails.sql is run.
                object noEmail = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Students WHERE Email IS NULL AND StudentID <> @ID",
                    new[] { new SqlParameter("@ID", selectedStudentId) });
                if (noEmail == null) return false;
                if (Convert.ToInt32(noEmail) > 0)
                    return Warn("Please enter an email address.\n\n" +
                                "The database currently allows only ONE student without an email, " +
                                "and another student already has no email.", txtEmail);
            }

            return true;
        }

        /// <summary>Age in full years on a given day.</summary>
        private static int AgeOn(DateTime birthDate, DateTime day)
        {
            int age = day.Year - birthDate.Year;
            if (birthDate > day.AddYears(-age)) age--;   // birthday not reached yet this year
            return age;
        }

        /// <summary>True if Database/Fix_UniqueEmails.sql has been run.</summary>
        private static bool EmailFixApplied()
        {
            object found = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM sys.indexes WHERE name = 'UX_Students_Email'");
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

        private static object NullIfEmpty(string value)
        {
            value = value.Trim();
            return value == "" ? (object)DBNull.Value : value;
        }

        private SqlParameter[] BuildParameters()
        {
            // BirthDate is a DATE column (no time), so we send only the date part.
            SqlParameter birthDate = new SqlParameter("@BirthDate", SqlDbType.Date);
            birthDate.Value = dtpBirthDate.Value.Date;

            return new[]
            {
                new SqlParameter("@ID", selectedStudentId),
                new SqlParameter("@StudentNo", txtStudentNo.Text.Trim()),
                new SqlParameter("@FirstName", txtFirstName.Text.Trim()),
                new SqlParameter("@MiddleName", NullIfEmpty(txtMiddleName.Text)),
                new SqlParameter("@LastName", txtLastName.Text.Trim()),
                new SqlParameter("@Gender", cboGender.SelectedItem.ToString()),
                birthDate,
                new SqlParameter("@Email", NullIfEmpty(txtEmail.Text)),
                new SqlParameter("@ContactNo", txtContactNo.Text.Trim()),
                new SqlParameter("@Address", txtAddress.Text.Trim()),
                new SqlParameter("@ProgramID", Convert.ToInt32(cboProgram.SelectedValue)),
                new SqlParameter("@YearLevel", cboYearLevel.SelectedIndex + 1),
                new SqlParameter("@Status", cboStatus.SelectedItem.ToString())
            };
        }

        private void ClearForm()
        {
            selectedStudentId = 0;
            txtStudentNo.Text = NextStudentNo();   // suggest the next number
            cboStatus.SelectedItem = "Active";     // database default
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtLastName.Clear();
            cboGender.SelectedIndex = -1;
            dtpBirthDate.Value = DateTime.Today.AddYears(-18);   // a typical freshman age
            txtContactNo.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            cboProgram.SelectedIndex = -1;
            cboYearLevel.SelectedIndex = 0;
            dgvStudents.ClearSelection();
            SetEditMode(false);
            txtFirstName.Focus();
        }

        private void SetEditMode(bool editing)
        {
            AppTheme.SetButtonEnabled(btnAdd, !editing, AppTheme.ButtonAdd);
            AppTheme.SetButtonEnabled(btnUpdate, editing, AppTheme.ButtonUpdate);
            AppTheme.SetButtonEnabled(btnDelete, editing, AppTheme.ButtonDelete);
            lblFormTitle.Text = editing ? "Edit Student" : "Register New Student";
        }
    }
}
