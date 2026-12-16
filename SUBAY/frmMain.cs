using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SUBAY.Forms_Core;
using SUBAY.Forms_Reports;
using SUBAY.Forms_Student;
using SUBAY.Forms_Transactions;
using SUBAY.Helpers;

namespace SUBAY
{
    public partial class frmMain : Form
    {
        private Button activeButton;
        private Button hoveredButton;
        private Button btnActiveTerm;
        private string userInitials = "U";

        public bool LoggedOut { get; private set; }

        public frmMain()
        {
            InitializeComponent();
            Icon = BrandAssets.GetAppIcon();
            Shown += (s, e) => Icon = BrandAssets.GetAppIcon();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            picSidebarLogo.Image = BrandAssets.GetLogoImage();

            AppTheme.EnableDoubleBuffer(pnlSidebar);
            AppTheme.EnableDoubleBuffer(pnlNav);
            AppTheme.EnableDoubleBuffer(pnlLogo);
            AppTheme.EnableDoubleBuffer(pnlHeader);
            AppTheme.EnableDoubleBuffer(pnlUserChip);
            AppTheme.EnableDoubleBuffer(pnlAvatar);

            ActiveTerm.Load();
            SetupActiveTermBadge();
            SetupSidebarButtons();
            LoadUserProfileChip();
            ApplyRolePermissions();

            NavButton_Click(btnDashboard, EventArgs.Empty);
        }

        private void SetupActiveTermBadge()
        {
            if (btnActiveTerm != null) return;

            bool canEdit = CurrentUser.IsAdmin || CurrentUser.IsRegistrar;
            btnActiveTerm = new Button
            {
                Name = "btnActiveTerm",
                Text = "SY " + ActiveTerm.Label,
                Size = new Size(215, 34),
                Location = new Point(pnlUserChip.Left - 227, 15),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(239, 246, 255),
                ForeColor = Color.FromArgb(29, 78, 216),
                Font = AppTheme.FontSmallBold,
                Cursor = canEdit ? Cursors.Hand : Cursors.Default,
                UseVisualStyleBackColor = false,
                TabStop = false
            };
            btnActiveTerm.FlatAppearance.BorderSize = 1;
            btnActiveTerm.FlatAppearance.BorderColor = Color.FromArgb(191, 219, 254);
            btnActiveTerm.FlatAppearance.MouseOverBackColor = canEdit
                ? Color.FromArgb(219, 234, 254)
                : Color.FromArgb(239, 246, 255);

            if (canEdit)
            {
                ToolTip tip = new ToolTip();
                tip.SetToolTip(btnActiveTerm, "Click to change the active Academic Term");
                btnActiveTerm.Click += btnActiveTerm_Click;
            }

            pnlHeader.Controls.Add(btnActiveTerm);
        }

        private void btnActiveTerm_Click(object sender, EventArgs e)
        {
            using (Form dlg = new Form())
            {
                dlg.Text = "Set Active Academic Term";
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.ClientSize = new Size(340, 200);
                dlg.BackColor = Color.White;
                dlg.Icon = BrandAssets.GetAppIcon();

                Label lblSY = new Label { Text = "School Year", Location = new Point(20, 18), AutoSize = true, Font = AppTheme.FontBold, ForeColor = AppTheme.TextDark };
                ComboBox cboSY = new ComboBox { Location = new Point(20, 42), Size = new Size(300, 28), DropDownStyle = ComboBoxStyle.DropDownList, Font = AppTheme.FontNormal };
                foreach (string sy in SchoolYear.Choices()) cboSY.Items.Add(sy);
                if (!cboSY.Items.Contains(ActiveTerm.SchoolYear)) cboSY.Items.Add(ActiveTerm.SchoolYear);
                cboSY.SelectedItem = ActiveTerm.SchoolYear;

                Label lblSem = new Label { Text = "Semester", Location = new Point(20, 82), AutoSize = true, Font = AppTheme.FontBold, ForeColor = AppTheme.TextDark };
                ComboBox cboSem = new ComboBox { Location = new Point(20, 106), Size = new Size(300, 28), DropDownStyle = ComboBoxStyle.DropDownList, Font = AppTheme.FontNormal };
                cboSem.Items.AddRange(new object[] { "1st Semester", "2nd Semester", "Summer" });
                cboSem.SelectedItem = ActiveTerm.Semester;

                Button btnSave = new Button { Text = "Set Active", Location = new Point(146, 150), Size = new Size(100, 34), Font = AppTheme.FontBold };
                AppTheme.StyleButton(btnSave, AppTheme.Accent, AppTheme.AccentHover);
                btnSave.Click += (s2, e2) => { dlg.DialogResult = DialogResult.OK; dlg.Close(); };

                Button btnCancel = new Button { Text = "Cancel", Location = new Point(254, 150), Size = new Size(66, 34), Font = AppTheme.FontNormal, DialogResult = DialogResult.Cancel };
                AppTheme.StyleButton(btnCancel, Color.White, Color.FromArgb(241, 245, 249), isSecondary: true);

                dlg.Controls.AddRange(new Control[] { lblSY, cboSY, lblSem, cboSem, btnSave, btnCancel });
                dlg.AcceptButton = btnSave;
                dlg.CancelButton = btnCancel;

                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        ActiveTerm.SetActive(cboSY.SelectedItem.ToString(), cboSem.SelectedItem.ToString());
                        btnActiveTerm.Text = "SY " + ActiveTerm.Label;
                        if (activeButton != null)
                            NavButton_Click(activeButton, EventArgs.Empty);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Could not update active term.\n\n" + ex.Message,
                            "SUBAY - Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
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
            else if (role.Equals("Student", StringComparison.OrdinalIgnoreCase))
            {
                lblRoleBadge.BackColor = Color.FromArgb(243, 232, 255);
                lblRoleBadge.ForeColor = Color.FromArgb(126, 34, 206);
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

        private void ApplyRolePermissions()
        {
            if (CurrentUser.IsStudent)
            {
                lblSecOverview.Text = "MY PORTAL";
                btnDashboard.Text = "My Dashboard";

                lblSecAcademic.Visible = false;
                btnStudents.Visible = false;
                btnPrograms.Visible = false;
                btnInstructors.Visible = false;
                btnSubjects.Visible = false;
                btnSections.Visible = false;

                lblSecTransactions.Text = "ACADEMICS";
                lblSecTransactions.Visible = true;
                btnSchedules.Text = "My Subjects & Schedule";
                btnSchedules.Visible = true;
                btnEnrollment.Visible = false;
                btnGrades.Text = "My Grades";
                btnGrades.Visible = true;
                btnAttendance.Text = "My Attendance";
                btnAttendance.Visible = true;

                lblSecSystem.Visible = false;
                btnReports.Visible = false;
                btnUsers.Visible = false;

                LayoutSidebarNav();
                return;
            }

            bool records = CurrentUser.IsAdmin || CurrentUser.IsRegistrar;

            lblSecAcademic.Visible = records;
            btnStudents.Visible = records;
            btnPrograms.Visible = records;
            btnInstructors.Visible = records;
            btnSubjects.Visible = records;
            btnSections.Visible = records;

            lblSecTransactions.Visible = records || CurrentUser.IsInstructor;
            btnSchedules.Visible = records;
            btnEnrollment.Visible = records;
            btnAttendance.Visible = CurrentUser.IsInstructor;
            btnGrades.Visible = CurrentUser.IsInstructor;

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

            float k = btnLogout.Height / 50f;
            int labelCount = 0, buttonCount = 0;
            foreach (Control item in items)
            {
                if (!item.Visible) continue;
                if (item is Label) labelCount++; else buttonCount++;
            }

            int fixedSpace = (int)((12 + labelCount * 18 + Math.Max(0, labelCount - 1) * 10 + 8) * k);
            int step = buttonCount == 0 ? 0 : (pnlNav.Height - fixedSpace) / buttonCount;
            step = Math.Max((int)(34 * k), Math.Min((int)(40 * k), step));
            int buttonHeight = step - (int)(2 * k);

            bool needsScroll = fixedSpace + buttonCount * step > pnlNav.Height;
            int buttonWidth = pnlNav.Width - (needsScroll ? SystemInformation.VerticalScrollBarWidth : 0);

            pnlNav.AutoScroll = false;
            pnlNav.AutoScrollPosition = Point.Empty;
            pnlNav.HorizontalScroll.Enabled = false;
            pnlNav.HorizontalScroll.Visible = false;
            pnlNav.HorizontalScroll.Maximum = 0;
            pnlNav.AutoScrollMinSize = Size.Empty;

            int y = (int)(12 * k);
            bool firstSection = true;

            foreach (Control item in items)
            {
                if (!item.Visible) continue;

                if (item is Label)
                {
                    if (!firstSection) y += (int)(10 * k);
                    firstSection = false;
                    item.Location = new Point((int)(18 * k), y);
                    y += (int)(18 * k);
                }
                else
                {
                    item.Location = new Point(0, y);
                    item.Size = new Size(buttonWidth, buttonHeight);
                    y += step;
                }
            }

            if (needsScroll)
            {
                pnlNav.AutoScrollMinSize = new Size(0, y + (int)(8 * k));
                pnlNav.AutoScroll = true;
            }
        }

        private void pnlNav_Resize(object sender, EventArgs e)
        {
            if (lblSecOverview != null && IsHandleCreated)
                LayoutSidebarNav();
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
                ShowScreen(CurrentUser.IsStudent ? (UserControl)new ucStudentSchedule() : new ucClassSchedules());
            else if (clicked == btnEnrollment)
                ShowScreen(new ucEnrollment());
            else if (clicked == btnAttendance && CurrentUser.IsStudent)
                ShowScreen(new ucStudentAttendance());
            else if (clicked == btnAttendance && CurrentUser.IsInstructor)
                ShowScreen(new ucAttendance());
            else if (clicked == btnGrades && CurrentUser.IsStudent)
                ShowScreen(new ucStudentGrades());
            else if (clicked == btnGrades && CurrentUser.IsInstructor)
                ShowScreen(new ucGrades());
            else if (clicked == btnReports && !CurrentUser.IsStudent)
                ShowScreen(new ucReports());
            else if (clicked == btnUsers && CurrentUser.IsAdmin)
                ShowScreen(new ucUsers());
        }

        private string GetPageSubtitle(Button button)
        {
            if (CurrentUser.IsStudent)
            {
                if (button == btnDashboard) return "Your academic overview & current term classes";
                if (button == btnSchedules) return "View your enrolled subjects, block/section & schedule";
                if (button == btnAttendance) return "View your daily attendance records & summary";
                if (button == btnGrades) return "View your prelim, midterm, final grades & GWA";
                return "Student Portal";
            }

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
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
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
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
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
