namespace ScreenShot
{
    partial class Form1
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
            GetScreenShotBtn = new Button();
            GetScreenShotPlusButton = new Button();
            CurPictureBox = new PictureBox();
            label1 = new Label();
            SettingBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)CurPictureBox).BeginInit();
            SuspendLayout();
            // 
            // GetScreenShotBtn
            // 
            GetScreenShotBtn.Location = new Point(50, 51);
            GetScreenShotBtn.Name = "GetScreenShotBtn";
            GetScreenShotBtn.Size = new Size(145, 34);
            GetScreenShotBtn.TabIndex = 0;
            GetScreenShotBtn.Text = "获取屏幕截图";
            GetScreenShotBtn.UseVisualStyleBackColor = true;
            GetScreenShotBtn.Click += GetScreenShotBtn_Click;
            // 
            // GetScreenShotPlusButton
            // 
            GetScreenShotPlusButton.Location = new Point(50, 121);
            GetScreenShotPlusButton.Name = "GetScreenShotPlusButton";
            GetScreenShotPlusButton.Size = new Size(145, 38);
            GetScreenShotPlusButton.TabIndex = 1;
            GetScreenShotPlusButton.Text = "获取截图高级版";
            GetScreenShotPlusButton.UseVisualStyleBackColor = true;
            GetScreenShotPlusButton.Click += GetScreenShotPlusButton_Click;
            // 
            // CurPictureBox
            // 
            CurPictureBox.Location = new Point(221, 51);
            CurPictureBox.Name = "CurPictureBox";
            CurPictureBox.Size = new Size(550, 371);
            CurPictureBox.TabIndex = 2;
            CurPictureBox.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(221, 24);
            label1.Name = "label1";
            label1.Size = new Size(82, 24);
            label1.TabIndex = 3;
            label1.Text = "最新截图";
            // 
            // SettingBtn
            // 
            SettingBtn.Location = new Point(50, 388);
            SettingBtn.Name = "SettingBtn";
            SettingBtn.Size = new Size(142, 34);
            SettingBtn.TabIndex = 4;
            SettingBtn.Text = "设置";
            SettingBtn.UseVisualStyleBackColor = true;
            SettingBtn.Click += SettingBtn_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(SettingBtn);
            Controls.Add(label1);
            Controls.Add(CurPictureBox);
            Controls.Add(GetScreenShotPlusButton);
            Controls.Add(GetScreenShotBtn);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)CurPictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button GetScreenShotBtn;
        private Button GetScreenShotPlusButton;
        private PictureBox CurPictureBox;
        private Label label1;
        private Button SettingBtn;
    }
}
