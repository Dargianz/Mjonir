using Mjonir;
using Mjonir.Markup.Xaml;

namespace AppWithoutLifetime;

public partial class App : Application
{
    public override void Initialize()
    {
        MjonirXamlLoader.Load(this);
    }
}
