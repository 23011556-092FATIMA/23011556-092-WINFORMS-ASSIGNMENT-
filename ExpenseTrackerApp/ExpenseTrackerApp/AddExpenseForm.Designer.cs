namespace ExpenseTrackerApp
{
    partial class AddExpenseForm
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
            lblTitle = new Label();
            lblType = new Label();
            cmbType = new ComboBox();
            label1 = new Label();
            txtAmount = new TextBox();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            lblDesc = new Label();
            txtDesc = new TextBox();
            btnCancel = new Button();
            btnSave = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(33, 27);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(260, 38);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Add  New Expense";
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Font = new Font("Verdana", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblType.Location = new Point(22, 118);
            lblType.Name = "lblType";
            lblType.Size = new Size(179, 29);
            lblType.TabIndex = 1;
            lblType.Text = "Expense Type";
            // 
            // cmbType
            // 
            cmbType.FormattingEnabled = true;
            cmbType.Location = new Point(259, 118);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(398, 38);
            cmbType.TabIndex = 2;
            cmbType.Text = "Food, Transport, Shopping, Bills, Other";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(44, 179);
            label1.Name = "label1";
            label1.Size = new Size(106, 29);
            label1.TabIndex = 3;
            label1.Text = "Amount";
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(259, 179);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(150, 35);
            txtAmount.TabIndex = 4;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Verdana", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblDate.Location = new Point(42, 240);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(68, 29);
            lblDate.TabIndex = 5;
            lblDate.Text = "Date";
            // 
            // dtpDate
            // 
            dtpDate.Location = new Point(259, 240);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(359, 35);
            dtpDate.TabIndex = 6;
            // 
            // lblDesc
            // 
            lblDesc.AutoSize = true;
            lblDesc.Font = new Font("Verdana", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblDesc.Location = new Point(33, 318);
            lblDesc.Name = "lblDesc";
            lblDesc.Size = new Size(149, 29);
            lblDesc.TabIndex = 7;
            lblDesc.Text = "Description";
            // 
            // txtDesc
            // 
            txtDesc.Location = new Point(262, 315);
            txtDesc.Multiline = true;
            txtDesc.Name = "txtDesc";
            txtDesc.Size = new Size(395, 40);
            txtDesc.TabIndex = 8;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI Symbol", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.Location = new Point(542, 385);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(212, 43);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Cancel Expense";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(314, 380);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(199, 53);
            btnSave.TabIndex = 11;
            btnSave.Text = "Save Expense";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // AddExpenseForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(txtDesc);
            Controls.Add(lblDesc);
            Controls.Add(dtpDate);
            Controls.Add(lblDate);
            Controls.Add(txtAmount);
            Controls.Add(label1);
            Controls.Add(cmbType);
            Controls.Add(lblType);
            Controls.Add(lblTitle);
            Name = "AddExpenseForm";
            Text = "AddExpenseForm";
            Load += AddExpenseForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblType;
        private ComboBox cmbType;
        private Label label1;
        private TextBox txtAmount;
        private Label lblDate;
        private DateTimePicker dtpDate;
        private Label lblDesc;
        private TextBox txtDesc;
        private Button btnCancel;
        private Button btnSave;
    }
}