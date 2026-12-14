using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using SUBAY.DataAccess;
using SUBAY.Helpers;

namespace SUBAY.Forms_Core
{
    public partial class ucInstructors : UserControl
    {
        private int selectedInstructorId = 0;
        private Label lblLoadTitle;
        private Label lblLoadUnits;
        private ComboBox cboLoadTerm;
        private DataGridView dgvTeachingLoad;

        public ucInstructors()
        {
            InitializeComponent();
        }

        private void ucInstructors_Load(object sender, EventArgs e)
        {
            AppTheme.StyleMasterScreen(
                pnlForm, pnlList, lblFormTitle,
                txtSearch, "Search by employee no., name, or department...",
                dgvInstructors, btnAdd, btnUpdate, btnDelete, btnClear);
            LoadDepartments();
            SetupTeachingLoadPanel();
            ClearForm();
            LoadInstructors();
        }

        private void SetupTeachingLoadPanel()
        {
            Panel pnlLoadWrap = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 220,
                BackColor = Color.White,
                Padding = new Padding(0, 12, 0, 0)
            };
            pnlLoadWrap.Paint += (s, e) =>
            {
                using (Pen p = new Pen(AppTheme.CardBorder, 1F))
                    e.Graphics.DrawLine(p, 0, 4, pnlLoadWrap.Width, 4);
            };

            Panel pnlLoadTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 36,
                BackColor = Color.White
            };

            lblLoadTitle = new Label
            {
                AutoSize = true,
                Text = "Teaching Load — select an instructor above",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = AppTheme.TextDark,
                Location = new Point(0, 7)
            };

            lblLoadUnits = new Label
            {
                AutoSize = false,
                Size = new Size(165, 24),
                Text = "0 subject(s) • 0.0 units",
                Font = AppTheme.FontSmallBold,
                BackColor = Color.FromArgb(219, 234, 254),
                ForeColor = Color.FromArgb(29, 78, 216),
                TextAlign = ContentAlignment.MiddleCenter,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            cboLoadTerm = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9F),
                Size = new Size(120, 24),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            cboLoadTerm.Items.AddRange(new object[] { "Active Term", "All Terms" });
            cboLoadTerm.SelectedIndex = 0;
            cboLoadTerm.SelectionChangeCommitted += (s, e) => LoadTeachingLoad();

            Action positionTop = () =>
            {
                cboLoadTerm.Location = new Point(pnlLoadTop.ClientSize.Width - cboLoadTerm.Width, 5);
                lblLoadUnits.Location = new Point(cboLoadTerm.Left - lblLoadUnits.Width - 10, 5);
            };
            pnlLoadTop.Controls.AddRange(new Control[] { lblLoadTitle, lblLoadUnits, cboLoadTerm });
            pnlLoadTop.Resize += (s, e) => positionTop();
            positionTop();

            dgvTeachingLoad = new DataGridView { Dock = DockStyle.Fill };
            AppTheme.StyleGrid(dgvTeachingLoad);
            dgvTeachingLoad.DataBindingComplete += (s, e) => dgvTeachingLoad.ClearSelection();

            pnlLoadWrap.Controls.Add(dgvTeachingLoad);
            pnlLoadWrap.Controls.Add(pnlLoadTop);

            pnlList.Controls.Add(pnlLoadWrap);
            pnlList.Controls.SetChildIndex(pnlLoadWrap, pnlList.Controls.IndexOf(dgvInstructors) + 1);
        }

        private void LoadTeachingLoad()
        {
            if (dgvTeachingLoad == null) return;

            if (selectedInstructorId == 0)
            {
                lblLoadTitle.Text = "Teaching Load — select an instructor above";
                lblLoadUnits.Text = "0 subject(s) • 0.0 units";
                dgvTeachingLoad.DataSource = null;
                return;
            }

            bool activeOnly = cboLoadTerm == null || cboLoadTerm.SelectedIndex == 0;
            string sy = activeOnly ? ActiveTerm.SchoolYear : "";
            string sem = activeOnly ? ActiveTerm.Semester : "";

            string query =
                "SELECT sub.SubjectID, sub.SubjectCode AS [Code], sub.SubjectTitle AS [Subject Title], " +
                "       sub.Units, p.ProgramCode + ' ' + sec.SectionName AS [Section], " +
                "       cs.DayOfWeek AS [Day], " +
                "       FORMAT(CAST(cs.TimeStart AS DATETIME), 'hh:mm tt') + ' - ' + " +
                "       FORMAT(CAST(cs.TimeEnd AS DATETIME), 'hh:mm tt') AS [Time], " +
                "       cs.Room, sec.SchoolYear + ' ' + sec.Semester AS [Term] " +
                "FROM ClassSchedules cs " +
                "INNER JOIN Sections sec ON cs.SectionID = sec.SectionID " +
                "INNER JOIN Programs p   ON sec.ProgramID = p.ProgramID " +
                "INNER JOIN Subjects sub ON cs.SubjectID = sub.SubjectID " +
                "WHERE cs.InstructorID = @ID " +
                "  AND (@SY = '' OR (sec.SchoolYear = @SY AND sec.Semester = @Sem)) " +
                "ORDER BY sec.SchoolYear DESC, sec.Semester, sub.SubjectCode, " +
                "         CASE cs.DayOfWeek WHEN 'Monday' THEN 1 WHEN 'Tuesday' THEN 2 WHEN 'Wednesday' THEN 3 " +
                "                           WHEN 'Thursday' THEN 4 WHEN 'Friday' THEN 5 ELSE 6 END, cs.TimeStart";

            DataTable dt = DatabaseHelper.ExecuteQuery(query, new[]
            {
                new SqlParameter("@ID", selectedInstructorId),
                new SqlParameter("@SY", sy),
                new SqlParameter("@Sem", sem)
            });

            dgvTeachingLoad.DataSource = dt;
            if (dgvTeachingLoad.Columns.Contains("SubjectID"))
                dgvTeachingLoad.Columns["SubjectID"].Visible = false;

            if (dgvTeachingLoad.Columns.Contains("Code"))
            {
                dgvTeachingLoad.Columns["Code"].FillWeight = 65;
                dgvTeachingLoad.Columns["Subject Title"].FillWeight = 140;
                dgvTeachingLoad.Columns["Units"].FillWeight = 45;
                dgvTeachingLoad.Columns["Section"].FillWeight = 75;
                dgvTeachingLoad.Columns["Day"].FillWeight = 70;
                dgvTeachingLoad.Columns["Time"].FillWeight = 115;
                dgvTeachingLoad.Columns["Room"].FillWeight = 60;
                dgvTeachingLoad.Columns["Term"].FillWeight = 115;
            }

            Dictionary<int, decimal> distinctSubjects = new Dictionary<int, decimal>();
            foreach (DataRow row in dt.Rows)
                distinctSubjects[Convert.ToInt32(row["SubjectID"])] = Convert.ToDecimal(row["Units"]);

            decimal totalUnits = 0;
            foreach (decimal u in distinctSubjects.Values) totalUnits += u;

            lblLoadTitle.Text = "Teaching Load: " + txtFirstName.Text + " " + txtLastName.Text +
                                (activeOnly ? " (" + ActiveTerm.Label + ")" : " (All Terms)");
            lblLoadUnits.Text = distinctSubjects.Count + " subject(s) • " + totalUnits.ToString("0.0") + " units";
        }

        private void LoadInstructors()
        {
            string search = txtSearch.Text.Trim();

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
            LoadTeachingLoad();
        }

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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedInstructorId == 0) return;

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

        private bool ValidateInput()
        {
            string employeeNo = txtEmployeeNo.Text.Trim();
            string email = txtEmail.Text.Trim();
            string contact = txtContactNo.Text.Trim();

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

            if (email != "" && !IsValidEmail(email))
                return Warn("Please enter a valid email address (e.g. juan@school.edu).", txtEmail);

            if (contact != "" && !Regex.IsMatch(contact, @"^[0-9+\-\s()]+$"))
                return Warn("Contact No may only contain numbers, spaces, +, - and ( ).", txtContactNo);

            object sameEmpNo = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Instructors WHERE EmployeeNo = @EmployeeNo AND InstructorID <> @ID",
                new[] { new SqlParameter("@EmployeeNo", employeeNo), new SqlParameter("@ID", selectedInstructorId) });
            if (sameEmpNo == null) return false;
            if (Convert.ToInt32(sameEmpNo) > 0)
                return Warn("The Employee No \"" + employeeNo + "\" already exists.", txtEmployeeNo);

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

        private void AfterSave()
        {
            ClearForm();
            LoadDepartments();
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
            LoadTeachingLoad();
            txtEmployeeNo.Focus();
        }

        private void SetEditMode(bool editing)
        {
            AppTheme.SetButtonEnabled(btnAdd, !editing, AppTheme.ButtonAdd);
            AppTheme.SetButtonEnabled(btnUpdate, editing, AppTheme.ButtonUpdate);
            AppTheme.SetButtonEnabled(btnDelete, editing, AppTheme.ButtonDelete);
            lblFormTitle.Text = editing ? "Edit Instructor" : "Add New Instructor";
            AppTheme.UpdateFormModeBadge(pnlForm, lblFormTitle, editing);
        }
    }
}
