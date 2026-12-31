using global::Mjonir;
using global::Mjonir.Markup.Xaml;
using AvApplication = global::Mjonir.Application;

namespace WinUIEmbedSample;

public partial class MjonirApp : AvApplication
{
    public override void Initialize()
    {
        MjonirXamlLoader.Load(this);
    }
}
