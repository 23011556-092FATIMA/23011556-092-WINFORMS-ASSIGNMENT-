using System;
using System.Globalization;
using System.Windows.Forms;

namespace CalculatorWithHistory
{
    public partial class CalculatorForm : Form
    {

        public CalculatorForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            UpdateTitle();
        }

        private void lblResultText_Click(object sender, EventArgs e)
        {
            // This event is not needed, but defined to avoid build errors.
        }

        private void UpdateTitle()
        {
            // Show student's name in title bar as required
            this.Text = $"Calculator - {Program.UserName}";
        }

        private bool TryGetInputs(out double a, out double b)
        {
            a = 0;
            b = 0;

            if (!double.TryParse(txtNum1.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out a))
            {
                MessageBox.Show("Please enter a valid number for Number 1.", "Input error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNum1.Focus();
                return false;
            }

            if (!double.TryParse(txtNum2.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out b))
            {
                MessageBox.Show("Please enter a valid number for Number 2.", "Input error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNum2.Focus();
                return false;
            }

            return true;
        }

        private void RecordHistory(string entry)
        {
            // Add timestamp to entry for clarity
            string timestamped = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {entry}";
            Program.History.Add(timestamped);
        }

        private void DisplayResult(double res)
        {
            lblResult.Text = res.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!TryGetInputs(out double a, out double b)) return;
            double res = a + b;
            DisplayResult(res);
            RecordHistory($"{a} + {b} = {res}");
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            if (!TryGetInputs(out double a, out double b)) return;
            double res = a - b;
            DisplayResult(res);
            RecordHistory($"{a} - {b} = {res}");
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            if (!TryGetInputs(out double a, out double b)) return;
            double res = a * b;
            DisplayResult(res);
            RecordHistory($"{a} × {b} = {res}");
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            if (!TryGetInputs(out double a, out double b)) return;
            if (b == 0)
            {
                MessageBox.Show("Cannot divide by zero.", "Math error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            double res = a / b;
            DisplayResult(res);
            RecordHistory($"{a} ÷ {b} = {res}");
        }

        private void btnShowHistory_Click(object sender, EventArgs e)
        {
            HistoryForm hist = new HistoryForm();
            hist.ShowDialog(); // show history modally
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Optional: clear history and user name or just close calculator
            this.Close();
        }
    }
}
