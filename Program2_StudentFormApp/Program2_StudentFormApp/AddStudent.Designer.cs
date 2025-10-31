namespace StudentManagementApp
{
    partial class AddStudent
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
            lblName = new Label();
            lblAge = new Label();
            lblClass = new Label();
            txtName = new TextBox();
            txtAge = new TextBox();
            txtClass = new TextBox();
            btnSave = new Button();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(78, 59);
            lblName.Name = "lblName";
            lblName.Size = new Size(69, 30);
            lblName.TabIndex = 0;
            lblName.Text = "Name";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point(326, 59);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(50, 30);
            lblAge.TabIndex = 2;
            lblAge.Text = "Age";
            // 
            // lblClass
            // 
            lblClass.AutoSize = true;
            lblClass.Location = new Point(580, 70);
            lblClass.Name = "lblClass";
            lblClass.Size = new Size(60, 30);
            lblClass.TabIndex = 4;
            lblClass.Text = "Class";
            // 
            // txtName
            // 
            txtName.Location = new Point(56, 133);
            txtName.Name = "txtName";
            txtName.Size = new Size(150, 35);
            txtName.TabIndex = 5;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(295, 143);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(150, 35);
            txtAge.TabIndex = 6;
            // 
            // txtClass
            // 
            txtClass.Location = new Point(527, 143);
            txtClass.Name = "txtClass";
            txtClass.Size = new Size(150, 35);
            txtClass.TabIndex = 7;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(242, 258);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(282, 69);
            btnSave.TabIndex = 8;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // AddStudent
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSave);
            Controls.Add(txtClass);
            Controls.Add(txtAge);
            Controls.Add(txtName);
            Controls.Add(lblClass);
            Controls.Add(lblAge);
            Controls.Add(lblName);
            Name = "AddStudent";
            Text = "AddStudent";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private Label lblAge;
        private Label lblClass;
        private TextBox txtName;
        private TextBox txtAge;
        private TextBox txtClass;
        private Button btnSave;
    }
}