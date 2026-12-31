namespace ControlGallery.WinUI
{
    public sealed partial class MainWindow : Microsoft.UI.Xaml.Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MjonirPanel.Content = App.Lifetime.MainView;
        }
    }
}
