using Mjonir.Controls;
using Mjonir.Interactivity;
using Mjonir.Markup.Xaml;

namespace AppWithoutLifetime;

public partial class MainWindow : Window
{
    public MainWindow()
    {
       InitializeComponent();
    }

    private void InitializeComponent()
    {
        MjonirXamlLoader.Load(this);
    }

    public void Open(object sender, RoutedEventArgs e)
    {
        new Sub().Show(this);
    }
}
