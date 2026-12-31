using System.Reactive.Linq;
using Mjonir;
using Mjonir.Animation;
using Mjonir.Controls;
using Mjonir.Controls.Shapes;
using Mjonir.Markup.Xaml;
using RenderDemo.ViewModels;

namespace RenderDemo.Pages;

public class AnimationSpeedPage : UserControl
{
    public AnimationSpeedPage()
    {
        InitializeComponent();
        this.DataContext = new AnimationSpeedPageViewModel();
    }

    private void InitializeComponent()
    {
        MjonirXamlLoader.Load(this);
    }
}
