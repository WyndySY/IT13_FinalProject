using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SUBAY.Forms_Core;
using SUBAY.Forms_Reports;
using SUBAY.Forms_Transactions;
using SUBAY.Helpers;

namespace SUBAY
{
    /// <summary>
    /// The main window ("shell") of SUBAY.
    ///   - pnlSidebar : the dark navy navigation menu on the left
    ///   - pnlHeader  : the top bar (page title, subtitle, and user profile chip)
    ///   - pnlContent : the canvas where each screen (UserControl) is shown
    /// </summary>
    public partial class frmMain : Form
    {
        private Button activeButton;
        private Button hoveredButton;
        private string userInitials = "U";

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
            Icon = BrandAssets.GetAppIcon();
            picSidebarLogo.Image = BrandAssets.GetLogoImage();

            AppTheme.EnableDoubleBuffer(pnlSidebar);
            AppTheme.EnableDoubleBuffer(pnlNav);
            AppTheme.EnableDoubleBuffer(pnlLogo);
            AppTheme.EnableDoubleBuffer(pnlHeader);
            AppTheme.EnableDoubleBuffer(pnlUserChip);
            AppTheme.EnableDoubleBuffer(pnlAvatar);

            SetupSidebarButtons();
            LoadUserProfileChip();
            ApplyRolePermissions();

            // Open the Dashboard when the app starts.
            NavButton_Click(btnDashboard, EventArgs.Empty);
        }

        private void SetupSidebarButtons()
        {
            Button[] navButtons =
            {
                btnDashboard, btnStudents, btnPrograms, btnInstructors, btnSubjects, btnSections,
                btnSchedules, btnEnrollment, btnAttendance, btnGrades, btnReports, btnUsers, btnLogout
            };

            foreach (Button btn in navButtons)
            {
                AppTheme.EnableDoubleBuffer(btn);
                btn.Paint += NavButton_Paint;
                btn.MouseEnter += (s, e) =>
                {
                    hoveredButton = btn;
                    btn.Invalidate();
                };
                btn.MouseLeave += (s, e) =>
                {
                    if (hoveredButton == btn)
                        hoveredButton = null;
                    btn.Invalidate();
                };
            }
        }

        private void LoadUserProfileChip()
        {
            string fullName = string.IsNullOrWhiteSpace(CurrentUser.FullName)
                ? "User"
                : CurrentUser.FullName.Trim();
            string role = string.IsNullOrWhiteSpace(CurrentUser.Role)
                ? "Staff"
                : CurrentUser.Role.Trim();

            lblUser.Text = fullName;
            lblRoleBadge.Text = role.ToUpperInvariant();
            userInitials = GetInitials(fullName);

            if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                lblRoleBadge.BackColor = Color.FromArgb(219, 234, 254);
                lblRoleBadge.ForeColor = Color.FromArgb(29, 78, 216);
            }
            else if (role.Equals("Registrar", StringComparison.OrdinalIgnoreCase))
            {
                lblRoleBadge.BackColor = Color.FromArgb(207, 250, 254);
                lblRoleBadge.ForeColor = Color.FromArgb(14, 116, 144);
            }
            else
            {
                lblRoleBadge.BackColor = Color.FromArgb(220, 252, 231);
                lblRoleBadge.ForeColor = Color.FromArgb(21, 128, 61);
            }

            pnlAvatar.Invalidate();
        }

        private static string GetInitials(string name)
        {
            string[] parts = name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return "U";
            if (parts.Length == 1) return parts[0].Substring(0, 1).ToUpperInvariant();
            return (parts[0].Substring(0, 1) + parts[parts.Length - 1].Substring(0, 1)).ToUpperInvariant();
        }

        /// <summary>
        /// Hides menu items and empty section headers a role should not use,
        /// then compacts the remaining visible items vertically.
        /// </summary>
        private void ApplyRolePermissions()
        {
            bool records = CurrentUser.IsAdmin || CurrentUser.IsRegistrar;
            bool classroom = CurrentUser.IsAdmin || CurrentUser.IsInstructor;

            lblSecAcademic.Visible = records;
            btnStudents.Visible = records;
            btnPrograms.Visible = records;
            btnInstructors.Visible = records;
            btnSubjects.Visible = records;
            btnSections.Visible = records;

            lblSecTransactions.Visible = records || classroom;
            btnSchedules.Visible = records;
            btnEnrollment.Visible = records;
            btnAttendance.Visible = classroom;
            btnGrades.Visible = classroom;

            btnUsers.Visible = CurrentUser.IsAdmin;

            LayoutSidebarNav();
        }

        private void LayoutSidebarNav()
        {
            Control[] items =
            {
                lblSecOverview, btnDashboard,
                lblSecAcademic, btnStudents, btnPrograms, btnInstructors, btnSubjects, btnSections,
                lblSecTransactions, btnSchedules, btnEnrollment, btnAttendance, btnGrades,
                lblSecSystem, btnReports, btnUsers
            };

            int y = 12;
            bool firstSection = true;

            foreach (Control item in items)
            {
                if (!item.Visible) continue;

                if (item is Label)
                {
                    if (!firstSection) y += 10;
                    firstSection = false;
                    item.Location = new Point(18, y);
                    y += 18;
                }
                else
                {
                    item.Location = new Point(0, y);
                    y += 40;
                }
            }

            pnlNav.AutoScrollMinSize = new Size(0, y + 16);
        }

        private void NavButton_Click(object sender, EventArgs e)
        {
            Button clicked = (Button)sender;
            HighlightButton(clicked);
            lblPageTitle.Text = clicked.Text;
            lblPageSub.Text = GetPageSubtitle(clicked);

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

        private string GetPageSubtitle(Button button)
        {
            if (button == btnDashboard) return "Overview & quick summary";
            if (button == btnStudents) return "Manage student registration & profiles";
            if (button == btnPrograms) return "Manage academic programs & offerings";
            if (button == btnInstructors) return "Manage faculty directory & departments";
            if (button == btnSubjects) return "Manage curriculum subjects & units";
            if (button == btnSections) return "Manage class sections & capacities";
            if (button == btnSchedules) return "Assign rooms, time slots, and instructors";
            if (button == btnEnrollment) return "Process student term enrollments";
            if (button == btnAttendance) return "Track daily class attendance records";
            if (button == btnGrades) return "Record prelim, midterm, and final grades";
            if (button == btnReports) return "Generate academic summaries & reports";
            if (button == btnUsers) return "Manage system accounts & access roles";
            return "Module workspace";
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
            Button prev = activeButton;
            activeButton = button;

            if (prev != null) prev.Invalidate();
            if (activeButton != null) activeButton.Invalidate();
        }

        private void NavButton_Paint(object sender, PaintEventArgs e)
        {
            Button btn = (Button)sender;
            Graphics g = e.Graphics;
            SmoothingMode prevMode = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (SolidBrush bg = new SolidBrush(AppTheme.SidebarBack))
            {
                g.FillRectangle(bg, btn.ClientRectangle);
            }

            bool isLogout = btn == btnLogout;
            bool isActive = btn == activeButton;
            bool isHovered = btn == hoveredButton;
            string iconKey = btn.Tag != null ? btn.Tag.ToString() : "";

            if (isLogout)
            {
                using (Pen div = new Pen(AppTheme.SidebarDivider, 1F))
                {
                    g.DrawLine(div, 14, 0, btn.Width - 14, 0);
                }

                if (isHovered)
                {
                    Rectangle pill = new Rectangle(10, 6, btn.Width - 20, btn.Height - 12);
                    using (GraphicsPath path = AppTheme.CreateRoundedPath(pill, 8))
                    using (SolidBrush hoverBrush = new SolidBrush(Color.FromArgb(153, 27, 27)))
                    {
                        g.FillPath(hoverBrush, path);
                    }
                }

                Color fg = isHovered ? Color.White : AppTheme.SidebarText;
                BrandAssets.DrawNavIcon(g, "logout", new Rectangle(24, (btn.Height - 16) / 2, 16, 16), fg);
                TextRenderer.DrawText(
                    g,
                    btn.Text,
                    AppTheme.FontNormal,
                    new Rectangle(50, 0, btn.Width - 58, btn.Height),
                    fg,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
            else
            {
                if (isActive || isHovered)
                {
                    Rectangle pill = new Rectangle(10, 2, btn.Width - 20, btn.Height - 4);
                    Color pillColor = isActive
                        ? AppTheme.SidebarActive
                        : Color.FromArgb(24, 34, 53);

                    using (GraphicsPath path = AppTheme.CreateRoundedPath(pill, 8))
                    using (SolidBrush pillBrush = new SolidBrush(pillColor))
                    {
                        g.FillPath(pillBrush, path);
                    }
                }

                if (isActive)
                {
                    Rectangle bar = new Rectangle(10, 9, 4, btn.Height - 18);
                    using (GraphicsPath barPath = AppTheme.CreateRoundedPath(bar, 2))
                    using (SolidBrush barBrush = new SolidBrush(AppTheme.AccentCyan))
                    {
                        g.FillPath(barBrush, barPath);
                    }
                }

                Color iconColor = isActive
                    ? AppTheme.AccentCyan
                    : (isHovered ? Color.White : AppTheme.SidebarText);
                Color textColor = (isActive || isHovered) ? Color.White : AppTheme.SidebarText;
                Font textFont = isActive ? AppTheme.FontBold : AppTheme.FontNormal;

                BrandAssets.DrawNavIcon(g, iconKey, new Rectangle(24, (btn.Height - 16) / 2, 16, 16), iconColor);
                TextRenderer.DrawText(
                    g,
                    btn.Text,
                    textFont,
                    new Rectangle(50, 0, btn.Width - 58, btn.Height),
                    textColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }

            g.SmoothingMode = prevMode;
        }

        private void pnlLogo_Paint(object sender, PaintEventArgs e)
        {
            using (Pen div = new Pen(AppTheme.SidebarDivider, 1F))
            {
                e.Graphics.DrawLine(div, 14, pnlLogo.Height - 1, pnlLogo.Width - 14, pnlLogo.Height - 1);
            }
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
            using (Pen div = new Pen(AppTheme.CardBorder, 1F))
            {
                e.Graphics.DrawLine(div, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
            }
        }

        private void pnlAvatar_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            SmoothingMode prev = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle r = new Rectangle(0, 0, pnlAvatar.Width - 1, pnlAvatar.Height - 1);
            using (LinearGradientBrush b = new LinearGradientBrush(
                r,
                AppTheme.Accent,
                AppTheme.AccentCyan,
                LinearGradientMode.ForwardDiagonal))
            {
                g.FillEllipse(b, r);
            }

            TextRenderer.DrawText(
                g,
                userInitials,
                AppTheme.FontSmallBold,
                pnlAvatar.ClientRectangle,
                Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            g.SmoothingMode = prev;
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
