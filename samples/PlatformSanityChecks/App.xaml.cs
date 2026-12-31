using Mjonir;
using Mjonir.Markup.Xaml;

namespace PlatformSanityChecks
{
    public class App : Application
    {
        public override void Initialize()
        {
            MjonirXamlLoader.Load(this);
        }
    }
}
