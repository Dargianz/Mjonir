using Mjonir.Controls;
using Mjonir.Markup.Xaml;

namespace RenderDemo.Pages
{
    public class ClippingPage : UserControl
    {
        public ClippingPage()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            MjonirXamlLoader.Load(this);
        }
    }
}
