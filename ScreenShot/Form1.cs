using ScreenShot.ScreenShotService;

namespace ScreenShot
{
    public partial class Form1 : Form
    {
        private PictureService _pictureService;
        public Form1(PictureService pictureService)
        {
            _pictureService = pictureService;
            InitializeComponent();
            this.Text = "快截图";
            this.GetScreenShotBtn.Enabled = false;
        }

        private void GetScreenShotBtn_Click(object sender, EventArgs e)
        {
            Console.WriteLine("Taking screenshot...");
            var region = new Rectangle(100, 150, 400, 300);
            using (Bitmap bitmap = _pictureService.GetScreenShot(region))
            {
                if (bitmap == null)
                {
                    MessageBox.Show("截图失败");
                    return;
                }
                Clipboard.SetImage(bitmap);
                MessageBox.Show("截图已经放入到了剪贴板中，可以直接复制到任何地方");
            }
        }
        private void GetScreenShotPlusButton_Click(Object sender, EventArgs e)
        {
            this.Hide();
            Thread.Sleep(259); // 确保窗口隐藏后再进行截图
            using (var fullScreenBitmap = _pictureService.GetScreenShot())
            {
                using (var overlayForm = new OverlayFrom(fullScreenBitmap))
                {
                    if (overlayForm.ShowDialog() == DialogResult.OK)
                    {
                        Thread.Sleep(259); // 确保对话框关闭后再进行截图
                        var selectedRegion = overlayForm.SelectedRectangle;
                        using(var copyBitmap = _pictureService.GetScreenShot(selectedRegion))
                        {
                            if (copyBitmap == null)
                            {
                                MessageBox.Show("截图失败");
                                return;
                            }
                            Clipboard.SetImage(copyBitmap);
                            this.CurPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                            this.CurPictureBox.Image = new Bitmap(copyBitmap);
                            MessageBox.Show("截图已经放入到了剪贴板中，可以直接复制到任何地方");
                        }
                    }
                }
            }
            this.Show();
        }
    }
}
