using Mjonir.Controls;
using Mjonir.Interactivity;
using Mjonir.Markup.Xaml;
using SafeAreaDemo.ViewModels;

namespace SafeAreaDemo.Views
{
    public partial class MainView : UserControl
    {
        public MainView()
        {
            MjonirXamlLoader.Load(this);
        }

        /// <inheritdoc/>
        protected override void OnLoaded(RoutedEventArgs e)
        {
            base.OnLoaded(e);

            var insetsManager = TopLevel.GetTopLevel(this)?.InsetsManager;
            var inputPane = TopLevel.GetTopLevel(this)?.InputPane;
            var viewModel = new MainViewModel();
            viewModel.Initialize(this, insetsManager, inputPane);
            DataContext = viewModel;
        }
    }
}
