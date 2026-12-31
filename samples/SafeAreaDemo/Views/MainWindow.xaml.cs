using Mjonir.Controls;
using Mjonir.Markup.Xaml;

namespace SafeAreaDemo.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            MjonirXamlLoader.Load(this);
        }
    }
}
