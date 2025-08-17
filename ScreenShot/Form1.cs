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
            using(Bitmap bitmap = _pictureService.GetScreenShot())
            {
                Clipboard.SetImage(bitmap);
                MessageBox.Show("Screenshot taken and copied to clipboard.");
            }
        }
    }
}
