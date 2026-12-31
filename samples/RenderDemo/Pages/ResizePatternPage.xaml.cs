using Mjonir.Controls;
using Mjonir.Markup.Xaml;

namespace RenderDemo.Pages
{
    public class ResizePatternPage : UserControl
    {
        public ResizePatternPage()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            MjonirXamlLoader.Load(this);
        }
    }
}
