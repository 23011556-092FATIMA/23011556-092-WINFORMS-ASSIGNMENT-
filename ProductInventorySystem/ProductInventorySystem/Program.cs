using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ProductInventorySystem
{
    internal static class Program
    {
        public static string UserName;
        public static List<Product> Products = new List<Product>();

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }
}
