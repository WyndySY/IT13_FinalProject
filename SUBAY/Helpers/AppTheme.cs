using System.Drawing;
using System.Windows.Forms;

namespace SUBAY.Helpers
{
    public static class AppTheme
    {
        public static readonly Color SidebarBack      = Color.FromArgb(30, 41, 59);
        public static readonly Color SidebarActive    = Color.FromArgb(51, 65, 85);
        public static readonly Color SidebarText      = Color.FromArgb(203, 213, 225);
        public static readonly Color Accent           = Color.FromArgb(37, 99, 235);
        public static readonly Color ContentBack      = Color.FromArgb(241, 245, 249);
        public static readonly Color CardBack         = Color.White;
        public static readonly Color TextDark         = Color.FromArgb(15, 23, 42);
        public static readonly Color TextMuted        = Color.FromArgb(100, 116, 139);
        public static readonly Color GridHeaderBack   = Color.FromArgb(30, 41, 59);
        public static readonly Color GridAltRow       = Color.FromArgb(248, 250, 252);
        public static readonly Color GridSelection    = Color.FromArgb(219, 234, 254);

        public static readonly Color ButtonAdd        = Color.FromArgb(37, 99, 235);
        public static readonly Color ButtonUpdate     = Color.FromArgb(22, 163, 74);
        public static readonly Color ButtonDelete     = Color.FromArgb(220, 38, 38);
        public static readonly Color ButtonDisabled   = Color.FromArgb(226, 232, 240);
        public static readonly Color ButtonDisabledText = Color.FromArgb(148, 163, 184);

        public static readonly Font FontNormal  = new Font("Segoe UI", 10F);
        public static readonly Font FontBold    = new Font("Segoe UI", 10F, FontStyle.Bold);

        public static void SetButtonEnabled(Button button, bool enabled, Color normalColor)
        {
            button.Enabled = enabled;
            button.BackColor = enabled ? normalColor : ButtonDisabled;
            button.ForeColor = enabled ? Color.White : ButtonDisabledText;
        }

        public static void StyleGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = CardBack;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(226, 232, 240);
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 40;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = GridHeaderBack;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = FontBold;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = GridHeaderBack;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            dgv.RowTemplate.Height = 36;
            dgv.DefaultCellStyle.Font = FontNormal;
            dgv.DefaultCellStyle.ForeColor = TextDark;
            dgv.DefaultCellStyle.SelectionBackColor = GridSelection;
            dgv.DefaultCellStyle.SelectionForeColor = TextDark;
            dgv.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = GridAltRow;
        }
    }
}
