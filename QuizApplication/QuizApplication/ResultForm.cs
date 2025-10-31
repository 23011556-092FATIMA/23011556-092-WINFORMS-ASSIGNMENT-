using System;
using System.Windows.Forms;

namespace QuizApplication
{
    public partial class ResultForm : Form
    {
        public ResultForm()
        {
            InitializeComponent();
            this.Text = "Result - Quiz Application";
        }

        private void ResultForm_Load(object sender, EventArgs e)
        {
            lblUser.Text = $"Name: {Program.UserName}";
            lblScore.Text = $"Your Score: {Program.Score} / 5";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
