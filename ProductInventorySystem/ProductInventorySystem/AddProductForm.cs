using System;
using System.Windows.Forms;

namespace ProductInventorySystem
{
    public partial class AddProductForm : Form
    {
        public AddProductForm()
        {
            InitializeComponent();
            this.Text = $"Add Product - {Program.UserName}";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(txtPrice.Text) || string.IsNullOrEmpty(txtQty.Text))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            if (!int.TryParse(txtID.Text, out int id) ||
                !decimal.TryParse(txtPrice.Text, out decimal price) ||
                !int.TryParse(txtQty.Text, out int qty))
            {
                MessageBox.Show("Invalid input for ID, Price, or Quantity.");
                return;
            }

            Product p = new Product()
            {
                ID = id,
                Name = txtName.Text,
                Price = price,
                Quantity = qty
            };

            Program.Products.Add(p);
            MessageBox.Show("Product added successfully!");
            this.Close();
        }
    }
}
