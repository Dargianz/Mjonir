using Mjonir;

namespace Generators.Sandbox;

internal static class Program
{
    public static void Main(string[] args) => BuildMjonirApp().StartWithClassicDesktopLifetime(args);

    private static AppBuilder BuildMjonirApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .LogToTrace();
}
