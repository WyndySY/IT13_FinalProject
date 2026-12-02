using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SUBAY
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // This loop lets the user log out and log back in
            // without restarting the whole app.
            while (true)
            {
                // 1) Show the login window and WAIT until it closes.
                using (frmLogin login = new frmLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        return;   // user clicked Exit or closed the window: quit the app
                }

                // 2) Login worked: open the main window.
                frmMain main = new frmMain();
                Application.Run(main);

                // 3) Main window closed. If it was because of Logout, loop back
                //    to the login screen; otherwise (X button) quit the app.
                if (!main.LoggedOut)
                    return;
            }
        }
    }
}
