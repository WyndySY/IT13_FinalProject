using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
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
            LoadSampleData();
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

        /// <summary>
        /// Fills the cards and table with made-up numbers.
        ///
        /// LATER (when connecting to the database), replace the lines below with e.g.:
        ///   lblStudentsValue.Text = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Students").ToString();
        ///   dgvRecent.DataSource  = DatabaseHelper.ExecuteQuery(
        ///       "SELECT TOP 10 StudentNo, LastName + ', ' + FirstName AS [Full Name], ... ORDER BY DateRegistered DESC");
        /// </summary>
        private void LoadSampleData()
        {
            // ---- Summary cards (sample numbers) ----
            lblStudentsValue.Text = "248";
            lblInstructorsValue.Text = "32";
            lblProgramsValue.Text = "6";
            lblEnrolledValue.Text = "215";

            // ---- Recent students table (sample rows) ----
            DataTable table = new DataTable();
            table.Columns.Add("Student No");
            table.Columns.Add("Full Name");
            table.Columns.Add("Program");
            table.Columns.Add("Year Level");
            table.Columns.Add("Date Registered");

            table.Rows.Add("2026-0001", "Dela Cruz, Juan", "BSIT", "1st Year", "Nov 28, 2026");
            table.Rows.Add("2026-0002", "Santos, Maria", "BSCS", "1st Year", "Nov 27, 2026");
            table.Rows.Add("2026-0003", "Reyes, Jose", "BSIT", "2nd Year", "Nov 26, 2026");
            table.Rows.Add("2026-0004", "Garcia, Ana", "BSIS", "1st Year", "Nov 25, 2026");
            table.Rows.Add("2026-0005", "Mendoza, Carlo", "BSCS", "3rd Year", "Nov 24, 2026");
            table.Rows.Add("2026-0006", "Bautista, Liza", "BSIT", "1st Year", "Nov 22, 2026");

            dgvRecent.DataSource = table;
        }
    }
}
