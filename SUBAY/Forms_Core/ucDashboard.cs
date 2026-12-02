using System;
using System.Data;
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
            lblDate.Text = DateTime.Now.ToString("dddd, MMMM d, yyyy");
            AppTheme.StyleGrid(dgvRecent);
            LoadSampleData();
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
