namespace QuizApplication
{
    partial class QuizForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox grpQ1;
        private System.Windows.Forms.Label lblQ1;
        private System.Windows.Forms.RadioButton rbtnQ1_3;
        private System.Windows.Forms.RadioButton rbtnQ1_4;
        private System.Windows.Forms.RadioButton rbtnQ1_5;
        private System.Windows.Forms.RadioButton rbtnQ1_6;

        private System.Windows.Forms.GroupBox grpQ2;
        private System.Windows.Forms.Label lblQ2;
        private System.Windows.Forms.RadioButton rbtnQ2_London;
        private System.Windows.Forms.RadioButton rbtnQ2_Berlin;
        private System.Windows.Forms.RadioButton rbtnQ2_Paris;
        private System.Windows.Forms.RadioButton rbtnQ2_Rome;

        private System.Windows.Forms.GroupBox grpQ3;
        private System.Windows.Forms.Label lblQ3;
        private System.Windows.Forms.RadioButton rbtnQ3_Red;
        private System.Windows.Forms.RadioButton rbtnQ3_Blue;
        private System.Windows.Forms.RadioButton rbtnQ3_Green;
        private System.Windows.Forms.RadioButton rbtnQ3_Yellow;

        private System.Windows.Forms.GroupBox grpQ4;
        private System.Windows.Forms.Label lblQ4;
        private System.Windows.Forms.RadioButton rbtnQ4_2;
        private System.Windows.Forms.RadioButton rbtnQ4_5;
        private System.Windows.Forms.RadioButton rbtnQ4_8;
        private System.Windows.Forms.RadioButton rbtnQ4_10;

        private System.Windows.Forms.GroupBox grpQ5;
        private System.Windows.Forms.Label lblQ5;
        private System.Windows.Forms.RadioButton rbtnQ5_Warm;
        private System.Windows.Forms.RadioButton rbtnQ5_Cold;
        private System.Windows.Forms.RadioButton rbtnQ5_Hot;
        private System.Windows.Forms.RadioButton rbtnQ5_Lukewarm;

        private System.Windows.Forms.Button btnSubmit;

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

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // instantiate controls
            this.grpQ1 = new System.Windows.Forms.GroupBox();
            this.lblQ1 = new System.Windows.Forms.Label();
            this.rbtnQ1_3 = new System.Windows.Forms.RadioButton();
            this.rbtnQ1_4 = new System.Windows.Forms.RadioButton();
            this.rbtnQ1_5 = new System.Windows.Forms.RadioButton();
            this.rbtnQ1_6 = new System.Windows.Forms.RadioButton();

            this.grpQ2 = new System.Windows.Forms.GroupBox();
            this.lblQ2 = new System.Windows.Forms.Label();
            this.rbtnQ2_London = new System.Windows.Forms.RadioButton();
            this.rbtnQ2_Berlin = new System.Windows.Forms.RadioButton();
            this.rbtnQ2_Paris = new System.Windows.Forms.RadioButton();
            this.rbtnQ2_Rome = new System.Windows.Forms.RadioButton();

            this.grpQ3 = new System.Windows.Forms.GroupBox();
            this.lblQ3 = new System.Windows.Forms.Label();
            this.rbtnQ3_Red = new System.Windows.Forms.RadioButton();
            this.rbtnQ3_Blue = new System.Windows.Forms.RadioButton();
            this.rbtnQ3_Green = new System.Windows.Forms.RadioButton();
            this.rbtnQ3_Yellow = new System.Windows.Forms.RadioButton();

            this.grpQ4 = new System.Windows.Forms.GroupBox();
            this.lblQ4 = new System.Windows.Forms.Label();
            this.rbtnQ4_2 = new System.Windows.Forms.RadioButton();
            this.rbtnQ4_5 = new System.Windows.Forms.RadioButton();
            this.rbtnQ4_8 = new System.Windows.Forms.RadioButton();
            this.rbtnQ4_10 = new System.Windows.Forms.RadioButton();

            this.grpQ5 = new System.Windows.Forms.GroupBox();
            this.lblQ5 = new System.Windows.Forms.Label();
            this.rbtnQ5_Warm = new System.Windows.Forms.RadioButton();
            this.rbtnQ5_Cold = new System.Windows.Forms.RadioButton();
            this.rbtnQ5_Hot = new System.Windows.Forms.RadioButton();
            this.rbtnQ5_Lukewarm = new System.Windows.Forms.RadioButton();

            this.btnSubmit = new System.Windows.Forms.Button();

            // Begin layout suspension
            this.grpQ1.SuspendLayout();
            this.grpQ2.SuspendLayout();
            this.grpQ3.SuspendLayout();
            this.grpQ4.SuspendLayout();
            this.grpQ5.SuspendLayout();
            this.SuspendLayout();

            // 
            // grpQ1
            // 
            this.grpQ1.Controls.Add(this.lblQ1);
            this.grpQ1.Controls.Add(this.rbtnQ1_3);
            this.grpQ1.Controls.Add(this.rbtnQ1_4);
            this.grpQ1.Controls.Add(this.rbtnQ1_5);
            this.grpQ1.Controls.Add(this.rbtnQ1_6);
            this.grpQ1.Location = new System.Drawing.Point(20, 12);
            this.grpQ1.Name = "grpQ1";
            this.grpQ1.Size = new System.Drawing.Size(520, 70);
            this.grpQ1.TabIndex = 0;
            this.grpQ1.TabStop = false;
            this.grpQ1.Text = "Question 1";

            // lblQ1
            this.lblQ1.AutoSize = true;
            this.lblQ1.Location = new System.Drawing.Point(10, 20);
            this.lblQ1.Name = "lblQ1";
            this.lblQ1.Size = new System.Drawing.Size(92, 13);
            this.lblQ1.Text = "1. What is 2 + 2?";

            // rbtnQ1_3
            this.rbtnQ1_3.AutoSize = true;
            this.rbtnQ1_3.Location = new System.Drawing.Point(20, 40);
            this.rbtnQ1_3.Name = "rbtnQ1_3";
            this.rbtnQ1_3.Size = new System.Drawing.Size(31, 17);
            this.rbtnQ1_3.TabIndex = 1;
            this.rbtnQ1_3.TabStop = true;
            this.rbtnQ1_3.Text = "3";
            this.rbtnQ1_3.UseVisualStyleBackColor = true;

            // rbtnQ1_4
            this.rbtnQ1_4.AutoSize = true;
            this.rbtnQ1_4.Location = new System.Drawing.Point(80, 40);
            this.rbtnQ1_4.Name = "rbtnQ1_4";
            this.rbtnQ1_4.Size = new System.Drawing.Size(31, 17);
            this.rbtnQ1_4.TabIndex = 2;
            this.rbtnQ1_4.TabStop = true;
            this.rbtnQ1_4.Text = "4";
            this.rbtnQ1_4.UseVisualStyleBackColor = true;

            // rbtnQ1_5
            this.rbtnQ1_5.AutoSize = true;
            this.rbtnQ1_5.Location = new System.Drawing.Point(140, 40);
            this.rbtnQ1_5.Name = "rbtnQ1_5";
            this.rbtnQ1_5.Size = new System.Drawing.Size(31, 17);
            this.rbtnQ1_5.TabIndex = 3;
            this.rbtnQ1_5.TabStop = true;
            this.rbtnQ1_5.Text = "5";
            this.rbtnQ1_5.UseVisualStyleBackColor = true;

            // rbtnQ1_6
            this.rbtnQ1_6.AutoSize = true;
            this.rbtnQ1_6.Location = new System.Drawing.Point(200, 40);
            this.rbtnQ1_6.Name = "rbtnQ1_6";
            this.rbtnQ1_6.Size = new System.Drawing.Size(31, 17);
            this.rbtnQ1_6.TabIndex = 4;
            this.rbtnQ1_6.TabStop = true;
            this.rbtnQ1_6.Text = "6";
            this.rbtnQ1_6.UseVisualStyleBackColor = true;

            // 
            // grpQ2
            // 
            this.grpQ2.Controls.Add(this.lblQ2);
            this.grpQ2.Controls.Add(this.rbtnQ2_London);
            this.grpQ2.Controls.Add(this.rbtnQ2_Berlin);
            this.grpQ2.Controls.Add(this.rbtnQ2_Paris);
            this.grpQ2.Controls.Add(this.rbtnQ2_Rome);
            this.grpQ2.Location = new System.Drawing.Point(20, 92);
            this.grpQ2.Name = "grpQ2";
            this.grpQ2.Size = new System.Drawing.Size(520, 70);
            this.grpQ2.TabIndex = 5;
            this.grpQ2.TabStop = false;
            this.grpQ2.Text = "Question 2";

            this.lblQ2.AutoSize = true;
            this.lblQ2.Location = new System.Drawing.Point(10, 20);
            this.lblQ2.Name = "lblQ2";
            this.lblQ2.Size = new System.Drawing.Size(180, 13);
            this.lblQ2.Text = "2. What is the capital of France?";

            this.rbtnQ2_London.AutoSize = true;
            this.rbtnQ2_London.Location = new System.Drawing.Point(20, 40);
            this.rbtnQ2_London.Name = "rbtnQ2_London";
            this.rbtnQ2_London.Size = new System.Drawing.Size(60, 17);
            this.rbtnQ2_London.TabIndex = 6;
            this.rbtnQ2_London.TabStop = true;
            this.rbtnQ2_London.Text = "London";
            this.rbtnQ2_London.UseVisualStyleBackColor = true;

            this.rbtnQ2_Berlin.AutoSize = true;
            this.rbtnQ2_Berlin.Location = new System.Drawing.Point(100, 40);
            this.rbtnQ2_Berlin.Name = "rbtnQ2_Berlin";
            this.rbtnQ2_Berlin.Size = new System.Drawing.Size(52, 17);
            this.rbtnQ2_Berlin.TabIndex = 7;
            this.rbtnQ2_Berlin.TabStop = true;
            this.rbtnQ2_Berlin.Text = "Berlin";
            this.rbtnQ2_Berlin.UseVisualStyleBackColor = true;

            this.rbtnQ2_Paris.AutoSize = true;
            this.rbtnQ2_Paris.Location = new System.Drawing.Point(170, 40);
            this.rbtnQ2_Paris.Name = "rbtnQ2_Paris";
            this.rbtnQ2_Paris.Size = new System.Drawing.Size(48, 17);
            this.rbtnQ2_Paris.TabIndex = 8;
            this.rbtnQ2_Paris.TabStop = true;
            this.rbtnQ2_Paris.Text = "Paris";
            this.rbtnQ2_Paris.UseVisualStyleBackColor = true;

            this.rbtnQ2_Rome.AutoSize = true;
            this.rbtnQ2_Rome.Location = new System.Drawing.Point(240, 40);
            this.rbtnQ2_Rome.Name = "rbtnQ2_Rome";
            this.rbtnQ2_Rome.Size = new System.Drawing.Size(54, 17);
            this.rbtnQ2_Rome.TabIndex = 9;
            this.rbtnQ2_Rome.TabStop = true;
            this.rbtnQ2_Rome.Text = "Rome";
            this.rbtnQ2_Rome.UseVisualStyleBackColor = true;

            // 
            // grpQ3
            // 
            this.grpQ3.Controls.Add(this.lblQ3);
            this.grpQ3.Controls.Add(this.rbtnQ3_Red);
            this.grpQ3.Controls.Add(this.rbtnQ3_Blue);
            this.grpQ3.Controls.Add(this.rbtnQ3_Green);
            this.grpQ3.Controls.Add(this.rbtnQ3_Yellow);
            this.grpQ3.Location = new System.Drawing.Point(20, 172);
            this.grpQ3.Name = "grpQ3";
            this.grpQ3.Size = new System.Drawing.Size(520, 70);
            this.grpQ3.TabIndex = 10;
            this.grpQ3.TabStop = false;
            this.grpQ3.Text = "Question 3";

            this.lblQ3.AutoSize = true;
            this.lblQ3.Location = new System.Drawing.Point(10, 20);
            this.lblQ3.Name = "lblQ3";
            this.lblQ3.Size = new System.Drawing.Size(120, 13);
            this.lblQ3.Text = "3. What color is the sky?";

            this.rbtnQ3_Red.AutoSize = true;
            this.rbtnQ3_Red.Location = new System.Drawing.Point(20, 40);
            this.rbtnQ3_Red.Name = "rbtnQ3_Red";
            this.rbtnQ3_Red.Size = new System.Drawing.Size(45, 17);
            this.rbtnQ3_Red.TabIndex = 11;
            this.rbtnQ3_Red.TabStop = true;
            this.rbtnQ3_Red.Text = "Red";
            this.rbtnQ3_Red.UseVisualStyleBackColor = true;

            this.rbtnQ3_Blue.AutoSize = true;
            this.rbtnQ3_Blue.Location = new System.Drawing.Point(90, 40);
            this.rbtnQ3_Blue.Name = "rbtnQ3_Blue";
            this.rbtnQ3_Blue.Size = new System.Drawing.Size(49, 17);
            this.rbtnQ3_Blue.TabIndex = 12;
            this.rbtnQ3_Blue.TabStop = true;
            this.rbtnQ3_Blue.Text = "Blue";
            this.rbtnQ3_Blue.UseVisualStyleBackColor = true;

            this.rbtnQ3_Green.AutoSize = true;
            this.rbtnQ3_Green.Location = new System.Drawing.Point(160, 40);
            this.rbtnQ3_Green.Name = "rbtnQ3_Green";
            this.rbtnQ3_Green.Size = new System.Drawing.Size(55, 17);
            this.rbtnQ3_Green.TabIndex = 13;
            this.rbtnQ3_Green.TabStop = true;
            this.rbtnQ3_Green.Text = "Green";
            this.rbtnQ3_Green.UseVisualStyleBackColor = true;

            this.rbtnQ3_Yellow.AutoSize = true;
            this.rbtnQ3_Yellow.Location = new System.Drawing.Point(230, 40);
            this.rbtnQ3_Yellow.Name = "rbtnQ3_Yellow";
            this.rbtnQ3_Yellow.Size = new System.Drawing.Size(58, 17);
            this.rbtnQ3_Yellow.TabIndex = 14;
            this.rbtnQ3_Yellow.TabStop = true;
            this.rbtnQ3_Yellow.Text = "Yellow";
            this.rbtnQ3_Yellow.UseVisualStyleBackColor = true;

            // 
            // grpQ4
            // 
            this.grpQ4.Controls.Add(this.lblQ4);
            this.grpQ4.Controls.Add(this.rbtnQ4_2);
            this.grpQ4.Controls.Add(this.rbtnQ4_5);
            this.grpQ4.Controls.Add(this.rbtnQ4_8);
            this.grpQ4.Controls.Add(this.rbtnQ4_10);
            this.grpQ4.Location = new System.Drawing.Point(20, 252);
            this.grpQ4.Name = "grpQ4";
            this.grpQ4.Size = new System.Drawing.Size(520, 70);
            this.grpQ4.TabIndex = 15;
            this.grpQ4.TabStop = false;
            this.grpQ4.Text = "Question 4";

            this.lblQ4.AutoSize = true;
            this.lblQ4.Location = new System.Drawing.Point(10, 20);
            this.lblQ4.Name = "lblQ4";
            this.lblQ4.Size = new System.Drawing.Size(92, 13);
            this.lblQ4.Text = "4. What is 10 / 2?";

            this.rbtnQ4_2.AutoSize = true;
            this.rbtnQ4_2.Location = new System.Drawing.Point(20, 40);
            this.rbtnQ4_2.Name = "rbtnQ4_2";
            this.rbtnQ4_2.Size = new System.Drawing.Size(31, 17);
            this.rbtnQ4_2.TabIndex = 16;
            this.rbtnQ4_2.TabStop = true;
            this.rbtnQ4_2.Text = "2";
            this.rbtnQ4_2.UseVisualStyleBackColor = true;

            this.rbtnQ4_5.AutoSize = true;
            this.rbtnQ4_5.Location = new System.Drawing.Point(80, 40);
            this.rbtnQ4_5.Name = "rbtnQ4_5";
            this.rbtnQ4_5.Size = new System.Drawing.Size(31, 17);
            this.rbtnQ4_5.TabIndex = 17;
            this.rbtnQ4_5.TabStop = true;
            this.rbtnQ4_5.Text = "5";
            this.rbtnQ4_5.UseVisualStyleBackColor = true;

            this.rbtnQ4_8.AutoSize = true;
            this.rbtnQ4_8.Location = new System.Drawing.Point(140, 40);
            this.rbtnQ4_8.Name = "rbtnQ4_8";
            this.rbtnQ4_8.Size = new System.Drawing.Size(31, 17);
            this.rbtnQ4_8.TabIndex = 18;
            this.rbtnQ4_8.TabStop = true;
            this.rbtnQ4_8.Text = "8";
            this.rbtnQ4_8.UseVisualStyleBackColor = true;

            this.rbtnQ4_10.AutoSize = true;
            this.rbtnQ4_10.Location = new System.Drawing.Point(200, 40);
            this.rbtnQ4_10.Name = "rbtnQ4_10";
            this.rbtnQ4_10.Size = new System.Drawing.Size(39, 17);
            this.rbtnQ4_10.TabIndex = 19;
            this.rbtnQ4_10.TabStop = true;
            this.rbtnQ4_10.Text = "10";
            this.rbtnQ4_10.UseVisualStyleBackColor = true;

            // 
            // grpQ5
            // 
            this.grpQ5.Controls.Add(this.lblQ5);
            this.grpQ5.Controls.Add(this.rbtnQ5_Warm);
            this.grpQ5.Controls.Add(this.rbtnQ5_Cold);
            this.grpQ5.Controls.Add(this.rbtnQ5_Hot);
            this.grpQ5.Controls.Add(this.rbtnQ5_Lukewarm);
            this.grpQ5.Location = new System.Drawing.Point(20, 332);
            this.grpQ5.Name = "grpQ5";
            this.grpQ5.Size = new System.Drawing.Size(520, 70);
            this.grpQ5.TabIndex = 20;
            this.grpQ5.TabStop = false;
            this.grpQ5.Text = "Question 5";

            this.lblQ5.AutoSize = true;
            this.lblQ5.Location = new System.Drawing.Point(10, 20);
            this.lblQ5.Name = "lblQ5";
            this.lblQ5.Size = new System.Drawing.Size(150, 13);
            this.lblQ5.Text = "5. What is the opposite of hot?";

            this.rbtnQ5_Warm.AutoSize = true;
            this.rbtnQ5_Warm.Location = new System.Drawing.Point(20, 40);
            this.rbtnQ5_Warm.Name = "rbtnQ5_Warm";
            this.rbtnQ5_Warm.Size = new System.Drawing.Size(55, 17);
            this.rbtnQ5_Warm.TabIndex = 21;
            this.rbtnQ5_Warm.TabStop = true;
            this.rbtnQ5_Warm.Text = "Warm";
            this.rbtnQ5_Warm.UseVisualStyleBackColor = true;

            this.rbtnQ5_Cold.AutoSize = true;
            this.rbtnQ5_Cold.Location = new System.Drawing.Point(90, 40);
            this.rbtnQ5_Cold.Name = "rbtnQ5_Cold";
            this.rbtnQ5_Cold.Size = new System.Drawing.Size(48, 17);
            this.rbtnQ5_Cold.TabIndex = 22;
            this.rbtnQ5_Cold.TabStop = true;
            this.rbtnQ5_Cold.Text = "Cold";
            this.rbtnQ5_Cold.UseVisualStyleBackColor = true;

            this.rbtnQ5_Hot.AutoSize = true;
            this.rbtnQ5_Hot.Location = new System.Drawing.Point(160, 40);
            this.rbtnQ5_Hot.Name = "rbtnQ5_Hot";
            this.rbtnQ5_Hot.Size = new System.Drawing.Size(43, 17);
            this.rbtnQ5_Hot.TabIndex = 23;
            this.rbtnQ5_Hot.TabStop = true;
            this.rbtnQ5_Hot.Text = "Hot";
            this.rbtnQ5_Hot.UseVisualStyleBackColor = true;

            this.rbtnQ5_Lukewarm.AutoSize = true;
            this.rbtnQ5_Lukewarm.Location = new System.Drawing.Point(220, 40);
            this.rbtnQ5_Lukewarm.Name = "rbtnQ5_Lukewarm";
            this.rbtnQ5_Lukewarm.Size = new System.Drawing.Size(78, 17);
            this.rbtnQ5_Lukewarm.TabIndex = 24;
            this.rbtnQ5_Lukewarm.TabStop = true;
            this.rbtnQ5_Lukewarm.Text = "Lukewarm";
            this.rbtnQ5_Lukewarm.UseVisualStyleBackColor = true;

            // 
            // btnSubmit
            // 
            this.btnSubmit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSubmit.Location = new System.Drawing.Point(200, 420);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(160, 40);
            this.btnSubmit.TabIndex = 25;
            this.btnSubmit.Text = "Submit Quiz";
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);

            // 
            // QuizForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 480);
            this.Controls.Add(this.grpQ1);
            this.Controls.Add(this.grpQ2);
            this.Controls.Add(this.grpQ3);
            this.Controls.Add(this.grpQ4);
            this.Controls.Add(this.grpQ5);
            this.Controls.Add(this.btnSubmit);
            this.Name = "QuizForm";
            this.Text = "QuizForm";

            // resume layout
            this.grpQ1.ResumeLayout(false);
            this.grpQ1.PerformLayout();
            this.grpQ2.ResumeLayout(false);
            this.grpQ2.PerformLayout();
            this.grpQ3.ResumeLayout(false);
            this.grpQ3.PerformLayout();
            this.grpQ4.ResumeLayout(false);
            this.grpQ4.PerformLayout();
            this.grpQ5.ResumeLayout(false);
            this.grpQ5.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion
    }
}

