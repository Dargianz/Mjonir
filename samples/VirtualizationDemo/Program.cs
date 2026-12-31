using Mjonir;

namespace VirtualizationDemo;

class Program
{
    public static AppBuilder BuildMjonirApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
#if DEBUG
            .WithDeveloperTools()
#endif
            .LogToTrace();

    public static int Main(string[] args)
        => BuildMjonirApp().StartWithClassicDesktopLifetime(args);
}
