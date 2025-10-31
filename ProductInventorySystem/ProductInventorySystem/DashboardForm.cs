using System;
using System.Windows.Forms;

namespace ProductInventorySystem
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
            this.Text = $"Dashboard - {Program.UserName}";
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Welcome, {Program.UserName}!";
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            AddProductForm add = new AddProductForm();
            add.ShowDialog();
        }

        private void btnViewProducts_Click(object sender, EventArgs e)
        {
            ViewProductsForm view = new ViewProductsForm();
            view.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
