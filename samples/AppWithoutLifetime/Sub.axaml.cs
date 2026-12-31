using Mjonir.Controls;
using Mjonir.Markup.Xaml;

namespace AppWithoutLifetime;

public partial class Sub : Window
{
    public Sub()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        MjonirXamlLoader.Load(this);
    }
}
