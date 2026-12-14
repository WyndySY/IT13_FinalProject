using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SUBAY.Helpers;

namespace SUBAY.Forms_Core
{
    /// <summary>
    /// A clean "coming soon" card shown for menu items whose module
    /// has not been built yet.
    /// </summary>
    public partial class ucPlaceholder : UserControl
    {
        private string _iconKey = "reports";

        // Visual Studio's designer needs a constructor with no parameters.
        public ucPlaceholder()
        {
            InitializeComponent();
        }

        public ucPlaceholder(string screenName) : this()
        {
            string name = string.IsNullOrWhiteSpace(screenName) ? "Module" : screenName.Trim();
            lblTitle.Text = name;
            lblMessage.Text = "The " + name + " module is currently under construction and will be available in a future update.";
            _iconKey = ResolveIconKey(name);
        }

        private void ucPlaceholder_Load(object sender, EventArgs e)
        {
            AppTheme.StyleCard(pnlCard, 12);
            AppTheme.EnableDoubleBuffer(pnlIcon);
            CenterCard();
        }

        private void ucPlaceholder_Resize(object sender, EventArgs e)
        {
            CenterCard();
        }

        private void CenterCard()
        {
            if (pnlCard == null) return;
            pnlCard.Location = new Point(
                Math.Max(0, (ClientSize.Width - pnlCard.Width) / 2),
                Math.Max(0, (ClientSize.Height - pnlCard.Height) / 2));
        }

        private void pnlIcon_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            SmoothingMode prev = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, pnlIcon.Width, pnlIcon.Height);
            using (GraphicsPath path = AppTheme.CreateRoundedPath(rect, 14))
            using (SolidBrush bg = new SolidBrush(Color.FromArgb(219, 234, 254)))
            {
                g.FillPath(bg, path);
            }

            BrandAssets.DrawNavIcon(g, _iconKey, new Rectangle(14, 14, 24, 24), AppTheme.Accent);
            g.SmoothingMode = prev;
        }

        private static string ResolveIconKey(string name)
        {
            string lower = name.ToLowerInvariant();
            if (lower.Contains("schedule")) return "schedules";
            if (lower.Contains("enroll")) return "enrollment";
            if (lower.Contains("attend")) return "attendance";
            if (lower.Contains("grade")) return "grades";
            if (lower.Contains("user")) return "users";
            return "reports";
        }
    }
}
