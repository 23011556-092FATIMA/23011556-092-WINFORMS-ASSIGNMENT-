using System;
using System.Windows.Forms;

namespace CalculatorWithHistory
{
    public partial class HistoryForm : Form
    {
        public HistoryForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;
            UpdateTitle();
        }

        private void UpdateTitle()
        {
            this.Text = $"History - {Program.UserName}";
        }

        private void HistoryForm_Load(object sender, EventArgs e)
        {
            RefreshHistoryList();
        }

        private void RefreshHistoryList()
        {
            lstHistory.Items.Clear();
            foreach (var item in Program.History)
            {
                lstHistory.Items.Add(item);
            }
        }

        private void btnClearHistory_Click(object sender, EventArgs e)
        {
            var ok = MessageBox.Show("Clear all history?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ok == DialogResult.Yes)
            {
                Program.History.Clear();
                RefreshHistoryList();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
