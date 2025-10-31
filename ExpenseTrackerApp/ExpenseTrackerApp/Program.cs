using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace ExpenseTrackerApp
{
    static class Program
    {
        public static string UserName = "Unknown User";
        public static string ExpenseFile = "expenses.txt";

        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Start at the login form
            Application.Run(new LoginForm());
        }

        // Helper method to ensure file exists
        public static void EnsureExpenseFile()
        {
            if (!File.Exists(ExpenseFile))
                File.Create(ExpenseFile).Close();
        }
    }
}
