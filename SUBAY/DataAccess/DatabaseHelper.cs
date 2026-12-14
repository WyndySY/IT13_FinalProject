using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SUBAY.DataAccess
{
    public static class DatabaseHelper
    {
        private static DateTime _lastConnectionErrorUtc = DateTime.MinValue;

        private static string GetConnectionString()
        {
            ConnectionStringSettings setting = ConfigurationManager.ConnectionStrings["SubayDB"];
            if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
            {
                throw new ConfigurationErrorsException(
                    "The 'SubayDB' connection string is missing in App.config.");
            }
            return setting.ConnectionString;
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(GetConnectionString());
        }

        // use for SELECT queries (DataGridViews, ComboBoxes, Login checks)
        public static DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = GetConnection())
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            catch (SqlException ex)
            {
                ShowFriendlySqlError("Could not load data", ex);
            }
            catch (Exception ex) when (ex is ConfigurationErrorsException || ex is InvalidOperationException)
            {
                ShowFriendlyConfigError(ex);
            }
            return dt;
        }

        // use for INSERT, UPDATE, DELETE queries
        public static int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            int rowsAffected = 0;
            try
            {
                using (SqlConnection conn = GetConnection())
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                ShowFriendlySqlError("Database operation failed", ex);
            }
            catch (Exception ex) when (ex is ConfigurationErrorsException || ex is InvalidOperationException)
            {
                ShowFriendlyConfigError(ex);
            }
            return rowsAffected;
        }

        // use for COUNT(*) or single-value lookups (Dashboard KPIs, ID checks)
        public static object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            object result = null;
            try
            {
                using (SqlConnection conn = GetConnection())
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    conn.Open();
                    result = cmd.ExecuteScalar();
                }
            }
            catch (SqlException ex)
            {
                ShowFriendlySqlError("Database lookup failed", ex);
            }
            catch (Exception ex) when (ex is ConfigurationErrorsException || ex is InvalidOperationException)
            {
                ShowFriendlyConfigError(ex);
            }
            return result;
        }

        private static bool IsConnectionError(SqlException ex)
        {
            switch (ex.Number)
            {
                case -1:    // Network / instance not found
                case -2:    // Timeout expired
                case 2:     // SQL Server not reachable
                case 53:    // Named pipes / network path not found
                case 233:   // No process on the other end of the pipe
                case 4060:  // Cannot open database requested by login
                case 18456: // Login failed
                case 10054: // Connection forcibly closed
                case 10060: // Connection timed out
                case 10061: // Connection refused
                    return true;
                default:
                    return false;
            }
        }

        private static void ShowFriendlySqlError(string context, SqlException ex)
        {
            if (IsConnectionError(ex))
            {
                DateTime now = DateTime.UtcNow;
                if ((now - _lastConnectionErrorUtc).TotalSeconds < 3)
                    return;
                _lastConnectionErrorUtc = now;

                MessageBox.Show(
                    "Cannot connect to the SUBAY database.\n\n" +
                    "Please check that:\n" +
                    "  1. SQL Server is running\n" +
                    "  2. The SubayDB database has been created\n" +
                    "  3. The connection string in App.config is correct",
                    "SUBAY - Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show(
                    "This record already exists. Please check for duplicate codes, numbers, or email addresses.",
                    "SUBAY - Duplicate Entry",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (ex.Number == 547)
            {
                MessageBox.Show(
                    "This action cannot be completed because the record is linked to other data.",
                    "SUBAY - Record In Use",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(
                context + ": " + ex.Message,
                "SUBAY - Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private static void ShowFriendlyConfigError(Exception ex)
        {
            MessageBox.Show(
                "Database configuration error.\n\n" + ex.Message,
                "SUBAY - Configuration Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
