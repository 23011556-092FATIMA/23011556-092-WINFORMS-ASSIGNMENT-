using System;
using System.Windows.Forms;

namespace StudentManagementApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // start with login screen
            Application.Run(new LoginForm());
        }
    }
}
