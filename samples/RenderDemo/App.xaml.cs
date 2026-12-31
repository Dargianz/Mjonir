using Mjonir;
using Mjonir.Controls.ApplicationLifetimes;
using Mjonir.Markup.Xaml;

namespace RenderDemo
{
    public class App : Application
    {
        public override void Initialize()
        {
            MjonirXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
                desktop.MainWindow = new MainWindow();
            base.OnFrameworkInitializationCompleted();
        }

        // TODO: Make this work with GTK/Skia/Cairo depending on command-line args
        // again.
        static void Main(string[] args) 
            => BuildMjonirApp().StartWithClassicDesktopLifetime(args);

        // App configuration, used by the entry point and previewer
        static AppBuilder BuildMjonirApp()
           => AppBuilder.Configure<App>()
               .With(new Win32PlatformOptions
               {
                   OverlayPopups = true,
               })
                .UsePlatformDetect()
#if DEBUG
               .WithDeveloperTools()
#endif
                .LogToTrace();
    }
}
