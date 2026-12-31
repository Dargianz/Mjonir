using Mjonir;
using Mjonir.Controls;
using Mjonir.Markup.Xaml;

namespace ControlCatalog.Pages;

public partial class FocusPage : ContentPage
{
    public FocusPage()
    {
        MjonirXamlLoader.Load(this);
    }
}

