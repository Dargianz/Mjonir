using Mjonir;
using Mjonir.Controls.ApplicationLifetimes;
using Mjonir.Markup.Xaml;

namespace BindingDemo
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

        public static int Main(string[] args)
            => BuildMjonirApp().StartWithClassicDesktopLifetime(args);

        public static AppBuilder BuildMjonirApp()
          => AppBuilder.Configure<App>()
                .UsePlatformDetect()
                .WithDataAnnotationsValidation()
#if DEBUG
                .WithDeveloperTools()
#endif
                .LogToTrace();
    }
}
