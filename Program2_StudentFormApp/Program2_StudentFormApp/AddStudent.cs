
using System;
using System.Windows.Forms;

namespace StudentManagementApp
{
    public partial class AddStudent : Form
    {
        public AddStudent()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // make a new student
            Student s = new Student();
            s.Name = txtName.Text;
            s.Age = int.Parse(txtAge.Text);
            s.ClassName = txtClass.Text;

            // add to the main list (in Dashboard)
            Dashboard.students.Add(s);

            MessageBox.Show("Student Added Successfully!");

            this.Close(); // close form after saving
        }
    }
}
