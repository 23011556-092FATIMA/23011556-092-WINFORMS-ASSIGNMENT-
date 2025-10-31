using System;
using System.Windows.Forms;

namespace ExpenseTrackerApp
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();

            if (string.IsNullOrEmpty(user))
            {
                MessageBox.Show("Please enter your username.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUser.Focus();
                return;
            }

            Program.UserName = user;
            Program.EnsureExpenseFile();

            // Open Dashboard
            DashboardForm dash = new DashboardForm();
            this.Hide();
            dash.ShowDialog();
            this.Close();
        }
    }
}
