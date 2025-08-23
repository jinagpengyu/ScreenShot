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

        public OverlayFrom(Bitmap background)
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;// 无边框模式
            this.WindowState = FormWindowState.Maximized; // 最大化窗口
            this.TopLevel = true;
            this.DoubleBuffered = true;
            _backgroundBitmap = background ?? throw new ArgumentNullException(nameof(background));
            this.BackgroundImage = _backgroundBitmap;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            _startPoint = e.Location;
            //MessageBox.Show($"Mouse Down at: {_startPoint}");
        }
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

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _endPoint = e.Location;
            //MessageBox.Show($"Mouse Down at: {_startPoint}\nMouse Up at: {_endPoint}");
            this.DialogResult = DialogResult.OK;
            this.Close();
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
            if(_selectedRectangle.Width > 0 && _selectedRectangle.Height > 0)
            {
                e.Graphics.DrawImage(_backgroundBitmap, _selectedRectangle, _selectedRectangle, GraphicsUnit.Pixel);
            }
        }

    }
}
