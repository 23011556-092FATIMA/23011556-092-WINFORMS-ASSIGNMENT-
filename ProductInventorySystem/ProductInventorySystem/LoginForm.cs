using System;
using System.Windows.Forms;

namespace ProductInventorySystem
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            this.Text = "Login - YourNameHere";
            lblTitle.Font = new System.Drawing.Font("Comic Sans MS", 12, System.Drawing.FontStyle.Bold);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();

            if (string.IsNullOrEmpty(user))
            {
                MessageBox.Show("Please enter a username.");
                return;
            }

            Program.UserName = user;
            DashboardForm dash = new DashboardForm();
            this.Hide();
            dash.ShowDialog();
            this.Close();
        }
    }
}
