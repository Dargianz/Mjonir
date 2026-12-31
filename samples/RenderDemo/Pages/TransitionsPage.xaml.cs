using Mjonir.Animation;
using Mjonir.Controls;
using Mjonir.Interactivity;
using Mjonir.Markup.Xaml;
using RenderDemo.ViewModels;

namespace RenderDemo.Pages
{
    public class TransitionsPage : UserControl
    {
        public TransitionsPage()
        {
            InitializeComponent();
            this.DataContext = new AnimationsPageViewModel();
        }

        private void InitializeComponent()
        {
            MjonirXamlLoader.Load(this);
        }
    }
}
