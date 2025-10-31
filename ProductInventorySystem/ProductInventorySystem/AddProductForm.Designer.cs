namespace ProductInventorySystem
{
    partial class AddProductForm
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
            txtPrice = new TextBox();
            txtQty = new TextBox();
            txtID = new TextBox();
            txtName = new TextBox();
            lblID = new Label();
            lbName = new Label();
            lblPrice = new Label();
            lblQty = new Label();
            btnSave = new Button();
            SuspendLayout();
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(159, 203);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(168, 35);
            txtPrice.TabIndex = 0;
            // 
            // txtQty
            // 
            txtQty.Location = new Point(159, 274);
            txtQty.Name = "txtQty";
            txtQty.Size = new Size(168, 35);
            txtQty.TabIndex = 2;
            // 
            // txtID
            // 
            txtID.Location = new Point(159, 38);
            txtID.Name = "txtID";
            txtID.Size = new Size(168, 35);
            txtID.TabIndex = 4;
            // 
            // txtName
            // 
            txtName.Location = new Point(182, 114);
            txtName.Name = "txtName";
            txtName.Size = new Size(166, 35);
            txtName.TabIndex = 6;
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Location = new Point(37, 38);
            lblID.Name = "lblID";
            lblID.Size = new Size(88, 30);
            lblID.TabIndex = 7;
            lblID.Text = "Enter ID";
            // 
            // lbName
            // 
            lbName.AutoSize = true;
            lbName.Location = new Point(37, 119);
            lbName.Name = "lbName";
            lbName.Size = new Size(69, 30);
            lbName.TabIndex = 9;
            lbName.Text = "Name";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(37, 208);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(58, 30);
            lblPrice.TabIndex = 11;
            lblPrice.Text = "Price";
            // 
            // lblQty
            // 
            lblQty.AutoSize = true;
            lblQty.Location = new Point(28, 274);
            lblQty.Name = "lblQty";
            lblQty.Size = new Size(46, 30);
            lblQty.TabIndex = 13;
            lblQty.Text = "Qty";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(616, 372);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(112, 34);
            btnSave.TabIndex = 14;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // AddProductForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSave);
            Controls.Add(lblQty);
            Controls.Add(lblPrice);
            Controls.Add(lbName);
            Controls.Add(lblID);
            Controls.Add(txtName);
            Controls.Add(txtID);
            Controls.Add(txtQty);
            Controls.Add(txtPrice);
            Name = "AddProductForm";
            Text = "AddProductForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPrice;
        private TextBox txtQty;
        private TextBox txtID;
        private TextBox txtName;
        private Label lblID;
        private Label lbName;
        private Label lblPrice;
        private Label lblQty;
        private Button btnSave;
    }
}