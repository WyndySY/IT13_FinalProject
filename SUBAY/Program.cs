using System;
using System.Threading;
using System.Windows.Forms;

namespace SUBAY
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += Application_ThreadException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                using (frmLogin login = new frmLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        return;
                }

                frmMain main = new frmMain();
                Application.Run(main);

                if (!main.LoggedOut)
                    return;
            }
        }

        private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            ShowError(e.Exception);
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            ShowError(e.ExceptionObject as Exception);
        }

        private static void ShowError(Exception ex)
        {
            string details = ex == null ? "Unknown error." : ex.Message;

            MessageBox.Show(
                "Something went wrong, but SUBAY is still running.\n\n" +
                "Please try again. If the problem continues, contact the administrator.\n\n" +
                "Details: " + details,
                "SUBAY - Unexpected Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
