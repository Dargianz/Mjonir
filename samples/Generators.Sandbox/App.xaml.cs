using Mjonir;
using Mjonir.Markup.Xaml;
using Generators.Sandbox.ViewModels;

namespace Generators.Sandbox;

public class App : Application
{
    public override void Initialize() => MjonirXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        var view = new Views.SignUpView
        {
            DataContext = new SignUpViewModel()
        };
        view.Show();
        base.OnFrameworkInitializationCompleted();
    }
}
