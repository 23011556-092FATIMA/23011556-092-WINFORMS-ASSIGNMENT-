using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace StudentManagementApp
{
    public partial class Dashboard : Form
    {
        // one shared list of students
        public static List<Student> students = new List<Student>();

        public Dashboard()
        {
            InitializeComponent();
            this.Text = "Student System by Fatima"; // change Ali to your name
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            AddStudent add = new AddStudent();
            add.ShowDialog(); // open Add Student form
        }

        private void btnViewStudents_Click(object sender, EventArgs e)
        {
            ViewStudent view = new ViewStudent();
            view.ShowDialog(); // open View Students form
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit(); // close the app
        }
    }
}
