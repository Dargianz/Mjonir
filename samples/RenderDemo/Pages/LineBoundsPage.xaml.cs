using Mjonir;
using Mjonir.Controls;
using Mjonir.Markup.Xaml;

namespace RenderDemo.Pages
{
    public class LineBoundsPage : UserControl
    {
        public LineBoundsPage()
        {
            this.InitializeComponent();
        }

        private void InitializeComponent()
        {
            MjonirXamlLoader.Load(this);
        }
    }
}
