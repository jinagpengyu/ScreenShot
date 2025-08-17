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
                    graphics.CopyFromScreen(1000, 900, 0, 0, bitmap.Size);
                }
                return bitmap;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error taking screenshot: {ex.Message}");
                return null;
            }
        }

        public Bitmap GetScreenShot(Rectangle region)
        {
            try
            {
                var bitmap = new Bitmap(region.Width, region.Height);
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.CopyFromScreen(region.X, region.Y, 0, 0, region.Size);
                }
                return bitmap;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error taking screenshot of region {region}: {ex.Message}");
                return null;
            }
        }

    }
}
