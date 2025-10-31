using System;
using System.Linq;
using System.Windows.Forms;

namespace ProductInventorySystem
{
    public partial class ViewProductsForm : Form
    {
        public ViewProductsForm()
        {
            InitializeComponent();
            this.Text = $"View Products - {Program.UserName}";
        }

        private void ViewProductsForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            dgvProducts.DataSource = null;
            dgvProducts.DataSource = Program.Products.ToList();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null) return;
            Product selected = (Product)dgvProducts.CurrentRow.DataBoundItem;

            string newName = Microsoft.VisualBasic.Interaction.InputBox("Edit Name:", "Edit Product", selected.Name);
            string newPrice = Microsoft.VisualBasic.Interaction.InputBox("Edit Price:", "Edit Product", selected.Price.ToString());
            string newQty = Microsoft.VisualBasic.Interaction.InputBox("Edit Quantity:", "Edit Product", selected.Quantity.ToString());

            if (decimal.TryParse(newPrice, out decimal p) && int.TryParse(newQty, out int q))
            {
                selected.Name = newName;
                selected.Price = p;
                selected.Quantity = q;
                LoadProducts();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null) return;
            Product selected = (Product)dgvProducts.CurrentRow.DataBoundItem;

            if (MessageBox.Show("Delete this product?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Program.Products.Remove(selected);
                LoadProducts();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
