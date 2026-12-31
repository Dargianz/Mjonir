using Mjonir.Controls.ApplicationLifetimes;
using Mjonir.Markup.Xaml;

namespace Mjonir.DesignerSupport.TestApp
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
    }
}
