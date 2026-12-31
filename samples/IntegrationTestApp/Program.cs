using System;
using Mjonir;
using IntegrationTestApp.Embedding;

namespace IntegrationTestApp
{
    class Program
    {
        public static bool OverlayPopups { get; private set; }

        // Initialization code. Don't use any Mjonir, third-party APIs or any
        // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
        // yet and stuff might break.
        public static void Main(string[] args)
        {
            OverlayPopups = args.Contains("--overlayPopups");
            
            BuildMjonirApp()
                .With(new Win32PlatformOptions
                {
                    OverlayPopups = OverlayPopups,
                })
                .With(new MjonirNativePlatformOptions
                {
                    OverlayPopups = OverlayPopups,
                })
                .StartWithClassicDesktopLifetime(args);
        }

        // Mjonir configuration, don't remove; also used by visual designer.
        public static AppBuilder BuildMjonirApp()
            => AppBuilder.Configure<App>()
                .UsePlatformDetect()
#if DEBUG
                .WithDeveloperTools()
#endif
                .AfterSetup(builder =>
                {
                    NativeTextBox.Factory = 
                        OperatingSystem.IsWindows() ? new Win32TextBoxFactory() :
                        OperatingSystem.IsMacOS() ? new MacOSTextBoxFactory() :
                        null;
                })
                .LogToTrace();
    }
}
