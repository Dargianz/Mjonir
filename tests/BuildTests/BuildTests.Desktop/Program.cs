using System;
using Mjonir;

namespace BuildTests.Desktop;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
        => BuildMjonirApp().StartWithClassicDesktopLifetime(args);

    public static AppBuilder BuildMjonirApp()
    {
        var builder = AppBuilder.Configure<App>()
            .UseSkia()
            .LogToTrace();

        // We don't use Mjonir.Desktop with UsePlatformDetect() because Mjonir.Native is only built on macOS,
        // causing restore to fail for the exact package versions we're using in this solution.
        if (OperatingSystem.IsWindows())
            builder.UseWin32();
        else if (OperatingSystem.IsLinux())
            builder.UseX11();

        return builder;
    }
}
