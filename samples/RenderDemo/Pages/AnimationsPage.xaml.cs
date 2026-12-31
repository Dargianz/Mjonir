using System.Reactive.Linq;
using Mjonir;
using Mjonir.Animation;
using Mjonir.Controls;
using Mjonir.Controls.Shapes;
using Mjonir.Data;
using Mjonir.Input;
using Mjonir.Interactivity;
using Mjonir.Markup.Xaml;
using Mjonir.Media;
using RenderDemo.ViewModels;

namespace RenderDemo.Pages
{
    public class AnimationsPage : UserControl
    {
        public AnimationsPage()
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
