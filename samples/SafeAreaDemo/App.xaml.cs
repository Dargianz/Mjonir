using Mjonir;
using Mjonir.Controls.ApplicationLifetimes;
using Mjonir.Markup.Xaml;
using SafeAreaDemo.ViewModels;
using SafeAreaDemo.Views;

namespace SafeAreaDemo
{
    public partial class App : Application
    {
        public override void Initialize()
        {
            MjonirXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.MainWindow = new MainWindow();
            }
            else if (ApplicationLifetime is IActivityApplicationLifetime singleViewFactoryApplicationLifetime)
            {
                singleViewFactoryApplicationLifetime.MainViewFactory = () => new MainView();
            }
            else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
            {
                singleViewPlatform.MainView = new MainView();
            }

            base.OnFrameworkInitializationCompleted();
        }
    }
}
