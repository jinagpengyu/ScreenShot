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
        }

        private void GetScreenShotBtn_Click(object sender, EventArgs e)
        {
            Console.WriteLine("Taking screenshot...");
            var region = new Rectangle(100, 150, 400, 300);
            using (Bitmap bitmap = _pictureService.GetScreenShot(region))
            {
                Clipboard.SetImage(bitmap);
                MessageBox.Show("截图已经放入到了剪贴板中，可以直接复制到任何地方");
            }
        }
    }
}
