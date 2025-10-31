using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace CalculatorWithHistory
{
    static class Program
    {
        // ?? Shared application state
        public static List<string> History = new List<string>();
        public static string UserName = "Unknown Student"; // Will be set in LoginForm

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // ?? Start the app with the Login Form
            Application.Run(new LoginForm());
        }
    }
}
