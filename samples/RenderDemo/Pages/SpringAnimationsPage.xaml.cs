using Mjonir.Controls;
using Mjonir.Markup.Xaml;

namespace RenderDemo.Pages;

public class SpringAnimationsPage : UserControl
{
    public SpringAnimationsPage()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        MjonirXamlLoader.Load(this);
    }
}
