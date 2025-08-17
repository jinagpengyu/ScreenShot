using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScreenShot.ScreenShotService
{
    public class PictureService
    {
        public PictureService() { }

        public Bitmap GetScreenShot()
        {
            try
            {
                Console.WriteLine("Taking screenshot...");
                if (Screen.PrimaryScreen == null)
                {
                    throw new InvalidOperationException("No primary screen found.");
                }
                var bitmap = new Bitmap(Screen.PrimaryScreen.Bounds.Width, Screen.PrimaryScreen.Bounds.Height);

                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.CopyFromScreen(0, 0, 0, 0, bitmap.Size);
                }
                return bitmap;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error taking screenshot: {ex.Message}");
                return null;
            }
        }
    }
}
