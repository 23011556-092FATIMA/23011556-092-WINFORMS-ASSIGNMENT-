using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ExpenseTrackerApp
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = $"Dashboard - {Program.UserName}";
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            LoadExpenses();
        }

        private void LoadExpenses()
        {
            Program.EnsureExpenseFile();

            dgvExpenses.Rows.Clear();
            dgvExpenses.Columns.Clear();

            dgvExpenses.Columns.Add("Type", "Expense Type");
            dgvExpenses.Columns.Add("Amount", "Amount");
            dgvExpenses.Columns.Add("Date", "Date");
            dgvExpenses.Columns.Add("Description", "Description");

            var lines = File.ReadAllLines(Program.ExpenseFile);
            foreach (var line in lines)
            {
                var parts = line.Split('|');
                if (parts.Length == 4)
                {
                    dgvExpenses.Rows.Add(parts[0], parts[1], parts[2], parts[3]);
                }
            }
        }

        private void btnAddExpense_Click(object sender, EventArgs e)
        {
            AddExpenseForm add = new AddExpenseForm();
            add.ShowDialog();
            LoadExpenses(); // refresh after adding
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadExpenses();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
