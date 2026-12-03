using System;
using System.Drawing;
using System.Windows.Forms;
using SUBAY.Forms_Core;
using SUBAY.Forms_Reports;
using SUBAY.Forms_Transactions;
using SUBAY.Helpers;

namespace SUBAY
{
    /// <summary>
    /// The main window ("shell") of SUBAY.
    ///   - pnlSidebar : the dark menu on the left
    ///   - pnlHeader  : the white bar on top (page title + logged-in user)
    ///   - pnlContent : the gray area where each screen (UserControl) is shown
    /// Clicking a sidebar button swaps the screen inside pnlContent.
    /// </summary>
    public partial class frmMain : Form
    {
        // Remembers which sidebar button is currently highlighted.
        private Button activeButton;

        /// <summary>
        /// True when the window closed because the user clicked Logout.
        /// Program.cs reads this to decide: show login again, or quit.
        /// </summary>
        public bool LoggedOut { get; private set; }

        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            // Show who is logged in (values came from the Users table).
            lblUser.Text = "Welcome, " + CurrentUser.FullName + " (" + CurrentUser.Role + ")";

            ApplyRolePermissions();

            // Open the Dashboard when the app starts.
            NavButton_Click(btnDashboard, EventArgs.Empty);
        }

        /// <summary>
        /// Hides the menu items a role should not use.
        ///
        ///   Screen                         Admin  Registrar  Instructor
        ///   -----------------------------  -----  ---------  ----------
        ///   Dashboard, Reports               yes     yes        yes
        ///   Students, Programs, Instructors,
        ///   Subjects, Sections, Schedules,
        ///   Enrollment                       yes     yes        no
        ///   Attendance, Grades               yes     no         yes
        ///   User Accounts                    yes     no         no
        ///
        /// To change who sees what, edit only this method.
        /// </summary>
        private void ApplyRolePermissions()
        {
            bool records = CurrentUser.IsAdmin || CurrentUser.IsRegistrar;     // registrar work
            bool classroom = CurrentUser.IsAdmin || CurrentUser.IsInstructor;  // teacher work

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

        /// <summary>
        /// All sidebar buttons share this one click handler.
        /// "sender" tells us which button was clicked.
        /// </summary>
        private void NavButton_Click(object sender, EventArgs e)
        {
            Button clicked = (Button)sender;
            HighlightButton(clicked);
            lblPageTitle.Text = clicked.Text;

            // Decide which screen to show for the clicked button.
            // As you build each real screen, replace its ucPlaceholder line
            // with the real UserControl, e.g.  ShowScreen(new ucStudents());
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

        /// <summary>
        /// Removes the old screen from pnlContent and puts the new one in.
        /// </summary>
        private void ShowScreen(UserControl screen)
        {
            // Dispose old screens so they don't pile up in memory.
            while (pnlContent.Controls.Count > 0)
            {
                Control old = pnlContent.Controls[0];
                pnlContent.Controls.Remove(old);
                old.Dispose();
            }

            screen.Dock = DockStyle.Fill;   // make the screen fill the content area
            pnlContent.Controls.Add(screen);
        }

        /// <summary>
        /// Un-highlights the previous button and highlights the new one.
        /// </summary>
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
                // Forget the user, mark that we logged out, and close this window.
                // Program.cs will then show the login screen again.
                CurrentUser.SignOut();
                LoggedOut = true;
                Close();
            }
        }
    }
}
