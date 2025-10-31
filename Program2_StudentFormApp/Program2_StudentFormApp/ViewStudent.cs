using System;
using System.Linq;
using System.Windows.Forms;

namespace StudentManagementApp
{
    public partial class ViewStudent : Form
    {
        public ViewStudent()
        {
            InitializeComponent();
        }

        private void ViewStudents_Load(object sender, EventArgs e)
        {
            // Show all students in DataGridView
            dgvStudents.DataSource = null;
            dgvStudents.DataSource = Dashboard.students;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow != null)
            {
                int index = dgvStudents.CurrentRow.Index;
                Dashboard.students.RemoveAt(index);
                dgvStudents.DataSource = null;
                dgvStudents.DataSource = Dashboard.students;
                MessageBox.Show("Student deleted successfully!");
            }
            else
            {
                MessageBox.Show("Please select a student to delete.");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
