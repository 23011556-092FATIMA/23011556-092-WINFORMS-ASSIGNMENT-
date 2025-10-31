namespace CalculatorWithHistory
{
    partial class CalculatorForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblNum1 = new Label();
            lblNum2 = new Label();
            lblResultText = new Label();
            lblResult = new Label();
            txtNum1 = new TextBox();
            txtNum2 = new TextBox();
            btnAdd = new Button();
            btnMultiply = new Button();
            btnLogout = new Button();
            btnSubtract = new Button();
            btnDivide = new Button();
            btnShowHistory = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(24, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(106, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Calculator";
            // 
            // lblNum1
            // 
            lblNum1.AutoSize = true;
            lblNum1.Location = new Point(49, 88);
            lblNum1.Name = "lblNum1";
            lblNum1.Size = new Size(100, 30);
            lblNum1.TabIndex = 2;
            lblNum1.Text = "Number1";
            // 
            // lblNum2
            // 
            lblNum2.AutoSize = true;
            lblNum2.Location = new Point(301, 76);
            lblNum2.Name = "lblNum2";
            lblNum2.Size = new Size(100, 30);
            lblNum2.TabIndex = 4;
            lblNum2.Text = "Number2";
            // 
            // lblResultText
            // 
            lblResultText.AutoSize = true;
            lblResultText.Location = new Point(667, 339);
            lblResultText.Name = "lblResultText";
            lblResultText.Size = new Size(69, 30);
            lblResultText.TabIndex = 6;
            lblResultText.Text = "Result";
            lblResultText.Click += this.lblResultText_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(716, 383);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(0, 30);
            lblResult.TabIndex = 8;
            // 
            // txtNum1
            // 
            txtNum1.Location = new Point(33, 148);
            txtNum1.Name = "txtNum1";
            txtNum1.Size = new Size(150, 35);
            txtNum1.TabIndex = 9;
            // 
            // txtNum2
            // 
            txtNum2.Location = new Point(266, 146);
            txtNum2.Name = "txtNum2";
            txtNum2.Size = new Size(150, 35);
            txtNum2.TabIndex = 10;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(503, 126);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(124, 41);
            btnAdd.TabIndex = 11;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnMultiply
            // 
            btnMultiply.Location = new Point(514, 266);
            btnMultiply.Name = "btnMultiply";
            btnMultiply.Size = new Size(101, 39);
            btnMultiply.TabIndex = 13;
            btnMultiply.Text = "Multiply";
            btnMultiply.UseVisualStyleBackColor = true;
            btnMultiply.Click += btnMultiply_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(266, 339);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(182, 52);
            btnLogout.TabIndex = 15;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnSubtract
            // 
            btnSubtract.Location = new Point(515, 185);
            btnSubtract.Name = "btnSubtract";
            btnSubtract.Size = new Size(100, 51);
            btnSubtract.TabIndex = 17;
            btnSubtract.Text = "Subtract";
            btnSubtract.UseVisualStyleBackColor = true;
            btnSubtract.Click += btnSubtract_Click;
            // 
            // btnDivide
            // 
            btnDivide.Location = new Point(502, 314);
            btnDivide.Name = "btnDivide";
            btnDivide.Size = new Size(125, 41);
            btnDivide.TabIndex = 19;
            btnDivide.Text = "Divide";
            btnDivide.UseVisualStyleBackColor = true;
            btnDivide.Click += btnDivide_Click;
            // 
            // btnShowHistory
            // 
            btnShowHistory.Location = new Point(-4, 339);
            btnShowHistory.Name = "btnShowHistory";
            btnShowHistory.Size = new Size(235, 61);
            btnShowHistory.TabIndex = 21;
            btnShowHistory.Text = "ShowHistory";
            btnShowHistory.UseVisualStyleBackColor = true;
            btnShowHistory.Click += btnShowHistory_Click;
            // 
            // CalculatorForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnShowHistory);
            Controls.Add(btnDivide);
            Controls.Add(btnSubtract);
            Controls.Add(btnLogout);
            Controls.Add(btnMultiply);
            Controls.Add(btnAdd);
            Controls.Add(txtNum2);
            Controls.Add(txtNum1);
            Controls.Add(lblResult);
            Controls.Add(lblResultText);
            Controls.Add(lblNum2);
            Controls.Add(lblNum1);
            Controls.Add(lblTitle);
            Name = "CalculatorForm";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblNum1;
        private Label lblNum2;
        private Label lblResultText;
        private Label lblResult;
        private TextBox txtNum1;
        private TextBox txtNum2;
        private Button btnAdd;
        private Button btnMultiply;
        private Button btnLogout;
        private Button btnSubtract;
        private Button btnDivide;
        private Button btnShowHistory;
    }
}
