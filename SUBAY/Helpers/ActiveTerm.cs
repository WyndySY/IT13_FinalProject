using System;
using System.Data;
using System.Data.SqlClient;
using SUBAY.DataAccess;

namespace SUBAY.Helpers
{
    /// <summary>
    /// Stores and updates the currently active School Year and Semester from AcademicTerms.
    /// </summary>
    public static class ActiveTerm
    {
        public static string SchoolYear { get; private set; } = Helpers.SchoolYear.Current();
        public static string Semester { get; private set; } = "1st Semester";

        public static string Label => SchoolYear + "  •  " + Semester;

        public static event EventHandler Changed;

        public static void Load()
        {
            DataTable dt = DatabaseHelper.ExecuteQuery(
                "IF OBJECT_ID('dbo.AcademicTerms', 'U') IS NOT NULL " +
                "    SELECT TOP 1 SchoolYear, Semester FROM AcademicTerms WHERE IsActive = 1 ORDER BY TermID DESC;");

            if (dt.Rows.Count > 0)
            {
                SchoolYear = dt.Rows[0]["SchoolYear"].ToString();
                Semester = dt.Rows[0]["Semester"].ToString();
            }
            else
            {
                SchoolYear = Helpers.SchoolYear.Current();
                Semester = "1st Semester";
            }
        }

        public static bool SetActive(string schoolYear, string semester)
        {
            if (string.IsNullOrWhiteSpace(schoolYear) || string.IsNullOrWhiteSpace(semester))
                return false;

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tx = conn.BeginTransaction();
                try
                {
                    using (SqlCommand reset = new SqlCommand("UPDATE AcademicTerms SET IsActive = 0;", conn, tx))
                    {
                        reset.ExecuteNonQuery();
                    }

                    using (SqlCommand upsert = new SqlCommand(
                        "IF EXISTS (SELECT 1 FROM AcademicTerms WHERE SchoolYear = @SY AND Semester = @Sem) " +
                        "    UPDATE AcademicTerms SET IsActive = 1 WHERE SchoolYear = @SY AND Semester = @Sem; " +
                        "ELSE " +
                        "    INSERT INTO AcademicTerms (SchoolYear, Semester, IsActive) VALUES (@SY, @Sem, 1);",
                        conn, tx))
                    {
                        upsert.Parameters.AddWithValue("@SY", schoolYear);
                        upsert.Parameters.AddWithValue("@Sem", semester);
                        upsert.ExecuteNonQuery();
                    }

                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }

            SchoolYear = schoolYear;
            Semester = semester;
            Changed?.Invoke(null, EventArgs.Empty);
            return true;
        }
    }
}
