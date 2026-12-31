using BindingDemo.ViewModels;
using Mjonir.Controls;
using Mjonir.Markup.Xaml;

namespace BindingDemo
{
    public class MainWindow : Window
    {
        public MainWindow()
        {
            Resources["SharedItem"] = new MainWindowViewModel.TestItem<string>() { Value = "shared" };
            this.InitializeComponent();
            this.DataContext = new MainWindowViewModel();
        }

        private void InitializeComponent()
        {
            MjonirXamlLoader.Load(this);
        }
    }
}
