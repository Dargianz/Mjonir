using Mjonir;
using Mjonir.Controls;
using Mjonir.Markup.Xaml;
using RenderDemo.ViewModels;

namespace RenderDemo.Pages;

public class Transform3DPage : UserControl
{
    public Transform3DPage()
    {
        InitializeComponent();
        this.DataContext = new Transform3DPageViewModel();
    }

    private void InitializeComponent()
    {
        MjonirXamlLoader.Load(this);
    }
}

