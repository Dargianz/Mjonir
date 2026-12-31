using Mjonir.Controls;
using Mjonir.Markup.Xaml;

namespace RenderDemo.Pages;

public class BrushesPage : UserControl
{
    public BrushesPage()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        MjonirXamlLoader.Load(this);
    }
}

