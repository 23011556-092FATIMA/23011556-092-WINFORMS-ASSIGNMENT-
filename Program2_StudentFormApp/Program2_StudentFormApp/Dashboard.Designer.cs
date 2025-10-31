namespace StudentManagementApp
{
    partial class Dashboard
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
            btnAddStudent = new Button();
            btnViewStudents = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(260, 71);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(249, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Student system by Fatima";
            // 
            // btnAddStudent
            // 
            btnAddStudent.Location = new Point(49, 169);
            btnAddStudent.Name = "btnAddStudent";
            btnAddStudent.Size = new Size(168, 47);
            btnAddStudent.TabIndex = 1;
            btnAddStudent.Text = "Add Student";
            btnAddStudent.UseVisualStyleBackColor = true;
            btnAddStudent.Click += btnAddStudent_Click;
            // 
            // btnViewStudents
            // 
            btnViewStudents.Location = new Point(296, 169);
            btnViewStudents.Name = "btnViewStudents";
            btnViewStudents.Size = new Size(160, 47);
            btnViewStudents.TabIndex = 3;
            btnViewStudents.Text = "View Students";
            btnViewStudents.UseMnemonic = false;
            btnViewStudents.UseVisualStyleBackColor = true;
            btnViewStudents.Click += btnViewStudents_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(574, 168);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(150, 48);
            btnExit.TabIndex = 5;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnExit);
            Controls.Add(btnViewStudents);
            Controls.Add(btnAddStudent);
            Controls.Add(lblTitle);
            Name = "Dashboard";
            Text = "Dashboard";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Button btnAddStudent;
        private Button btnViewStudents;
        private Button btnExit;
    }
}