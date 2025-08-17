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
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(GetScreenShotBtn);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button GetScreenShotBtn;
    }
}
