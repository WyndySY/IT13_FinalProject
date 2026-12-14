using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using SUBAY.DataAccess;
using SUBAY.Helpers;

namespace SUBAY.Forms_Core
{
    public partial class ucStudents : UserControl
    {
        private int selectedStudentId = 0;
        private ComboBox cboFilterProgram;
        private ComboBox cboFilterYear;
        private ComboBox cboFilterSection;
        private ComboBox cboFilterStatus;

        public ucStudents()
        {
            InitializeComponent();
        }

        private void ucStudents_Load(object sender, EventArgs e)
        {
            AppTheme.StyleMasterScreen(
                pnlForm, pnlList, lblFormTitle,
                txtSearch, "Search by student no., name, or program...",
                dgvStudents, btnAdd, btnUpdate, btnDelete, btnClear);

            dtpBirthDate.MinDate = new DateTime(1900, 1, 1);
            dtpBirthDate.MaxDate = DateTime.Today;

            LoadProgramDropdown();
            SetupFilters();
            ClearForm();
            LoadStudents();
        }

        private void SetupFilters()
        {
            FlowLayoutPanel bar = AppTheme.CreateFilterBar(pnlList, pnlListTop);

            cboFilterProgram = AppTheme.AddFilterDropdown(bar, "Program:", 110, 260, (s, e) => LoadStudents());
            DataTable programs = DatabaseHelper.ExecuteQuery(
                "SELECT ProgramID, ProgramCode + ' - ' + ProgramName AS Display FROM Programs ORDER BY ProgramCode");
            AppTheme.BindAllOption(cboFilterProgram, programs, "ProgramID", "Display", "All Programs");

            cboFilterYear = AppTheme.AddFilterDropdown(bar, "Year:", 92, 120, (s, e) => LoadStudents());
            cboFilterYear.Items.AddRange(new object[] { "All Years", "1st Year", "2nd Year", "3rd Year", "4th Year", "5th Year" });
            cboFilterYear.SelectedIndex = 0;

            cboFilterSection = AppTheme.AddFilterDropdown(bar, "Section:", 120, 260, (s, e) => LoadStudents());
            DataTable sections = DatabaseHelper.ExecuteQuery(
                "SELECT sec.SectionID, p.ProgramCode + ' ' + sec.SectionName + ' (' + sec.SchoolYear + ', ' + sec.Semester + ')' AS Display " +
                "FROM Sections sec INNER JOIN Programs p ON sec.ProgramID = p.ProgramID " +
                "ORDER BY sec.SchoolYear DESC, p.ProgramCode, sec.SectionName");
            AppTheme.BindAllOption(cboFilterSection, sections, "SectionID", "Display", "All Sections");

            cboFilterStatus = AppTheme.AddFilterDropdown(bar, "Status:", 100, 130, (s, e) => LoadStudents());
            cboFilterStatus.Items.AddRange(new object[] { "All Statuses", "Active", "Irregular", "Inactive", "Graduated" });
            cboFilterStatus.SelectedIndex = 0;

            AppTheme.AddFilterResetButton(bar, (s, e) =>
            {
                cboFilterProgram.SelectedIndex = 0;
                cboFilterYear.SelectedIndex = 0;
                cboFilterSection.SelectedIndex = 0;
                cboFilterStatus.SelectedIndex = 0;
                txtSearch.Clear();
                LoadStudents();
            });
        }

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

        private void LoadStudents()
        {
            string search = txtSearch.Text.Trim();
            int filterProgramId = AppTheme.SelectedIntValue(cboFilterProgram);
            int filterYear = cboFilterYear != null && cboFilterYear.SelectedIndex > 0 ? cboFilterYear.SelectedIndex : 0;
            int filterSectionId = AppTheme.SelectedIntValue(cboFilterSection);
            string filterStatus = cboFilterStatus != null && cboFilterStatus.SelectedIndex > 0
                ? cboFilterStatus.SelectedItem.ToString() : "";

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
                "WHERE (@ProgramID = 0 OR s.ProgramID = @ProgramID) " +
                "  AND (@YearLevel = 0 OR s.YearLevel = @YearLevel) " +
                "  AND (@SectionID = 0 OR EXISTS (SELECT 1 FROM Enrollments e " +
                "       WHERE e.StudentID = s.StudentID AND e.SectionID = @SectionID AND e.EnrollmentStatus = 'Enrolled')) " +
                "  AND (@Status = '' OR s.AcademicStatus = @Status) " +
                "  AND (@Search = '' OR s.StudentNo LIKE @Like OR s.FirstName LIKE @Like " +
                "       OR s.LastName LIKE @Like OR p.ProgramCode LIKE @Like) " +
                "ORDER BY s.LastName, s.FirstName";

            SqlParameter[] parameters =
            {
                new SqlParameter("@ProgramID", filterProgramId),
                new SqlParameter("@YearLevel", filterYear),
                new SqlParameter("@SectionID", filterSectionId),
                new SqlParameter("@Status", filterStatus),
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

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvStudents.Rows[e.RowIndex];

            selectedStudentId = Convert.ToInt32(row.Cells["StudentID"].Value);
            txtStudentNo.Text = row.Cells["Student No"].Value.ToString();
            cboStatus.SelectedItem = row.Cells["Status"].Value.ToString();
            txtFirstName.Text = row.Cells["FirstName"].Value.ToString();
            txtMiddleName.Text = row.Cells["MiddleName"].Value.ToString();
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedStudentId == 0) return;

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

        private string NextStudentNo()
        {
            string prefix = DateTime.Today.Year + "-";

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

            return prefix + next.ToString("0000");
        }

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

            if (AgeOn(dtpBirthDate.Value.Date, DateTime.Today) < 10)
                return Warn("Please check the Birth Date (the student must be at least 10 years old).", dtpBirthDate);

            if (!Regex.IsMatch(contact, @"^[0-9+\-\s()]+$"))
                return Warn("Contact No may only contain numbers, spaces, +, - and ( ).", txtContactNo);
            if (email != "" && !IsValidEmail(email))
                return Warn("Please enter a valid email address (e.g. juan@school.edu).", txtEmail);

            object sameNo = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Students WHERE StudentNo = @StudentNo AND StudentID <> @ID",
                new[] { new SqlParameter("@StudentNo", studentNo), new SqlParameter("@ID", selectedStudentId) });
            if (sameNo == null) return false;
            if (Convert.ToInt32(sameNo) > 0)
                return Warn("The Student No \"" + studentNo + "\" already exists.", txtStudentNo);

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

        private static int AgeOn(DateTime birthDate, DateTime day)
        {
            int age = day.Year - birthDate.Year;
            if (birthDate > day.AddYears(-age)) age--;
            return age;
        }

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
            txtStudentNo.Text = NextStudentNo();
            cboStatus.SelectedItem = "Active";
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtLastName.Clear();
            cboGender.SelectedIndex = -1;
            dtpBirthDate.Value = DateTime.Today.AddYears(-18);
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
            AppTheme.UpdateFormModeBadge(pnlForm, lblFormTitle, editing);
        }
    }
}
