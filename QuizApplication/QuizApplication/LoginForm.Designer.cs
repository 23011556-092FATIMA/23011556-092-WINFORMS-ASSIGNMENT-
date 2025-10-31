namespace QuizApplication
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
            lblName = new Label();
            txtUser = new TextBox();
            btnStart = new Button();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.BackColor = SystemColors.ActiveCaption;
            lblName.FlatStyle = FlatStyle.Popup;
            lblName.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.Location = new Point(12, 53);
            lblName.Name = "lblName";
            lblName.Size = new Size(241, 29);
            lblName.TabIndex = 0;
            lblName.Text = "Enter Your Name";
            // 
            // txtUser
            // 
            txtUser.Location = new Point(260, 139);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(392, 35);
            txtUser.TabIndex = 1;
            // 
            // btnStart
            // 
            btnStart.BackColor = SystemColors.ActiveCaption;
            btnStart.Font = new Font("Verdana", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStart.ForeColor = SystemColors.ActiveCaptionText;
            btnStart.Location = new Point(194, 307);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(362, 70);
            btnStart.TabIndex = 2;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnStart);
            Controls.Add(txtUser);
            Controls.Add(lblName);
            Name = "LoginForm";
            Text = "Form1";
            Click += btnStart_Click;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private TextBox txtUser;
        private Button btnStart;
    }
}
