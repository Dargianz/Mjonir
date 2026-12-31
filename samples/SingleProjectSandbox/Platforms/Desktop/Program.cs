using System;
using Mjonir;

namespace SingleProjectSandbox;

internal static class Program
{
    [STAThread]
    static int Main(string[] args) =>
        BuildMjonirApp()
            .StartWithClassicDesktopLifetime(args);

    /// <summary>
    /// This method is needed for IDE previewer infrastructure
    /// </summary>
    public static AppBuilder BuildMjonirApp()
        => App.BuildMjonirApp().UsePlatformDetect();
}
