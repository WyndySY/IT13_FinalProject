using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SUBAY.DataAccess;
using SUBAY.Helpers;

namespace SUBAY.Forms_Transactions
{
    /// <summary>
    /// Grades screen: a "grade sheet" for ONE subject in ONE section.
    ///   1. Choose the subject + section
    ///   2. Every student taking it appears; type Prelim, Midterm, Finals (0-100)
    ///   3. Final Grade and Remarks are COMPUTED automatically
    ///   4. Click Save -> the whole sheet is saved at once
    ///
    /// Works with the "Grades" table:
    ///   GradeID (auto), DetailID (UNIQUE), Prelim, Midterm, Finals, FinalGrade
    ///   (all DECIMAL 0-100, may be NULL), Remarks ('Passed','Failed','INC','Dropped'),
    ///   DateUpdated
    ///
    /// Why "the student's FIRST DetailID"?
    ///   A subject that meets Mon AND Wed is 2 ClassSchedules rows, so the student
    ///   has 2 EnrollmentDetails rows for it. A student must get only ONE grade per
    ///   subject, so the grade is stored on the first (smallest) DetailID.
    ///
    /// NEW on this screen:
    ///   - live computation while typing (CellValueChanged)
    ///   - input checking inside the grid (CellValidating)
    ///   - a WITH (CTE) query, and "unsaved changes" protection
    /// </summary>
    public partial class ucGrades : UserControl
    {
        // ---- Grading rules (change them here if your school uses others) ----
        private const decimal PrelimWeight = 0.30m;
        private const decimal MidtermWeight = 0.30m;
        private const decimal FinalsWeight = 0.40m;
        private const decimal PassingGrade = 75m;

        private static readonly string[] ScoreColumns = { "colPrelim", "colMidterm", "colFinals" };

        // True when scores were typed but not saved yet.
        private bool hasUnsavedChanges = false;

        // The class shown now (to go back to it if the user cancels a switch).
        private int shownClassIndex = -1;

        public ucGrades()
        {
            InitializeComponent();
        }

        private void ucGrades_Load(object sender, EventArgs e)
        {
            SetupGrid();
            lblFormula.Text = "Final Grade = Prelim " + Percent(PrelimWeight) + " + Midterm " + Percent(MidtermWeight) +
                              " + Finals " + Percent(FinalsWeight) + "     •     Passing grade: " + PassingGrade.ToString("0") +
                              "     •     A missing score = INC";
            LoadClassDropdown();
            LoadSheet();
        }

        // =====================================================================
        //  Setup
        // =====================================================================

        /// <summary>
        /// Columns are made by hand so we can format them ("85.50"),
        /// center them, and lock the computed ones.
        /// </summary>
        private void SetupGrid()
        {
            AppTheme.StyleGrid(dgvGrades);
            dgvGrades.ReadOnly = false;
            dgvGrades.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvGrades.AutoGenerateColumns = false;

            AddColumn("colStudentNo", "Student No", "StudentNo", true, 80);
            AddColumn("colStudent", "Student", "Student", true, 150);
            AddColumn("colPrelim", "Prelim", "Prelim", false, 65);
            AddColumn("colMidterm", "Midterm", "Midterm", false, 65);
            AddColumn("colFinals", "Finals", "Finals", false, 65);
            AddColumn("colFinal", "Final Grade", "FinalGrade", true, 75);
            AddColumn("colRemarks", "Remarks", "Remarks", true, 70);

            foreach (string name in new[] { "colPrelim", "colMidterm", "colFinals", "colFinal" })
            {
                dgvGrades.Columns[name].DefaultCellStyle.Format = "0.00";
                dgvGrades.Columns[name].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            dgvGrades.Columns["colRemarks"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Editable score cells get a light yellow background so users see where to type.
            foreach (string name in ScoreColumns)
                dgvGrades.Columns[name].DefaultCellStyle.BackColor = Color.FromArgb(254, 252, 232);
        }

        private void AddColumn(string name, string header, string dataProperty, bool readOnly, int weight)
        {
            dgvGrades.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = name, HeaderText = header, DataPropertyName = dataProperty,
                ReadOnly = readOnly, FillWeight = weight
            });
        }

        /// <summary>
        /// One choice per SUBJECT per SECTION (GROUP BY merges the Mon + Wed rows):
        /// "IT101 - Intro to Computing | BSIT 1-A (2026-2027, 1st Semester)".
        /// </summary>
        private void LoadClassDropdown()
        {
            DataTable classes = DatabaseHelper.ExecuteQuery(
                "SELECT sec.SectionID, sub.SubjectID, " +
                "       sub.SubjectCode + ' - ' + sub.SubjectTitle + ' | ' + p.ProgramCode + ' ' + sec.SectionName + " +
                "       ' (' + sec.SchoolYear + ', ' + sec.Semester + ')' AS Display " +
                "FROM ClassSchedules cs " +
                "INNER JOIN Sections sec ON cs.SectionID = sec.SectionID " +
                "INNER JOIN Programs p    ON sec.ProgramID = p.ProgramID " +
                "INNER JOIN Subjects sub  ON cs.SubjectID = sub.SubjectID " +
                "GROUP BY sec.SectionID, sub.SubjectID, sub.SubjectCode, sub.SubjectTitle, " +
                "         p.ProgramCode, sec.SectionName, sec.SchoolYear, sec.Semester " +
                "ORDER BY sec.SchoolYear DESC, sec.Semester, sub.SubjectCode, p.ProgramCode, sec.SectionName");

            cboClass.DataSource = classes;
            cboClass.DisplayMember = "Display";
            cboClass.SelectedIndex = -1;
            shownClassIndex = -1;
        }

        private void cboClass_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (hasUnsavedChanges &&
                MessageBox.Show("You have unsaved grades. Switch class and lose them?",
                    "SUBAY - Unsaved Changes", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                cboClass.SelectedIndex = shownClassIndex;   // go back
                return;
            }

            LoadSheet();
        }

        // =====================================================================
        //  READ - the grade sheet
        // =====================================================================
        private void LoadSheet()
        {
            DataRowView selected = cboClass.SelectedItem as DataRowView;
            int sectionId = selected == null ? 0 : Convert.ToInt32(selected["SectionID"]);
            int subjectId = selected == null ? 0 : Convert.ToInt32(selected["SubjectID"]);

            // WITH r AS (...) = a temporary named result ("r" = roster) used by the main SELECT.
            //   Step 1 (r): one row per student taking this subject in this section,
            //               with the DetailID that holds (or will hold) the grade.
            //   Step 2    : LEFT JOIN Grades, so students without grades still appear.
            string query =
                "WITH r AS ( " +
                "  SELECT e.EnrollmentID, e.EnrollmentStatus, s.StudentNo, s.LastName, s.FirstName, " +
                "         ISNULL((SELECT TOP 1 g2.DetailID FROM Grades g2 " +
                "                 INNER JOIN EnrollmentDetails d2 ON g2.DetailID = d2.DetailID " +
                "                 INNER JOIN ClassSchedules cs2  ON d2.ScheduleID = cs2.ScheduleID " +
                "                 WHERE d2.EnrollmentID = e.EnrollmentID AND cs2.SubjectID = @SubjectID), " +
                "                MIN(d.DetailID)) AS DetailID " +
                "  FROM Enrollments e " +
                "  INNER JOIN EnrollmentDetails d ON d.EnrollmentID = e.EnrollmentID " +
                "  INNER JOIN ClassSchedules cs   ON d.ScheduleID = cs.ScheduleID " +
                "  INNER JOIN Students s          ON e.StudentID = s.StudentID " +
                "  WHERE cs.SectionID = @SectionID AND cs.SubjectID = @SubjectID " +
                "  GROUP BY e.EnrollmentID, e.EnrollmentStatus, s.StudentNo, s.LastName, s.FirstName " +
                ") " +
                "SELECT r.DetailID, r.EnrollmentStatus, g.GradeID, r.StudentNo, " +
                "       r.LastName + ', ' + r.FirstName AS Student, " +
                "       g.Prelim, g.Midterm, g.Finals, g.FinalGrade, g.Remarks " +
                "FROM r LEFT JOIN Grades g ON g.DetailID = r.DetailID " +
                "ORDER BY r.LastName, r.FirstName";

            dgvGrades.DataSource = DatabaseHelper.ExecuteQuery(query, new[]
            {
                new SqlParameter("@SectionID", sectionId),
                new SqlParameter("@SubjectID", subjectId)
            });

            shownClassIndex = cboClass.SelectedIndex;
            hasUnsavedChanges = false;

            bool hasStudents = dgvGrades.Rows.Count > 0;
            AppTheme.SetButtonEnabled(btnSave, hasStudents, AppTheme.ButtonAdd);
            AppTheme.SetButtonEnabled(btnDelete, hasStudents, AppTheme.ButtonDelete);

            if (selected != null && !hasStudents)
                lblSheetTitle.Text = "Students  (no students are enrolled in this subject yet)";
            else
                lblSheetTitle.Text = "Students  (type scores from 0 to 100; leave blank if not yet given)";

            UpdateCounts();
        }

        /// <summary>"3 student(s)  -  Passed 2, Failed 0, INC 1, Dropped 0  -  Class average 84.10"</summary>
        private void UpdateCounts()
        {
            int passed = 0, failed = 0, inc = 0, dropped = 0, withFinal = 0;
            decimal total = 0;

            foreach (DataGridViewRow row in dgvGrades.Rows)
            {
                switch (Convert.ToString(row.Cells["colRemarks"].Value))
                {
                    case "Passed": passed++; break;
                    case "Failed": failed++; break;
                    case "INC": inc++; break;
                    case "Dropped": dropped++; break;
                }

                decimal? final = Score(row, "colFinal");
                if (final.HasValue) { total += final.Value; withFinal++; }
            }

            string average = withFinal == 0 ? "-" : (total / withFinal).ToString("0.00");
            lblCounts.Text = dgvGrades.Rows.Count + " student(s)   -   Passed " + passed + ",  Failed " + failed +
                             ",  INC " + inc + ",  Dropped " + dropped + "   -   Class average: " + average +
                             (hasUnsavedChanges ? "      (unsaved changes)" : "");
        }

        // =====================================================================
        //  Computing the grade
        // =====================================================================

        /// <summary>
        /// The grading rule in ONE place:
        ///   - Dropped enrollment          -> Remarks "Dropped"
        ///   - any score missing           -> no Final Grade, Remarks "INC"
        ///   - Final Grade >= PassingGrade -> "Passed", otherwise "Failed"
        /// </summary>
        private static void ComputeGrade(decimal? prelim, decimal? midterm, decimal? finals, bool dropped,
                                         out decimal? finalGrade, out string remarks)
        {
            finalGrade = null;
            if (prelim.HasValue && midterm.HasValue && finals.HasValue)
                finalGrade = Math.Round(prelim.Value * PrelimWeight + midterm.Value * MidtermWeight +
                                        finals.Value * FinalsWeight, 2);

            if (dropped) remarks = "Dropped";
            else if (!finalGrade.HasValue) remarks = "INC";
            else remarks = finalGrade.Value >= PassingGrade ? "Passed" : "Failed";
        }

        /// <summary>Recomputes Final Grade + Remarks of one grid row from its scores.</summary>
        private void RecomputeRow(DataGridViewRow row)
        {
            decimal? prelim = Score(row, "colPrelim");
            decimal? midterm = Score(row, "colMidterm");
            decimal? finals = Score(row, "colFinals");

            if (!prelim.HasValue && !midterm.HasValue && !finals.HasValue && !IsDropped(row))
            {
                // Nothing typed yet -> leave both empty (not "INC").
                row.Cells["colFinal"].Value = DBNull.Value;
                row.Cells["colRemarks"].Value = DBNull.Value;
                return;
            }

            decimal? finalGrade;
            string remarks;
            ComputeGrade(prelim, midterm, finals, IsDropped(row), out finalGrade, out remarks);

            row.Cells["colFinal"].Value = finalGrade.HasValue ? (object)finalGrade.Value : DBNull.Value;
            row.Cells["colRemarks"].Value = remarks;
        }

        // =====================================================================
        //  Grid events
        // =====================================================================

        /// <summary>
        /// Runs when the user leaves a score cell. Blank is OK;
        /// otherwise it must be a number from 0 to 100 with at most 2 decimals.
        /// e.Cancel = true keeps the cursor in the cell until it is fixed.
        /// </summary>
        private void dgvGrades_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            string column = dgvGrades.Columns[e.ColumnIndex].Name;
            if (Array.IndexOf(ScoreColumns, column) < 0 || !dgvGrades.IsCurrentCellInEditMode) return;

            string text = Convert.ToString(e.FormattedValue).Trim();
            if (text == "") return;

            decimal value;
            if (!decimal.TryParse(text, out value) || value < 0 || value > 100 || Math.Round(value, 2) != value)
            {
                MessageBox.Show("A score must be a number from 0 to 100 (up to 2 decimals), or blank.\n\nYou typed: " + text,
                    "SUBAY - Check Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
        }

        private void dgvGrades_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (Array.IndexOf(ScoreColumns, dgvGrades.Columns[e.ColumnIndex].Name) < 0) return;

            RecomputeRow(dgvGrades.Rows[e.RowIndex]);   // live update while typing
            hasUnsavedChanges = true;
            UpdateCounts();
        }

        /// <summary>Colors Remarks (green/red/amber/gray) and Final Grade below passing (red).</summary>
        private void dgvGrades_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null || e.Value == DBNull.Value) return;
            string column = dgvGrades.Columns[e.ColumnIndex].Name;

            if (column == "colRemarks")
            {
                switch (e.Value.ToString())
                {
                    case "Passed": e.CellStyle.ForeColor = AppTheme.ButtonUpdate; break;
                    case "Failed": e.CellStyle.ForeColor = AppTheme.ButtonDelete; break;
                    case "INC": e.CellStyle.ForeColor = Color.FromArgb(217, 119, 6); break;
                    default: e.CellStyle.ForeColor = AppTheme.TextMuted; break;
                }
                e.CellStyle.Font = AppTheme.FontBold;
            }
            else if (column == "colFinal")
            {
                e.CellStyle.Font = AppTheme.FontBold;
                if (Convert.ToDecimal(e.Value) < PassingGrade)
                    e.CellStyle.ForeColor = AppTheme.ButtonDelete;
            }
        }

        // Safety net: never show the big default DataGridView error box.
        private void dgvGrades_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        // =====================================================================
        //  SAVE (create + update)
        // =====================================================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dgvGrades.Rows.Count == 0) return;
            if (!dgvGrades.EndEdit()) return;   // a cell still has an invalid value

            int saved = 0;
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tx = conn.BeginTransaction();
                try
                {
                    foreach (DataGridViewRow row in dgvGrades.Rows)
                    {
                        decimal? prelim = Score(row, "colPrelim");
                        decimal? midterm = Score(row, "colMidterm");
                        decimal? finals = Score(row, "colFinals");
                        bool hasGrade = Value(row, "GradeID") != DBNull.Value;

                        // Nothing typed and nothing saved before -> skip this student.
                        if (!prelim.HasValue && !midterm.HasValue && !finals.HasValue && !hasGrade && !IsDropped(row))
                            continue;

                        decimal? finalGrade;
                        string remarks;
                        ComputeGrade(prelim, midterm, finals, IsDropped(row), out finalGrade, out remarks);

                        SqlCommand cmd = new SqlCommand(
                            "IF EXISTS (SELECT 1 FROM Grades WHERE DetailID = @DetailID) " +
                            "    UPDATE Grades SET Prelim = @Prelim, Midterm = @Midterm, Finals = @Finals, " +
                            "           FinalGrade = @FinalGrade, Remarks = @Remarks, DateUpdated = GETDATE() " +
                            "    WHERE DetailID = @DetailID " +
                            "ELSE " +
                            "    INSERT INTO Grades (DetailID, Prelim, Midterm, Finals, FinalGrade, Remarks) " +
                            "    VALUES (@DetailID, @Prelim, @Midterm, @Finals, @FinalGrade, @Remarks)", conn, tx);

                        cmd.Parameters.AddWithValue("@DetailID", Convert.ToInt32(Value(row, "DetailID")));
                        cmd.Parameters.Add(DecimalParameter("@Prelim", prelim));
                        cmd.Parameters.Add(DecimalParameter("@Midterm", midterm));
                        cmd.Parameters.Add(DecimalParameter("@Finals", finals));
                        cmd.Parameters.Add(DecimalParameter("@FinalGrade", finalGrade));
                        cmd.Parameters.AddWithValue("@Remarks", remarks);
                        cmd.ExecuteNonQuery();
                        saved++;
                    }

                    tx.Commit();
                }
                catch (SqlException ex)
                {
                    tx.Rollback();
                    MessageBox.Show("Database Error: " + ex.Message + "\n\nNothing was saved.",
                        "SUBAY - SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            MessageBox.Show(saved == 0 ? "There were no scores to save." : "Grades saved for " + saved + " student(s).",
                "SUBAY", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadSheet();
        }

        // =====================================================================
        //  DELETE - the grade of the selected student only
        // =====================================================================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = dgvGrades.CurrentRow;
            if (row == null)
            {
                MessageBox.Show("Click a student in the list first.", "SUBAY",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (Value(row, "GradeID") == DBNull.Value)
            {
                MessageBox.Show(row.Cells["colStudent"].Value + " has no saved grade to delete.", "SUBAY",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Delete the saved grade of " + row.Cells["colStudent"].Value + "?\n\n" + cboClass.Text,
                    "SUBAY - Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            int rows = DatabaseHelper.ExecuteNonQuery(
                "DELETE FROM Grades WHERE DetailID = @DetailID",
                new[] { new SqlParameter("@DetailID", Convert.ToInt32(Value(row, "DetailID"))) });

            if (rows > 0)
            {
                MessageBox.Show("Grade deleted.", "SUBAY", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadSheet();
            }
        }

        // =====================================================================
        //  Helpers
        // =====================================================================

        /// <summary>A score cell as a number, or null if blank.</summary>
        private static decimal? Score(DataGridViewRow row, string column)
        {
            object value = row.Cells[column].Value;
            if (value == null || value == DBNull.Value || Convert.ToString(value).Trim() == "") return null;
            return Convert.ToDecimal(value);
        }

        /// <summary>A hidden value of the row (DetailID, GradeID, EnrollmentStatus) from its DataTable row.</summary>
        private static object Value(DataGridViewRow row, string field)
        {
            DataRowView data = row.DataBoundItem as DataRowView;
            return data == null ? DBNull.Value : data[field];
        }

        private static bool IsDropped(DataGridViewRow row)
        {
            return Convert.ToString(Value(row, "EnrollmentStatus")) == "Dropped";
        }

        /// <summary>A DECIMAL(5,2) parameter that becomes NULL when there is no value.</summary>
        private static SqlParameter DecimalParameter(string name, decimal? value)
        {
            return new SqlParameter(name, SqlDbType.Decimal)
            {
                Precision = 5,
                Scale = 2,
                Value = value.HasValue ? (object)value.Value : DBNull.Value
            };
        }

        private static string Percent(decimal weight)
        {
            return (weight * 100).ToString("0") + "%";
        }
    }
}
