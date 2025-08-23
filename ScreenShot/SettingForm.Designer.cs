namespace ScreenShot
{
    partial class SettingForm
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
            AutoStartCheckBox = new CheckBox();
            SaveBtn = new Button();
            SuspendLayout();
            // 
            // AutoStartCheckBox
            // 
            AutoStartCheckBox.AutoSize = true;
            AutoStartCheckBox.Location = new Point(74, 83);
            AutoStartCheckBox.Name = "AutoStartCheckBox";
            AutoStartCheckBox.Size = new Size(126, 28);
            AutoStartCheckBox.TabIndex = 0;
            AutoStartCheckBox.Text = "开机自启动";
            AutoStartCheckBox.UseVisualStyleBackColor = true;
            // 
            // SaveBtn
            // 
            SaveBtn.Location = new Point(472, 385);
            SaveBtn.Name = "SaveBtn";
            SaveBtn.Size = new Size(112, 34);
            SaveBtn.TabIndex = 1;
            SaveBtn.Text = "应用";
            SaveBtn.UseVisualStyleBackColor = true;
            SaveBtn.Click += SaveBtn_Click;
            // 
            // SettingForm
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(SaveBtn);
            Controls.Add(AutoStartCheckBox);
            Name = "SettingForm";
            Text = "SettingForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox AutoStartCheckBox;
        private Button SaveBtn;
    }
}