using Mjonir.Controls;
using Mjonir.Interactivity;

namespace ControlCatalog.Pages
{
    public partial class TextBoxPlaceholderPage : UserControl
    {
        public TextBoxPlaceholderPage()
        {
            InitializeComponent();
        }

        private void OnClearInnerContentBox(object? sender, RoutedEventArgs e)
        {
            InnerContentBox.Clear();
            InnerContentBox.Focus();
        }
    }
}
