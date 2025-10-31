using System;
using System.Windows.Forms;

namespace QuizApplication
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            this.Text = "Login - YourNameHere";
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();
            if (string.IsNullOrEmpty(user))
            {
                MessageBox.Show("Please enter your name.");
                return;
            }

            Program.UserName = user;

            // ? Open the QuizForm
            QuizForm quiz = new QuizForm();
            this.Hide();
            quiz.ShowDialog();
            this.Close();
        }
    }
}

