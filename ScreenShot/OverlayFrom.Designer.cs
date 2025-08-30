namespace ScreenShot
{
    partial class OverlayFrom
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
            ToolPanel = new Panel();
            CancelBtn = new Button();
            OkButton = new Button();
            ToolPanel.SuspendLayout();
            SuspendLayout();
            // 
            // ToolPanel
            // 
            ToolPanel.Controls.Add(CancelBtn);
            ToolPanel.Controls.Add(OkButton);
            ToolPanel.Location = new Point(235, 247);
            ToolPanel.Name = "ToolPanel";
            ToolPanel.Size = new Size(465, 66);
            ToolPanel.TabIndex = 0;
            // 
            // CancelBtn
            // 
            CancelBtn.BackColor = Color.White;
            CancelBtn.Location = new Point(336, 3);
            CancelBtn.Name = "CancelBtn";
            CancelBtn.Size = new Size(63, 63);
            CancelBtn.TabIndex = 1;
            CancelBtn.UseVisualStyleBackColor = false;
            CancelBtn.Click += CancelBtn_Click;
            // 
            // OkButton
            // 
            OkButton.Location = new Point(405, 3);
            OkButton.Name = "OkButton";
            OkButton.Size = new Size(57, 63);
            OkButton.TabIndex = 0;
            OkButton.UseVisualStyleBackColor = true;
            OkButton.Click += OkButton_Click;
            // 
            // OverlayFrom
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(ToolPanel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "OverlayFrom";
            Text = "OverlayFrom";
            WindowState = FormWindowState.Maximized;
            ToolPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel ToolPanel;
        private Button OkButton;
        private Button CancelBtn;
    }
}