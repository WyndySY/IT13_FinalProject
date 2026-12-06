using System;
using System.Drawing;
using System.Windows.Forms;
using SUBAY.Forms_Core;
using SUBAY.Forms_Reports;
using SUBAY.Forms_Transactions;
using SUBAY.Helpers;

namespace SUBAY
{
    public partial class frmMain : Form
    {
        private Button activeButton;

        public bool LoggedOut { get; private set; }

        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            lblUser.Text = "Welcome, " + CurrentUser.FullName + " (" + CurrentUser.Role + ")";

            ApplyRolePermissions();

            NavButton_Click(btnDashboard, EventArgs.Empty);
        }

        private void ApplyRolePermissions()
        {
            bool records = CurrentUser.IsAdmin || CurrentUser.IsRegistrar;
            bool classroom = CurrentUser.IsAdmin || CurrentUser.IsInstructor;

            btnStudents.Visible = records;
            btnPrograms.Visible = records;
            btnInstructors.Visible = records;
            btnSubjects.Visible = records;
            btnSections.Visible = records;
            btnSchedules.Visible = records;
            btnEnrollment.Visible = records;

            btnAttendance.Visible = classroom;
            btnGrades.Visible = classroom;

            btnUsers.Visible = CurrentUser.IsAdmin;
        }

        private void NavButton_Click(object sender, EventArgs e)
        {
            Button clicked = (Button)sender;
            HighlightButton(clicked);
            lblPageTitle.Text = clicked.Text;

            if (clicked == btnDashboard)
                ShowScreen(new ucDashboard());
            else if (clicked == btnPrograms)
                ShowScreen(new ucPrograms());
            else if (clicked == btnInstructors)
                ShowScreen(new ucInstructors());
            else if (clicked == btnSubjects)
                ShowScreen(new ucSubjects());
            else if (clicked == btnSections)
                ShowScreen(new ucSections());
            else if (clicked == btnStudents)
                ShowScreen(new ucStudents());
            else if (clicked == btnSchedules)
                ShowScreen(new ucClassSchedules());
            else if (clicked == btnEnrollment)
                ShowScreen(new ucEnrollment());
            else if (clicked == btnAttendance)
                ShowScreen(new ucAttendance());
            else if (clicked == btnGrades)
                ShowScreen(new ucGrades());
            else if (clicked == btnReports)
                ShowScreen(new ucReports());
            else if (clicked == btnUsers && CurrentUser.IsAdmin)
                ShowScreen(new ucUsers());
            else
                ShowScreen(new ucPlaceholder(clicked.Text));
        }

        private void ShowScreen(UserControl screen)
        {
            while (pnlContent.Controls.Count > 0)
            {
                Control old = pnlContent.Controls[0];
                pnlContent.Controls.Remove(old);
                old.Dispose();
            }

            screen.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(screen);
        }

        private void HighlightButton(Button button)
        {
            if (activeButton != null)
            {
                activeButton.BackColor = AppTheme.SidebarBack;
                activeButton.ForeColor = AppTheme.SidebarText;
                activeButton.Font = AppTheme.FontNormal;
            }

            activeButton = button;
            activeButton.BackColor = AppTheme.SidebarActive;
            activeButton.ForeColor = Color.White;
            activeButton.Font = AppTheme.FontBold;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(
                "Are you sure you want to log out?",
                "SUBAY - Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                CurrentUser.SignOut();
                LoggedOut = true;
                Close();
            }
        }
    }
}
