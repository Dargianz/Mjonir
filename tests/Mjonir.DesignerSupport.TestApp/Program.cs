namespace Mjonir.DesignerSupport.TestApp
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        public static int Main(string[] args)
            => BuildMjonirApp().StartWithClassicDesktopLifetime(args);

        public static AppBuilder BuildMjonirApp()
          => AppBuilder.Configure<App>().UsePlatformDetect();
    }
}
