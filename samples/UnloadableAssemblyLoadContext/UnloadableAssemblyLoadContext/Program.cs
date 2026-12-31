using System;
using Mjonir;

namespace UnloadableAssemblyLoadContext;

class Program
{
    // Initialization code. Don't use any Mjonir, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args) => BuildMjonirApp()
       .StartWithClassicDesktopLifetime(args);

    // Mjonir configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildMjonirApp()
        => AppBuilder.Configure<App>()
                     .UsePlatformDetect()
                     .WithInterFont()
                     .LogToTrace();
}
