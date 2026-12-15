using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SUBAY.Helpers
{
    public static class AppTheme
    {
        public static readonly Color SidebarBack        = Color.FromArgb(15, 23, 42);
        public static readonly Color SidebarHover       = Color.FromArgb(30, 41, 59);
        public static readonly Color SidebarActive      = Color.FromArgb(30, 41, 59);
        public static readonly Color SidebarText        = Color.FromArgb(148, 163, 184);
        public static readonly Color SidebarSectionText = Color.FromArgb(100, 116, 139);
        public static readonly Color SidebarDivider     = Color.FromArgb(30, 41, 59);
        public static readonly Color Accent             = Color.FromArgb(37, 99, 235);
        public static readonly Color AccentHover        = Color.FromArgb(29, 78, 216);
        public static readonly Color AccentCyan         = Color.FromArgb(6, 182, 212);
        public static readonly Color ContentBack        = Color.FromArgb(241, 245, 249);
        public static readonly Color CardBack           = Color.White;
        public static readonly Color CardBorder         = Color.FromArgb(226, 232, 240);
        public static readonly Color InputBorder        = Color.FromArgb(203, 213, 225);
        public static readonly Color TextDark           = Color.FromArgb(15, 23, 42);
        public static readonly Color TextMuted          = Color.FromArgb(100, 116, 139);
        public static readonly Color GridHeaderBack     = Color.FromArgb(15, 23, 42);
        public static readonly Color GridAltRow         = Color.FromArgb(248, 250, 252);
        public static readonly Color GridHoverRow       = Color.FromArgb(241, 245, 249);
        public static readonly Color GridSelection      = Color.FromArgb(219, 234, 254);

        public static readonly Color ButtonAdd          = Color.FromArgb(37, 99, 235);
        public static readonly Color ButtonAddHover     = Color.FromArgb(29, 78, 216);
        public static readonly Color ButtonUpdate       = Color.FromArgb(22, 163, 74);
        public static readonly Color ButtonUpdateHover  = Color.FromArgb(21, 128, 61);
        public static readonly Color ButtonDelete       = Color.FromArgb(220, 38, 38);
        public static readonly Color ButtonDeleteHover  = Color.FromArgb(185, 28, 28);
        public static readonly Color ButtonDisabled     = Color.FromArgb(226, 232, 240);
        public static readonly Color ButtonDisabledText = Color.FromArgb(148, 163, 184);

        public static readonly Font FontNormal    = new Font("Segoe UI", 10F);
        public static readonly Font FontBold      = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static readonly Font FontSmallBold = new Font("Segoe UI", 8.25F, FontStyle.Bold);

        private static readonly ConditionalWeakTable<Control, object> _hookedCards = new ConditionalWeakTable<Control, object>();
        private static readonly ConditionalWeakTable<Control, object> _hookedInputs = new ConditionalWeakTable<Control, object>();
        private static readonly ConditionalWeakTable<DataGridView, HoverState> _hookedGrids = new ConditionalWeakTable<DataGridView, HoverState>();

        private class HoverState
        {
            public int RowIndex = -1;
        }

        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        public static void EnableDoubleBuffer(Control control)
        {
            if (control == null) return;
            PropertyInfo prop = typeof(Control).GetProperty(
                "DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic);
            if (prop != null)
                prop.SetValue(control, true, null);
        }

        public static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            if (radius <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }

            int d = Math.Min(radius * 2, Math.Min(rect.Width, rect.Height));
            if (d <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }

            Rectangle arc = new Rectangle(rect.Location, new Size(d, d));
            path.AddArc(arc, 180, 90);
            arc.X = rect.Right - d;
            path.AddArc(arc, 270, 90);
            arc.Y = rect.Bottom - d;
            path.AddArc(arc, 0, 90);
            arc.X = rect.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void StyleCard(Panel panel, int radius = 10)
        {
            if (panel == null) return;
            EnableDoubleBuffer(panel);
            panel.BackColor = CardBack;

            if (_hookedCards.TryGetValue(panel, out _))
                return;
            _hookedCards.Add(panel, new object());

            panel.Resize += (s, e) => panel.Invalidate();
            panel.Paint += (s, e) =>
            {
                if (panel.Width < 4 || panel.Height < 4) return;

                Graphics g = e.Graphics;
                SmoothingMode prev = g.SmoothingMode;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                Color outerBg = panel.Parent != null ? panel.Parent.BackColor : ContentBack;
                Rectangle full = new Rectangle(0, 0, panel.Width, panel.Height);
                Rectangle borderRect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);

                using (GraphicsPath outerPath = new GraphicsPath())
                using (GraphicsPath innerPath = CreateRoundedPath(borderRect, radius))
                {
                    outerPath.AddRectangle(full);
                    outerPath.AddPath(innerPath, false);
                    using (SolidBrush outerBrush = new SolidBrush(outerBg))
                    {
                        g.FillPath(outerBrush, outerPath);
                    }

                    using (Pen borderPen = new Pen(CardBorder, 1F))
                    {
                        g.DrawPath(borderPen, innerPath);
                    }
                }

                g.SmoothingMode = prev;
            };
        }

        public static void StyleButton(Button button, Color normalColor, Color hoverColor, bool isSecondary = false)
        {
            if (button == null) return;
            button.FlatStyle = FlatStyle.Flat;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
            button.BackColor = normalColor;
            button.FlatAppearance.MouseOverBackColor = hoverColor;
            button.FlatAppearance.MouseDownBackColor = Darken(hoverColor, 14);

            if (isSecondary)
            {
                button.ForeColor = Color.FromArgb(71, 85, 105);
                button.FlatAppearance.BorderSize = 1;
                button.FlatAppearance.BorderColor = InputBorder;
            }
            else
            {
                button.ForeColor = Color.White;
                button.FlatAppearance.BorderSize = 0;
            }
        }

        public static void SetButtonEnabled(Button button, bool enabled, Color normalColor)
        {
            if (button == null) return;
            button.Enabled = enabled;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;

            if (enabled)
            {
                button.Cursor = Cursors.Hand;
                button.BackColor = normalColor;
                button.ForeColor = Color.White;
                button.FlatAppearance.MouseOverBackColor = Darken(normalColor, 22);
                button.FlatAppearance.MouseDownBackColor = Darken(normalColor, 34);
            }
            else
            {
                button.Cursor = Cursors.Default;
                button.BackColor = ButtonDisabled;
                button.ForeColor = ButtonDisabledText;
                button.FlatAppearance.MouseOverBackColor = ButtonDisabled;
                button.FlatAppearance.MouseDownBackColor = ButtonDisabled;
            }
        }

        public static void SetPlaceholder(TextBox textBox, string placeholder)
        {
            if (textBox == null || string.IsNullOrEmpty(placeholder)) return;

            Action apply = () =>
            {
                if (textBox.IsHandleCreated)
                    SendMessage(textBox.Handle, EM_SETCUEBANNER, (IntPtr)1, placeholder);
            };

            if (textBox.IsHandleCreated)
                apply();

            textBox.HandleCreated += (s, e) => apply();
        }

        public static void StyleInputBorders(Control container)
        {
            if (container == null) return;
            EnableDoubleBuffer(container);

            if (_hookedInputs.TryGetValue(container, out _))
                return;
            _hookedInputs.Add(container, new object());

            foreach (Control ctrl in container.Controls)
            {
                TextBox tb = ctrl as TextBox;
                if (tb == null) continue;

                tb.Enter += (s, e) => container.Invalidate();
                tb.Leave += (s, e) => container.Invalidate();
            }

            ScrollableControl scrollable = container as ScrollableControl;
            if (scrollable != null)
            {
                scrollable.Scroll += (s, e) => container.Invalidate();
            }

            container.Paint += (s, e) =>
            {
                foreach (Control ctrl in container.Controls)
                {
                    TextBox tb = ctrl as TextBox;
                    if (tb == null || !tb.Visible) continue;

                    Color c = tb.Focused ? Accent : InputBorder;
                    Rectangle r = new Rectangle(tb.Left - 1, tb.Top - 1, tb.Width + 1, tb.Height + 1);
                    using (Pen p = new Pen(c, 1F))
                    {
                        e.Graphics.DrawRectangle(p, r);
                    }
                }
            };
        }

        public static void FitColumnHeaders(DataGridView dgv)
        {
            if (dgv == null || dgv.IsDisposed) return;
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                int needed = HeaderWidth(dgv, col);
                if (col.MinimumWidth < needed)
                    col.MinimumWidth = needed;
            }
        }

        private static int HeaderWidth(DataGridView dgv, DataGridViewColumn col)
        {
            string text = col.HeaderText ?? "";
            if (text.Length == 0) return 20;
            Font font = dgv.ColumnHeadersDefaultCellStyle.Font ?? FontBold;
            int textWidth = TextRenderer.MeasureText(text, font).Width;
            return Math.Min(textWidth + dgv.ColumnHeadersDefaultCellStyle.Padding.Horizontal + 16, 65535);
        }

        private static readonly ConditionalWeakTable<DataGridView, object> _fitting =
            new ConditionalWeakTable<DataGridView, object>();

        public static void FitGridColumns(DataGridView dgv)
        {
            if (dgv == null || dgv.IsDisposed || dgv.Columns.Count == 0) return;
            if (_fitting.TryGetValue(dgv, out _)) return;
            int available = dgv.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 4;
            if (available <= 0) return;

            _fitting.Add(dgv, null);
            try
            {
                float scale;
                using (Graphics g = dgv.CreateGraphics())
                    scale = g.DpiX / 96f;
                int maxCol = (int)(380 * scale);
                int floorCol = (int)(170 * scale);

                var cols = new System.Collections.Generic.List<DataGridViewColumn>();
                var want = new System.Collections.Generic.Dictionary<DataGridViewColumn, int>();
                var floor = new System.Collections.Generic.Dictionary<DataGridViewColumn, int>();
                int total = 0;
                foreach (DataGridViewColumn col in dgv.Columns)
                {
                    if (!col.Visible) continue;
                    int header = HeaderWidth(dgv, col);
                    int content = col.GetPreferredWidth(DataGridViewAutoSizeColumnMode.AllCells, true);
                    int w = Math.Max(header, Math.Min(content, maxCol));
                    cols.Add(col);
                    want[col] = w;
                    floor[col] = Math.Max(header, Math.Min(w, floorCol));
                    total += w;
                }

                var full = new System.Collections.Generic.Dictionary<DataGridViewColumn, int>(want);
                int fullTotal = total;

                TrimToFit(cols, want, floor, ref total, available, scale);

                if (total > available)
                {
                    var want2 = new System.Collections.Generic.Dictionary<DataGridViewColumn, int>(want);
                    var floor2 = new System.Collections.Generic.Dictionary<DataGridViewColumn, int>();
                    Font hf = dgv.ColumnHeadersDefaultCellStyle.Font ?? FontBold;
                    foreach (var c in cols)
                    {
                        int tight = TextRenderer.MeasureText(c.HeaderText ?? "", hf).Width
                                    + dgv.ColumnHeadersDefaultCellStyle.Padding.Horizontal + 2;
                        int cells = c.GetPreferredWidth(DataGridViewAutoSizeColumnMode.AllCellsExceptHeader, true);
                        floor2[c] = Math.Min(floor[c], Math.Max(tight, Math.Min(cells, floorCol)));
                    }
                    int total2 = total;
                    TrimToFit(cols, want2, floor2, ref total2, available, scale);
                    if (total2 <= available) { want = want2; total = total2; }
                }

                if (total > available) { want = full; total = fullTotal; }

                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                foreach (var c in cols)
                {
                    c.MinimumWidth = want[c];
                    c.FillWeight = Math.Max(1f, want[c]);
                }
            }
            finally
            {
                _fitting.Remove(dgv);
            }
        }

        private static void TrimToFit(System.Collections.Generic.List<DataGridViewColumn> cols,
            System.Collections.Generic.Dictionary<DataGridViewColumn, int> want,
            System.Collections.Generic.Dictionary<DataGridViewColumn, int> floor,
            ref int total, int available, float scale)
        {
            while (total > available)
            {
                DataGridViewColumn widest = null;
                foreach (var c in cols)
                    if (want[c] > floor[c] && (widest == null || want[c] > want[widest]))
                        widest = c;
                if (widest == null) break;
                int cut = Math.Min(Math.Min(total - available, want[widest] - floor[widest]), Math.Max(4, (int)(10 * scale)));
                want[widest] -= cut;
                total -= cut;
            }
        }

        public static void StyleGrid(DataGridView dgv)
        {
            if (dgv == null) return;
            EnableDoubleBuffer(dgv);

            dgv.BackgroundColor = CardBack;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = CardBorder;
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
            dgv.ColumnHeadersHeight = 42;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = GridHeaderBack;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = FontBold;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = GridHeaderBack;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 10, 0);
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgv.ScrollBars = ScrollBars.Both;
            dgv.ShowCellToolTips = true;

            dgv.RowTemplate.Height = 38;
            dgv.DefaultCellStyle.Font = FontNormal;
            dgv.DefaultCellStyle.ForeColor = TextDark;
            dgv.DefaultCellStyle.BackColor = CardBack;
            dgv.DefaultCellStyle.SelectionBackColor = GridSelection;
            dgv.DefaultCellStyle.SelectionForeColor = TextDark;
            dgv.DefaultCellStyle.Padding = new Padding(10, 0, 10, 0);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = GridAltRow;

            if (_hookedGrids.TryGetValue(dgv, out _))
                return;

            HoverState hover = new HoverState();
            _hookedGrids.Add(dgv, hover);

            dgv.DataBindingComplete += (s, e) =>
            {
                if (dgv.IsHandleCreated) dgv.BeginInvoke((Action)(() => FitGridColumns(dgv)));
                else FitGridColumns(dgv);
            };
            dgv.ColumnAdded += (s, e) => FitColumnHeaders(dgv);
            dgv.Resize += (s, e) => FitGridColumns(dgv);
            dgv.VisibleChanged += (s, e) => { if (dgv.Visible) FitGridColumns(dgv); };
            FitColumnHeaders(dgv);

            dgv.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex < 0 || e.RowIndex >= dgv.Rows.Count) return;
                if (hover.RowIndex != e.RowIndex)
                {
                    int prev = hover.RowIndex;
                    hover.RowIndex = e.RowIndex;
                    if (prev >= 0 && prev < dgv.Rows.Count)
                        dgv.InvalidateRow(prev);
                    dgv.InvalidateRow(hover.RowIndex);
                }
            };

            dgv.CellMouseLeave += (s, e) =>
            {
                if (hover.RowIndex >= 0 && hover.RowIndex < dgv.Rows.Count)
                {
                    int prev = hover.RowIndex;
                    hover.RowIndex = -1;
                    dgv.InvalidateRow(prev);
                }
                else
                {
                    hover.RowIndex = -1;
                }
            };

            dgv.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.ColumnIndex >= dgv.Columns.Count)
                    return;

                DataGridViewColumn col = dgv.Columns[e.ColumnIndex];
                if (!dgv.ReadOnly && !col.ReadOnly)
                    return;

                string colName = (col.Name ?? "").Trim();
                string headerText = (col.HeaderText ?? "").Trim();
                bool isStatusCol =
                    colName.Equals("Status", StringComparison.OrdinalIgnoreCase) ||
                    colName.Equals("AcademicStatus", StringComparison.OrdinalIgnoreCase) ||
                    colName.Equals("EnrollmentStatus", StringComparison.OrdinalIgnoreCase) ||
                    colName.Equals("Remarks", StringComparison.OrdinalIgnoreCase) ||
                    headerText.Equals("Status", StringComparison.OrdinalIgnoreCase) ||
                    headerText.Equals("Remarks", StringComparison.OrdinalIgnoreCase);

                if (isStatusCol && e.Value != null)
                {
                    string val = e.Value.ToString().Trim();
                    e.CellStyle.Font = FontBold;
                    if (val.Equals("Active", StringComparison.OrdinalIgnoreCase) ||
                        val.Equals("Enrolled", StringComparison.OrdinalIgnoreCase) ||
                        val.Equals("Passed", StringComparison.OrdinalIgnoreCase) ||
                        val.Equals("Present", StringComparison.OrdinalIgnoreCase))
                    {
                        e.CellStyle.ForeColor = Color.FromArgb(21, 128, 61);
                        e.CellStyle.BackColor = Color.FromArgb(220, 252, 231);
                        return;
                    }
                    if (val.Equals("Inactive", StringComparison.OrdinalIgnoreCase) ||
                        val.Equals("Dropped", StringComparison.OrdinalIgnoreCase) ||
                        val.Equals("Failed", StringComparison.OrdinalIgnoreCase) ||
                        val.Equals("Absent", StringComparison.OrdinalIgnoreCase))
                    {
                        e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28);
                        e.CellStyle.BackColor = Color.FromArgb(254, 226, 226);
                        return;
                    }
                    if (val.Equals("Irregular", StringComparison.OrdinalIgnoreCase) ||
                        val.Equals("INC", StringComparison.OrdinalIgnoreCase) ||
                        val.Equals("Late", StringComparison.OrdinalIgnoreCase))
                    {
                        e.CellStyle.ForeColor = Color.FromArgb(180, 83, 9);
                        e.CellStyle.BackColor = Color.FromArgb(254, 243, 199);
                        return;
                    }
                    if (val.Equals("Graduated", StringComparison.OrdinalIgnoreCase) ||
                        val.Equals("Completed", StringComparison.OrdinalIgnoreCase) ||
                        val.Equals("Excused", StringComparison.OrdinalIgnoreCase))
                    {
                        e.CellStyle.ForeColor = Color.FromArgb(29, 78, 216);
                        e.CellStyle.BackColor = Color.FromArgb(219, 234, 254);
                        return;
                    }
                }

                if (hover.RowIndex == e.RowIndex)
                {
                    e.CellStyle.BackColor = GridHoverRow;
                }
            };
        }

        public static void StyleMasterScreen(
            Panel pnlForm,
            Panel pnlList,
            Label lblFormTitle,
            TextBox txtSearch,
            string searchPlaceholder,
            DataGridView dgv,
            Button btnAdd,
            Button btnUpdate,
            Button btnDelete,
            Button btnClear)
        {
            StyleCard(pnlForm);
            StyleCard(pnlList);
            StyleInputBorders(pnlForm);

            if (txtSearch != null)
            {
                SetPlaceholder(txtSearch, searchPlaceholder);
                if (txtSearch.Parent != null)
                {
                    StyleInputBorders(txtSearch.Parent);
                    Control listTop = txtSearch.Parent;
                    listTop.Paint += (s, e) =>
                    {
                        using (Pen p = new Pen(CardBorder, 1F))
                        {
                            e.Graphics.DrawLine(p, 0, listTop.Height - 1, listTop.Width, listTop.Height - 1);
                        }
                    };
                }
            }

            if (pnlForm != null && lblFormTitle != null)
            {
                pnlForm.Paint += (s, e) =>
                {
                    int y = lblFormTitle.Bottom + 10;
                    using (Pen p = new Pen(CardBorder, 1F))
                    {
                        e.Graphics.DrawLine(p, 18, y, pnlForm.ClientSize.Width - 18, y);
                    }
                };
            }

            StyleGrid(dgv);
            StyleButton(btnAdd, ButtonAdd, ButtonAddHover);
            StyleButton(btnUpdate, ButtonUpdate, ButtonUpdateHover);
            StyleButton(btnDelete, ButtonDelete, ButtonDeleteHover);
            StyleButton(btnClear, Color.White, Color.FromArgb(241, 245, 249), isSecondary: true);
        }

        public static void UpdateFormModeBadge(Panel pnlForm, Label lblFormTitle, bool isEditing)
        {
            if (pnlForm == null || lblFormTitle == null) return;

            Label badge = pnlForm.Controls["lblModeBadge"] as Label;
            if (badge == null)
            {
                badge = new Label
                {
                    Name = "lblModeBadge",
                    AutoSize = false,
                    Size = new Size(74, 22),
                    Font = FontSmallBold,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Anchor = AnchorStyles.Top | AnchorStyles.Right
                };
                badge.Location = new Point(pnlForm.ClientSize.Width - badge.Width - 18, lblFormTitle.Top + 1);
                pnlForm.Controls.Add(badge);
            }

            if (isEditing)
            {
                badge.Text = "EDITING";
                badge.BackColor = Color.FromArgb(220, 252, 231);
                badge.ForeColor = Color.FromArgb(21, 128, 61);
            }
            else
            {
                badge.Text = "NEW";
                badge.BackColor = Color.FromArgb(219, 234, 254);
                badge.ForeColor = Color.FromArgb(29, 78, 216);
            }
        }

        private static Color Darken(Color color, int amount)
        {
            return Color.FromArgb(
                color.A,
                Math.Max(0, color.R - amount),
                Math.Max(0, color.G - amount),
                Math.Max(0, color.B - amount));
        }

        public static FlowLayoutPanel CreateFilterBar(Panel pnlList, Control pnlListTop)
        {
            FlowLayoutPanel bar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                BackColor = CardBack,
                Padding = new Padding(0, 8, 0, 8),
                Margin = new Padding(0)
            };

            bar.Paint += (s, e) =>
            {
                using (Pen p = new Pen(CardBorder, 1F))
                    e.Graphics.DrawLine(p, 0, bar.Height - 1, bar.Width, bar.Height - 1);
            };

            pnlList.Controls.Add(bar);
            if (pnlListTop != null)
            {
                int topIdx = pnlList.Controls.IndexOf(pnlListTop);
                pnlList.Controls.SetChildIndex(bar, topIdx);
            }

            return bar;
        }

        public static FlowLayoutPanel CreateTopRightFilterBar(Panel pnlTop)
        {
            FlowLayoutPanel bar = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = false,
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };

            Action positionBar = () =>
            {
                bar.Location = new Point(Math.Max(18, pnlTop.ClientSize.Width - bar.Width - 18), 10);
            };

            pnlTop.Controls.Add(bar);
            bar.SizeChanged += (s, e) => positionBar();
            pnlTop.Resize += (s, e) => positionBar();
            positionBar();

            return bar;
        }

        public static int ScaleForScreen(Control c, int px)
        {
            using (Graphics g = c.CreateGraphics())
                return (int)Math.Round(px * g.DpiX / 96f);
        }

        public static ComboBox AddFilterDropdown(
            FlowLayoutPanel bar,
            string labelText,
            int width,
            int dropDownWidth,
            EventHandler onChanged)
        {
            Label lbl = new Label
            {
                AutoSize = true,
                Text = labelText,
                Font = new Font("Segoe UI", 9F),
                ForeColor = TextMuted,
                Margin = new Padding(0, 6, 4, 4)
            };

            width = ScaleForScreen(bar, width);
            dropDownWidth = ScaleForScreen(bar, dropDownWidth);

            ComboBox cbo = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F),
                Width = width,
                DropDownWidth = Math.Max(width, dropDownWidth),
                Margin = new Padding(0, 2, 12, 4)
            };

            if (onChanged != null)
                cbo.SelectionChangeCommitted += onChanged;

            bar.Controls.Add(lbl);
            bar.Controls.Add(cbo);
            return cbo;
        }

        public static Button AddFilterResetButton(FlowLayoutPanel bar, EventHandler onClick)
        {
            Button btn = new Button
            {
                Text = "Reset",
                AutoSize = true,
                MinimumSize = new Size(ScaleForScreen(bar, 58), 0),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = TextMuted,
                BackColor = ContentBack,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false,
                Margin = new Padding(0, 2, 0, 4)
            };
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = InputBorder;
            btn.FlatAppearance.MouseOverBackColor = CardBorder;

            if (onClick != null)
                btn.Click += onClick;

            bar.Controls.Add(btn);
            return btn;
        }

        public static void BindAllOption(
            ComboBox cbo,
            System.Data.DataTable table,
            string valueColumn,
            string displayColumn,
            string allLabel)
        {
            if (cbo == null) return;
            if (table == null) table = new System.Data.DataTable();
            if (!table.Columns.Contains(valueColumn))
                table.Columns.Add(valueColumn, typeof(int));
            if (!table.Columns.Contains(displayColumn))
                table.Columns.Add(displayColumn, typeof(string));

            System.Data.DataRow allRow = table.NewRow();
            allRow[valueColumn] = 0;
            allRow[displayColumn] = allLabel;
            table.Rows.InsertAt(allRow, 0);

            cbo.DisplayMember = displayColumn;
            cbo.ValueMember = valueColumn;
            cbo.DataSource = table;
            cbo.SelectedIndex = 0;
        }

        public static int SelectedIntValue(ComboBox cbo)
        {
            if (cbo == null || cbo.SelectedValue == null || cbo.SelectedValue is System.Data.DataRowView)
                return 0;
            int val;
            return int.TryParse(cbo.SelectedValue.ToString(), out val) ? val : 0;
        }
    }
}
