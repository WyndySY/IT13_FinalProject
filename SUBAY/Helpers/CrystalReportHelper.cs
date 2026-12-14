using System;
using System.Data;
using System.IO;
using CrystalDecisions.CrystalReports.Engine;

namespace SUBAY.Helpers
{
    /// <summary>
    /// Loads .rpt Crystal Report templates from Reports\ and binds an in-memory
    /// DataSet ("SubayReportDS" / table "Rows") plus report header/footer parameters.
    /// </summary>
    public static class CrystalReportHelper
    {
        public static ReportDocument BuildReport(
            string rptFileName,
            DataTable sourceRows,
            string reportTitle,
            string headerInfo,
            string footerInfo)
        {
            string rptPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports", rptFileName);
            if (!File.Exists(rptPath))
                throw new FileNotFoundException("Crystal Report template not found: " + rptPath);

            DataSet ds = new DataSet("SubayReportDS");
            DataTable rows = sourceRows != null ? sourceRows.Copy() : new DataTable();
            rows.TableName = "Rows";
            ds.Tables.Add(rows);

            ReportDocument doc = new ReportDocument();
            doc.Load(rptPath);
            doc.SetDataSource(ds);

            SetParamIfExists(doc, "pReportTitle", reportTitle ?? "");
            SetParamIfExists(doc, "pHeaderInfo", headerInfo ?? "");
            SetParamIfExists(doc, "pFooterInfo", footerInfo ?? "");

            return doc;
        }

        private static void SetParamIfExists(ReportDocument doc, string name, string value)
        {
            try
            {
                doc.SetParameterValue(name, value ?? "");
            }
            catch
            {
                // Ignore if a custom template omits an optional parameter.
            }
        }
    }
}
