using System;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace ExpenseTrackerApp
{
    public partial class AddExpenseForm : Form
    {
        public AddExpenseForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = $"Add Expense - {Program.UserName}";
        }

        private void AddExpenseForm_Load(object sender, EventArgs e)
        {
            cmbType.Items.AddRange(new string[]
            {
                "Food", "Transport", "Shopping", "Bills", "Entertainment", "Other"
            });
            cmbType.SelectedIndex = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string type = cmbType.SelectedItem?.ToString();
            string amountText = txtAmount.Text.Trim();
            string date = dtpDate.Value.ToString("yyyy-MM-dd");
            string desc = txtDesc.Text.Trim();

            if (string.IsNullOrEmpty(amountText) || !decimal.TryParse(amountText, out decimal amount))
            {
                MessageBox.Show("Please enter a valid amount.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string record = $"{type}|{amount}|{date}|{desc}";
            File.AppendAllText(Program.ExpenseFile, record + Environment.NewLine);

            MessageBox.Show("Expense saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
