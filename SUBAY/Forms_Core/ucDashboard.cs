using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SUBAY.DataAccess;
using SUBAY.Helpers;

namespace SUBAY.Forms_Core
{
    /// <summary>
    /// The Dashboard screen: 4 summary cards + a table of recent students.
    /// For now it shows SAMPLE data so we can focus on the design first.
    /// </summary>
    public partial class ucDashboard : UserControl
    {
        public ucDashboard()
        {
            InitializeComponent();
        }

        private void ucDashboard_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = string.IsNullOrWhiteSpace(CurrentUser.FullName)
                ? "Welcome back!"
                : "Welcome back, " + CurrentUser.FullName + "!";

            lblDate.Text = DateTime.Now.ToString("ddd, MMM d, yyyy");
            StyleDatePill();

            StyleKpiCard(
                pnlCardStudents, pnlStudentsAccent, "students",
                Color.FromArgb(37, 99, 235), Color.FromArgb(219, 234, 254),
                "Registered profiles");
            StyleKpiCard(
                pnlCardInstructors, pnlInstructorsAccent, "instructors",
                Color.FromArgb(22, 163, 74), Color.FromArgb(220, 252, 231),
                "Active faculty");
            StyleKpiCard(
                pnlCardPrograms, pnlProgramsAccent, "programs",
                Color.FromArgb(217, 119, 6), Color.FromArgb(254, 243, 199),
                "Academic programs");
            StyleKpiCard(
                pnlCardEnrolled, pnlEnrolledAccent, "enrolled",
                Color.FromArgb(147, 51, 234), Color.FromArgb(243, 232, 255),
                "Current semester");

            AppTheme.StyleCard(pnlRecent);
            pnlRecent.Paint += (s, ev) =>
            {
                int y = lblRecentTitle.Bottom + 6;
                using (Pen div = new Pen(AppTheme.CardBorder, 1F))
                {
                    ev.Graphics.DrawLine(div, 16, y, pnlRecent.ClientSize.Width - 16, y);
                }
            };

            AppTheme.StyleGrid(dgvRecent);
            LoadDashboardData();
        }

        private void StyleDatePill()
        {
            AppTheme.EnableDoubleBuffer(lblDate);
            lblDate.BackColor = Color.White;
            lblDate.ForeColor = AppTheme.TextMuted;
            lblDate.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                SmoothingMode prev = g.SmoothingMode;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle r = new Rectangle(0, 0, lblDate.Width - 1, lblDate.Height - 1);
                using (GraphicsPath path = AppTheme.CreateRoundedPath(r, 8))
                using (Pen pen = new Pen(AppTheme.CardBorder, 1F))
                {
                    g.DrawPath(pen, path);
                }
                g.SmoothingMode = prev;
            };
        }

        private static void StyleKpiCard(
            Panel card,
            Panel oldAccent,
            string iconKey,
            Color accentColor,
            Color iconBgColor,
            string caption)
        {
            if (oldAccent != null)
                oldAccent.Visible = false;

            AppTheme.StyleCard(card);
            card.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                SmoothingMode prev = g.SmoothingMode;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // Inset 4px rounded accent bar on the left
                Rectangle bar = new Rectangle(8, 16, 4, card.Height - 32);
                using (GraphicsPath barPath = AppTheme.CreateRoundedPath(bar, 2))
                using (SolidBrush barBrush = new SolidBrush(accentColor))
                {
                    g.FillPath(barBrush, barPath);
                }

                // Soft-tinted 38x38 rounded icon badge on the top-right
                Rectangle badge = new Rectangle(card.Width - 54, 16, 38, 38);
                using (GraphicsPath badgePath = AppTheme.CreateRoundedPath(badge, 10))
                using (SolidBrush badgeBrush = new SolidBrush(iconBgColor))
                {
                    g.FillPath(badgeBrush, badgePath);
                }
                BrandAssets.DrawNavIcon(
                    g,
                    iconKey,
                    new Rectangle(badge.X + 10, badge.Y + 10, 18, 18),
                    accentColor);

                // Subtle caption at bottom-left
                using (Font capFont = new Font("Segoe UI", 8.5F))
                {
                    TextRenderer.DrawText(
                        g,
                        caption,
                        capFont,
                        new Point(22, card.Height - 28),
                        AppTheme.TextMuted);
                }

                g.SmoothingMode = prev;
            };
        }

        private static string ScalarCount(string query, SqlParameter[] parameters = null)
        {
            object val = DatabaseHelper.ExecuteScalar(query, parameters);
            if (val == null || val == DBNull.Value)
                return "0";
            return Convert.ToInt32(val).ToString();
        }

        private void LoadDashboardData()
        {
            string sy = ActiveTerm.SchoolYear;
            string sem = ActiveTerm.Semester;

            lblRecentBadge.Text = ActiveTerm.Label;
            lblRecentBadge.Size = new Size(195, 24);
            lblRecentBadge.Location = new Point(pnlRecent.ClientSize.Width - lblRecentBadge.Width - 16, 18);
            lblRecentBadge.BackColor = Color.FromArgb(219, 234, 254);
            lblRecentBadge.ForeColor = Color.FromArgb(29, 78, 216);

            lblStudentsValue.Text = ScalarCount("SELECT COUNT(*) FROM Students");
            lblInstructorsValue.Text = ScalarCount("SELECT COUNT(*) FROM Instructors WHERE Status = 'Active'");
            lblProgramsValue.Text = ScalarCount("SELECT COUNT(*) FROM Programs WHERE Status = 'Active'");
            lblEnrolledValue.Text = ScalarCount(
                "SELECT COUNT(*) FROM Enrollments WHERE SchoolYear = @SY AND Semester = @Sem AND EnrollmentStatus = 'Enrolled'",
                new[]
                {
                    new SqlParameter("@SY", sy),
                    new SqlParameter("@Sem", sem)
                });

            string query =
                "SELECT TOP 10 " +
                "       s.StudentNo AS [Student No], " +
                "       s.LastName + ', ' + s.FirstName AS [Full Name], " +
                "       p.ProgramCode + ' - ' + p.ProgramName AS [Program], " +
                "       CAST(s.YearLevel AS VARCHAR(1)) + " +
                "       CASE s.YearLevel WHEN 1 THEN 'st' WHEN 2 THEN 'nd' WHEN 3 THEN 'rd' ELSE 'th' END + ' Year' AS [Year Level], " +
                "       s.AcademicStatus AS [Status], " +
                "       CONVERT(VARCHAR(12), s.DateRegistered, 107) AS [Date Registered] " +
                "FROM Students s " +
                "INNER JOIN Programs p ON s.ProgramID = p.ProgramID " +
                "ORDER BY s.DateRegistered DESC, s.StudentID DESC";

            dgvRecent.DataSource = DatabaseHelper.ExecuteQuery(query);

            if (dgvRecent.Columns.Contains("Student No"))
            {
                dgvRecent.Columns["Student No"].FillWeight = 85;
                dgvRecent.Columns["Full Name"].FillWeight = 135;
                dgvRecent.Columns["Program"].FillWeight = 190;
                dgvRecent.Columns["Year Level"].FillWeight = 75;
                dgvRecent.Columns["Status"].FillWeight = 75;
                dgvRecent.Columns["Date Registered"].FillWeight = 95;
            }
        }
    }
}
