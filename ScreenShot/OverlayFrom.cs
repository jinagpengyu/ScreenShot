using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ScreenShot
{
    public partial class OverlayFrom : Form
    {
        private Point _startPoint;
        private Point _endPoint;
        private Rectangle _selectedRectangle;
        private readonly Bitmap _backgroundBitmap;
        public Rectangle SelectedRectangle => _selectedRectangle;

        private bool EditStatus { get; set; } = false;
        public OverlayFrom(Bitmap background)
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;// 无边框模式
            this.WindowState = FormWindowState.Maximized; // 最大化窗口
            this.TopLevel = true;
            this.DoubleBuffered = true;
            _backgroundBitmap = background ?? throw new ArgumentNullException(nameof(background));
            this.BackgroundImage = _backgroundBitmap;

            #region ToolPanel 初始化设置
            ToolPanel.Visible = false; // 隐藏工具面板
            //ToolPanel.BackColor = Color.Transparent;

            CancelBtn.Image = Properties.Resources.icon_close;
            OkButton.Image = Properties.Resources.icon_check;
            #endregion
        }
        /// <summary>
        /// 按下鼠标左键，记录起始点
        /// </summary>
        /// <param name="e"></param>
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if(EditStatus) 
            {
                CancelBtn_Click(this, EventArgs.Empty);
            }
            _startPoint = e.Location;
            //MessageBox.Show($"Mouse Down at: {_startPoint}");
        }
        /// <summary>
        /// 持续按下鼠标左键，更新结束点并绘制选定区域
        /// </summary>
        /// <param name="e"></param>
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (e.Button == MouseButtons.Left)
            {
                _endPoint = e.Location;
                int x = Math.Min(_startPoint.X, _endPoint.X);
                int y = Math.Min(_startPoint.Y, _endPoint.Y);
                int width = Math.Abs(_startPoint.X - _endPoint.X);
                int height = Math.Abs(_startPoint.Y - _endPoint.Y);
                _selectedRectangle = new Rectangle(x, y, width, height);
                this.Invalidate(); // 触发OnPaint方法重绘窗口
            }
        }
        /// <summary>
        /// 松开鼠标左键，完成选定区域的绘制并显示工具面板
        /// </summary>
        /// <param name="e"></param>
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _endPoint = e.Location;
            if (!EditStatus && _selectedRectangle.Width > 0 && _selectedRectangle.Height > 0)
            {
                EditStatus = true;
                ToolPanel.Location = new Point(_selectedRectangle.Right - ToolPanel.Width, _selectedRectangle.Bottom);
                ToolPanel.Visible = true;
            }
        }
        /// <summary>
        /// 将选定的区域绘制到屏幕上，选定区域外部为半透明灰色
        /// </summary>
        /// <param name="e"></param>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (var brush = new SolidBrush(Color.FromArgb(128, Color.Gray)))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
            if (_selectedRectangle.Width > 0 && _selectedRectangle.Height > 0)
            {
                e.Graphics.DrawImage(_backgroundBitmap, _selectedRectangle, _selectedRectangle, GraphicsUnit.Pixel);
            }
        }
        private void OkButton_Click(object sender, EventArgs e)
        {
            EditStatus = false;
            this.DialogResult = DialogResult.OK;
            this.Close(); // 关闭窗口
        }
        private void CancelBtn_Click(object sender, EventArgs e)
        {
            EditStatus = false;
            ToolPanel.Visible = false;
            _selectedRectangle = Rectangle.Empty;
            this.Invalidate();
        }
    }
}
