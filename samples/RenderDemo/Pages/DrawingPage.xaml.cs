using Mjonir.Controls;
using Mjonir.Markup.Xaml;

namespace RenderDemo.Pages
{
    public class DrawingPage : UserControl
    {
        public DrawingPage()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            MjonirXamlLoader.Load(this);
        }
    }
}
