using System.ComponentModel.Design;
using Microsoft.Extensions.DependencyInjection;
using ScreenShot.ScreenShotService;
namespace ScreenShot
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            var services = new ServiceCollection();
            ServicesConfiguration(services);

            // Fix: Use the correct extension method for building the service provider
            var serviceProvider = services.BuildServiceProvider();

            Application.Run(serviceProvider.GetRequiredService<Form1>());
        }

        public static void ServicesConfiguration(IServiceCollection services)
        {
            services.AddSingleton<Form1>();
            services.AddTransient<PictureService>();
        }
    }
}