using System;
using System.Windows.Forms;

namespace CalculatorWithHistory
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
                MessageBox.Show("Please enter your name.", "Login required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUser.Focus();
                return;
            }

            // Save to shared Program.UserName
            Program.UserName = user;

            // Open Calculator form
            CalculatorForm calc = new CalculatorForm();
            this.Hide(); // hide login
            calc.ShowDialog(); // show calculator modally

            // when calculator closes, show login again (or exit)
            this.Show();
        }
    }
}
