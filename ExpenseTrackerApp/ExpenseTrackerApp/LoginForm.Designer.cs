namespace ExpenseTrackerApp
{
    partial class LoginForm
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
            lblUser = new Label();
            txtUser = new TextBox();
            btnLogin = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(58, 34);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(326, 38);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Expense Tracker - Login";
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI Historic", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUser.Location = new Point(72, 166);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(111, 30);
            lblUser.TabIndex = 2;
            lblUser.Text = "Username";
            // 
            // txtUser
            // 
            txtUser.Font = new Font("SimSun", 14F, FontStyle.Italic, GraphicsUnit.Point, 0);
            txtUser.Location = new Point(270, 166);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(150, 39);
            txtUser.TabIndex = 3;
            // 
            // btnLogin
            // 
            btnLogin.Font = new Font("Segoe UI Variable Display", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogin.Location = new Point(616, 360);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(156, 55);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLogin);
            Controls.Add(txtUser);
            Controls.Add(lblUser);
            Controls.Add(lblTitle);
            Name = "LoginForm";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblUser;
        private TextBox txtUser;
        private Button btnLogin;
    }
}
