using Mjonir.Controls;
using Mjonir.Interactivity;

namespace ControlCatalog.Pages
{
    public partial class WindowCustomizationsPage : ContentPage
    {
        public WindowCustomizationsPage()
        {
            InitializeComponent();
        }

        private void OpenTrafficLightsPlaceholder(object? sender, RoutedEventArgs e) =>
            new TrafficLightsPlaceholderWindow().Show();
    }
}
