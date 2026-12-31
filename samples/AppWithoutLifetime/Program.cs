using Mjonir;
using Mjonir.Controls;
using System;

namespace AppWithoutLifetime;

class Program
{
    // Initialization code. Don't use any Mjonir, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        BuildMjonirApp().Start(AppMain, args);
    }

    private static void AppMain(Application app, string[] args)
    {
        app.Run(new MainWindow());
    }

    // Mjonir configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildMjonirApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
#if DEBUG
            .WithDeveloperTools()
#endif
            .LogToTrace();
}
