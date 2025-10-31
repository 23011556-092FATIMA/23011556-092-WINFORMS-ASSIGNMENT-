namespace CalculatorWithHistory
{
    partial class HistoryForm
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
            lstHistory = new ListBox();
            btnClearHistory = new Button();
            btnClose = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(73, 44);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(78, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "History";
            // 
            // lstHistory
            // 
            lstHistory.FormattingEnabled = true;
            lstHistory.ItemHeight = 30;
            lstHistory.Location = new Point(73, 147);
            lstHistory.Name = "lstHistory";
            lstHistory.Size = new Size(395, 184);
            lstHistory.TabIndex = 1;
            lstHistory.Click += HistoryForm_Load;
            // 
            // btnClearHistory
            // 
            btnClearHistory.Location = new Point(548, 225);
            btnClearHistory.Name = "btnClearHistory";
            btnClearHistory.Size = new Size(211, 48);
            btnClearHistory.TabIndex = 2;
            btnClearHistory.Text = "Clear History";
            btnClearHistory.UseVisualStyleBackColor = true;
            btnClearHistory.Click += btnClearHistory_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(548, 301);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(211, 57);
            btnClose.TabIndex = 3;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // HistoryForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnClose);
            Controls.Add(btnClearHistory);
            Controls.Add(lstHistory);
            Controls.Add(lblTitle);
            Name = "HistoryForm";
            Text = "History";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private ListBox lstHistory;
        private Button btnClearHistory;
        private Button btnClose;
    }
}