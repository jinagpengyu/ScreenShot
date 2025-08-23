using ScreenShot.ScreenShotService;
using System.Runtime.InteropServices;
namespace ScreenShot
{
    public partial class Form1 : Form
    {
        private PictureService _pictureService;

        // 1. 定义热键处理所需的 Windows API 函数和常量
        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        // 定义修饰键常量
        private const uint MOD_CONTROL = 0x0002; // Windows API 中的Ctrl键
        private const uint MOD_ALT = 0x0001; // Alt键
        private const uint VK_A = 0x41; // A键
        private const uint VK_E = 0x45; // E键
        // 定义热键消息ID
        private const int WM_HOTKEY = 0x0312;
        // 定义我们热键的唯一ID
        private const int HOTKEY_ID = 1;

        public Form1(PictureService pictureService)
        {
            _pictureService = pictureService;
            InitializeComponent();
            this.Text = "快截图";
            this.GetScreenShotBtn.Enabled = false;

            if (!RegisterHotKey(this.Handle, HOTKEY_ID, MOD_CONTROL | MOD_ALT, VK_E))
            {
                MessageBox.Show("注册热键失败，请检查权限或其他应用是否占用该热键。");
            }
        }
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == HOTKEY_ID)
            {
                // 热键被按下，执行截图操作
                GetScreenShotPlusButton_Click(this, EventArgs.Empty);
            }
            base.WndProc(ref m);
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
                        using (var copyBitmap = _pictureService.GetScreenShot(selectedRegion))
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

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            UnregisterHotKey(this.Handle, HOTKEY_ID);
            base.OnFormClosing(e);
        }

        private void SettingBtn_Click(object sender, EventArgs e)
        {
            var settingForm = new SettingForm();
            settingForm.ShowDialog();
        }
    }
}
