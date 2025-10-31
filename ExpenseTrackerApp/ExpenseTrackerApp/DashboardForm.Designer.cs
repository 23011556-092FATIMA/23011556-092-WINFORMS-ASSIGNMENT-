namespace ExpenseTrackerApp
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
            lblTitle = new Label();
            dgvExpenses = new DataGridView();
            btnRefresh = new Button();
            btnLogout = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvExpenses).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(12, 26);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(314, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Expense Dashboard";
            // 
            // dgvExpenses
            // 
            dgvExpenses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvExpenses.Dock = DockStyle.Bottom;
            dgvExpenses.Location = new Point(0, 225);
            dgvExpenses.Name = "dgvExpenses";
            dgvExpenses.RowHeadersWidth = 62;
            dgvExpenses.Size = new Size(800, 225);
            dgvExpenses.TabIndex = 1;
            dgvExpenses.Click += btnAddExpense_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(366, 106);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(154, 53);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(586, 111);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(156, 43);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLogout);
            Controls.Add(btnRefresh);
            Controls.Add(dgvExpenses);
            Controls.Add(lblTitle);
            Name = "DashboardForm";
            Text = "DashboardForm";
            Load += DashboardForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvExpenses).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private DataGridView dgvExpenses;
        private Button btnRefresh;
        private Button btnLogout;
    }
}