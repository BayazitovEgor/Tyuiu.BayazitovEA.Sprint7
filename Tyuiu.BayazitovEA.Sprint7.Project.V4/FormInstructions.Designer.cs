namespace Tyuiu.BayazitovEA.Sprint7.Project.V4
{
    partial class FormInstructions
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
            pictureBox_BEA = new PictureBox();
            label_BEA = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox_BEA).BeginInit();
            SuspendLayout();
            // 
            // pictureBox_BEA
            // 
            pictureBox_BEA.Image = Properties.Resources.Снимок_экрана_2025_12_17_224637;
            pictureBox_BEA.Location = new Point(390, 32);
            pictureBox_BEA.Name = "pictureBox_BEA";
            pictureBox_BEA.Size = new Size(223, 192);
            pictureBox_BEA.TabIndex = 3;
            pictureBox_BEA.TabStop = false;
            // 
            // label_BEA
            // 
            label_BEA.AutoSize = true;
            label_BEA.Font = new Font("Segoe UI", 14F);
            label_BEA.Location = new Point(12, 81);
            label_BEA.Name = "label_BEA";
            label_BEA.Size = new Size(372, 100);
            label_BEA.TabIndex = 4;
            label_BEA.Text = "Создатель-Баязитов Егор Александрович\r\nИмя файла-Tyuiu.BayazitovEA.Sprint7\r\nГруппа ПИНб-25-1\r\nИмя на GitHab-Tyuiu.BayazitovEA.Sprint7\r\n";
            // 
            // FormInstructions
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(633, 258);
            Controls.Add(label_BEA);
            Controls.Add(pictureBox_BEA);
            MaximumSize = new Size(649, 297);
            MinimumSize = new Size(649, 297);
            Name = "FormInstructions";
            Text = "О программе - Баязитов Е.А.";
            Load += FormInstructions_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox_BEA).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private PictureBox pictureBox_BEA;
        private Label label_BEA;
    }
}