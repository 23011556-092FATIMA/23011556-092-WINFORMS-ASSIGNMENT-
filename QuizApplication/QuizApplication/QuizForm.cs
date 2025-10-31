using System;
using System.Windows.Forms;

namespace QuizApplication
{
    public partial class QuizForm : Form
    {
        public QuizForm()
        {
            InitializeComponent();
            this.Text = $"Quiz - {Program.UserName}";

            // Originality: unique question label colors
            lblQ1.ForeColor = System.Drawing.Color.MediumPurple;
            lblQ2.ForeColor = System.Drawing.Color.Teal;
            lblQ3.ForeColor = System.Drawing.Color.DarkOrange;
            lblQ4.ForeColor = System.Drawing.Color.ForestGreen;
            lblQ5.ForeColor = System.Drawing.Color.Sienna;
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            int score = 0;

            // Check correct answers
            if (rbtnQ1_4.Checked) score++;      // Q1 correct = "4"
            if (rbtnQ2_Paris.Checked) score++;  // Q2 correct = "Paris"
            if (rbtnQ3_Blue.Checked) score++;   // Q3 correct = "Blue"
            if (rbtnQ4_5.Checked) score++;      // Q4 correct = "5"
            if (rbtnQ5_Cold.Checked) score++;   // Q5 correct = "Cold"

            Program.Score = score;

            ResultForm rf = new ResultForm();
            this.Hide();
            rf.ShowDialog();
            this.Close();
        }
    }
}
