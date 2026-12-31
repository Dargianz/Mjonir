using Mjonir.Controls;
using Mjonir.Markup.Xaml;

namespace Mjonir.DesignerSupport.TestApp
{
    public class MainWindow : Window
    {
        public MainWindow()
        {
            MjonirXamlLoader.Load(this);
        }
    }
}
