using Mjonir.Controls;
using Mjonir.Markup.Xaml;

namespace BindingDemo
{
    public class TestItemView : UserControl
    {
        public TestItemView()
        {
            this.InitializeComponent();
        }

        private void InitializeComponent()
        {
            MjonirXamlLoader.Load(this);
        }
    }
}
