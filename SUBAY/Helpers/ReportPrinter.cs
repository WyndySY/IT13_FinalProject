using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace SUBAY.Helpers
{
    /// <summary>
    /// Prints (or previews) a simple report on paper:
    ///
    ///   SUBAY Student Information System          &lt;- header (every page)
    ///   CERTIFICATE OF REGISTRATION               &lt;- title
    ///   Student No: ...   Name: ...               &lt;- info lines (first page)
    ///   +------+---------+------+                 &lt;- the table = the visible
    ///   | Code | Title   | Units|                    columns of a DataGridView
    ///   +------+---------+------+
    ///   Total units: 21                           &lt;- footer lines (last page)
    ///   Printed by ... on ...          Page 1     &lt;- bottom of every page
    ///
    /// It uses only .NET's built-in printing (System.Drawing.Printing),
    /// so nothing extra has to be installed.
    ///
    /// Usage:
    ///   ReportPrinter printer = new ReportPrinter("Class List", infoLines, dgvReport, footerLines);
    ///   printer.ShowPreview();   // or printer.Print();
    /// </summary>
    public class ReportPrinter
    {
        private readonly string title;
        private readonly List<string> infoLines;
        private readonly List<string> footerLines;
        private readonly DataGridView grid;
        private readonly PrintDocument document = new PrintDocument();

        // Fonts used on paper.
        private readonly Font schoolFont = new Font("Segoe UI", 14F, FontStyle.Bold);
        private readonly Font titleFont = new Font("Segoe UI", 12F, FontStyle.Bold);
        private readonly Font textFont = new Font("Segoe UI", 9F);
        private readonly Font boldFont = new Font("Segoe UI", 9F, FontStyle.Bold);
        private readonly Font smallFont = new Font("Segoe UI", 7.5F);

        // Where we are while printing (reset before every print/preview).
        private int nextRow;
        private int pageNumber;
        private bool footerPrinted;

        public ReportPrinter(string title, List<string> infoLines, DataGridView grid, List<string> footerLines)
        {
            this.title = title;
            this.infoLines = infoLines ?? new List<string>();
            this.footerLines = footerLines ?? new List<string>();
            this.grid = grid;

            document.DocumentName = "SUBAY - " + title;
            document.DefaultPageSettings.Margins = new Margins(50, 50, 50, 50);   // 0.5 inch

            // Wide tables (many columns) are printed sideways.
            document.DefaultPageSettings.Landscape = VisibleColumns().Count > 6;

            document.BeginPrint += (s, e) => { nextRow = 0; pageNumber = 0; footerPrinted = false; };
            document.PrintPage += PrintPage;
        }

        /// <summary>Opens the Print Preview window.</summary>
        public void ShowPreview()
        {
            try
            {
                using (PrintPreviewDialog preview = new PrintPreviewDialog())
                {
                    preview.Document = document;
                    preview.WindowState = FormWindowState.Maximized;
                    preview.UseAntiAlias = true;
                    preview.ShowDialog();
                }
            }
            catch (InvalidPrinterException)
            {
                ShowNoPrinterMessage();
            }
        }

        /// <summary>Asks which printer to use, then prints.</summary>
        public void Print()
        {
            try
            {
                using (PrintDialog dialog = new PrintDialog())
                {
                    dialog.Document = document;
                    dialog.UseEXDialog = true;
                    if (dialog.ShowDialog() == DialogResult.OK)
                        document.Print();
                }
            }
            catch (InvalidPrinterException)
            {
                ShowNoPrinterMessage();
            }
        }

        private static void ShowNoPrinterMessage()
        {
            MessageBox.Show("No printer was found.\n\nInstall a printer, or turn on \"Microsoft Print to PDF\" " +
                            "in Windows Settings > Printers & scanners to save reports as PDF files.",
                "SUBAY - Printing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private List<DataGridViewColumn> VisibleColumns()
        {
            List<DataGridViewColumn> columns = new List<DataGridViewColumn>();
            foreach (DataGridViewColumn column in grid.Columns)
                if (column.Visible) columns.Add(column);
            columns.Sort((a, b) => a.DisplayIndex.CompareTo(b.DisplayIndex));
            return columns;
        }

        // =====================================================================
        //  Drawing ONE page. Windows calls this again and again while
        //  e.HasMorePages is true.
        // =====================================================================
        private void PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle area = e.MarginBounds;
            float y = area.Top;
            pageNumber++;

            // ---- Header (every page) ----
            StringFormat center = new StringFormat { Alignment = StringAlignment.Center };
            g.DrawString("SUBAY Student Information System", schoolFont, Brushes.Black,
                new RectangleF(area.Left, y, area.Width, 30), center);
            y += schoolFont.GetHeight(g) + 2;
            g.DrawString(title.ToUpper(), titleFont, Brushes.Black,
                new RectangleF(area.Left, y, area.Width, 26), center);
            y += titleFont.GetHeight(g) + 6;
            g.DrawLine(Pens.Black, area.Left, y, area.Right, y);
            y += 8;

            // ---- Info lines (first page only) ----
            if (pageNumber == 1)
            {
                foreach (string line in infoLines)
                {
                    g.DrawString(line, textFont, Brushes.Black, area.Left, y);
                    y += textFont.GetHeight(g) + 2;
                }
                y += 8;
            }

            // ---- Table ----
            List<DataGridViewColumn> columns = VisibleColumns();
            float bottomLimit = area.Bottom - 24;   // leave room for the page footer

            if (columns.Count > 0)
            {
                // Column widths: same proportions as on screen, stretched to the paper width.
                float totalWidth = 0;
                foreach (DataGridViewColumn c in columns) totalWidth += c.Width;
                float[] widths = new float[columns.Count];
                for (int i = 0; i < columns.Count; i++)
                    widths[i] = area.Width * columns[i].Width / totalWidth;

                float rowHeight = textFont.GetHeight(g) + 8;
                StringFormat cellFormat = new StringFormat
                {
                    Trimming = StringTrimming.EllipsisCharacter,
                    FormatFlags = StringFormatFlags.NoWrap,
                    LineAlignment = StringAlignment.Center
                };

                // Column header row (repeated on every page).
                float x = area.Left;
                g.FillRectangle(Brushes.Gainsboro, area.Left, y, area.Width, rowHeight);
                for (int i = 0; i < columns.Count; i++)
                {
                    g.DrawRectangle(Pens.Gray, x, y, widths[i], rowHeight);
                    g.DrawString(columns[i].HeaderText, boldFont, Brushes.Black,
                        new RectangleF(x + 3, y, widths[i] - 6, rowHeight), cellFormat);
                    x += widths[i];
                }
                y += rowHeight;

                // Data rows, until the page is full.
                while (nextRow < grid.Rows.Count)
                {
                    if (y + rowHeight > bottomLimit)
                    {
                        DrawPageFooter(g, area);
                        e.HasMorePages = true;   // -> PrintPage runs again for the next page
                        return;
                    }

                    DataGridViewRow row = grid.Rows[nextRow];
                    x = area.Left;
                    for (int i = 0; i < columns.Count; i++)
                    {
                        object value = row.Cells[columns[i].Index].FormattedValue;
                        g.DrawRectangle(Pens.LightGray, x, y, widths[i], rowHeight);
                        g.DrawString(Convert.ToString(value), textFont, Brushes.Black,
                            new RectangleF(x + 3, y, widths[i] - 6, rowHeight), cellFormat);
                        x += widths[i];
                    }
                    y += rowHeight;
                    nextRow++;
                }

                if (grid.Rows.Count == 0)
                {
                    g.DrawString("(no records)", textFont, Brushes.Gray, area.Left, y + 4);
                    y += rowHeight;
                }
            }

            // ---- Footer lines (after the last row) ----
            if (!footerPrinted)
            {
                float needed = (footerLines.Count + 1) * (boldFont.GetHeight(g) + 2);
                if (y + needed > bottomLimit)
                {
                    DrawPageFooter(g, area);
                    e.HasMorePages = true;
                    return;
                }

                y += 10;
                foreach (string line in footerLines)
                {
                    g.DrawString(line, boldFont, Brushes.Black, area.Left, y);
                    y += boldFont.GetHeight(g) + 2;
                }
                footerPrinted = true;
            }

            DrawPageFooter(g, area);
            e.HasMorePages = false;
        }

        /// <summary>"Printed by ... on ..." on the left, "Page n" on the right.</summary>
        private void DrawPageFooter(Graphics g, Rectangle area)
        {
            float y = area.Bottom - smallFont.GetHeight(g);
            g.DrawLine(Pens.Gray, area.Left, y - 4, area.Right, y - 4);
            g.DrawString("Printed by " + CurrentUser.FullName + " on " + DateTime.Now.ToString("MMM dd, yyyy hh:mm tt"),
                smallFont, Brushes.Gray, area.Left, y);

            string page = "Page " + pageNumber;
            SizeF size = g.MeasureString(page, smallFont);
            g.DrawString(page, smallFont, Brushes.Gray, area.Right - size.Width, y);
        }
    }
}
