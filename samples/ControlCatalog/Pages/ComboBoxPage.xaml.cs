using Mjonir.Controls;
using Mjonir.Media;
using ControlCatalog.ViewModels;

namespace ControlCatalog.Pages
{
    public partial class ComboBoxPage : ContentPage
    {
        public ComboBoxPage()
        {
            InitializeComponent();
            fontComboBox.ItemsSource = FontManager.Current.SystemFonts;
            fontComboBox.SelectedIndex = 0;
            DataContext = new ComboBoxPageViewModel();
        }
    }
}
