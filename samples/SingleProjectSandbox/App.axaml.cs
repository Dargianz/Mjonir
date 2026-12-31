using Mjonir;
using Mjonir.Controls.ApplicationLifetimes;
using Mjonir.Markup.Xaml;

namespace SingleProjectSandbox;

public class App : Application
{
    public static AppBuilder BuildMjonirApp()
        => AppBuilder.Configure<App>()
            .LogToTrace();

    public override void Initialize()
    {
        MjonirXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktopLifetime)
        {
            desktopLifetime.MainWindow = new MainWindow();
        }
        else if (ApplicationLifetime is IActivityApplicationLifetime singleViewFactoryApplicationLifetime)
        {
            singleViewFactoryApplicationLifetime.MainViewFactory = () => new MainView();
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewLifetime)
        {
            singleViewLifetime.MainView = new MainView();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
