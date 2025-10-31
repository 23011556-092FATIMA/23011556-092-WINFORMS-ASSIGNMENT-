namespace ProductInventorySystem
{
    partial class DashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblWelcome = new Label();
            btnAddProduct = new Button();
            btnViewProducts = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(62, 26);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(179, 30);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "“Welcome, [User]”";
            // 
            // btnAddProduct
            // 
            btnAddProduct.BackColor = SystemColors.ActiveCaption;
            btnAddProduct.FlatStyle = FlatStyle.Popup;
            btnAddProduct.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnAddProduct.Location = new Point(62, 114);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(188, 60);
            btnAddProduct.TabIndex = 1;
            btnAddProduct.Text = "Add Product";
            btnAddProduct.UseVisualStyleBackColor = false;
            btnAddProduct.Click += btnAddProduct_Click;
            // 
            // btnViewProducts
            // 
            btnViewProducts.Location = new Point(353, 202);
            btnViewProducts.Name = "btnViewProducts";
            btnViewProducts.Size = new Size(382, 81);
            btnViewProducts.TabIndex = 3;
            btnViewProducts.Text = "View Products";
            btnViewProducts.UseVisualStyleBackColor = true;
            btnViewProducts.Click += btnViewProducts_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(53, 309);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(357, 76);
            btnExit.TabIndex = 5;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnExit);
            Controls.Add(btnViewProducts);
            Controls.Add(btnAddProduct);
            Controls.Add(lblWelcome);
            Name = "DashboardForm";
            Text = "DashboardForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcome;
        private Button btnAddProduct;
        private Button btnViewProducts;
        private Button btnExit;
    }
}