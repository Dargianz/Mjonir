using System;
using ControlCatalog;
using Mjonir;
using Mjonir.Win32.Interoperability;

namespace WindowsInteropTest
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            System.Windows.Forms.Application.EnableVisualStyles();
            System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);
            System.Windows.Forms.Application.AddMessageFilter(new WinFormsMjonirMessageFilter());
            AppBuilder.Configure<App>()
                .UseWin32()
                .UseSkia()
                .UseHarfBuzz()
                .SetupWithoutStarting();
            System.Windows.Forms.Application.Run(new EmbedToWinFormsDemo());
        }
    }
}
