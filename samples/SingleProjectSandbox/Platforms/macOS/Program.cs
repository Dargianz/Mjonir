using Mjonir;

namespace SingleProjectSandbox;

internal static class Program
{
    internal static int Main(string[] args) =>
        App.BuildMjonirApp()
            .UseMjonirNative()
            .UseSkia()
            .StartWithClassicDesktopLifetime(args);
}

