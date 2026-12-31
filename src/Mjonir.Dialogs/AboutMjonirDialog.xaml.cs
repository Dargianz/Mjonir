using System;
using Mjonir.Controls;
using Mjonir.Interactivity;
using Mjonir.Markup.Xaml;

namespace Mjonir.Dialogs
{
    public class AboutMjonirDialog : Window
    {
        private static readonly Version s_version = typeof(AboutMjonirDialog).Assembly.GetName().Version!;

        public static string Version { get; } = $@"v{s_version.ToString(2)}";

        public static bool IsDevelopmentBuild { get; } = s_version.Revision == 999;

        public static string Copyright { get; } = $"© {DateTime.Now.Year} The Avalonia Project";

        public AboutMjonirDialog()
        {
            MjonirXamlLoader.Load(this);
            DataContext = this;
        }

        private async void Button_OnClick(object sender, RoutedEventArgs e)
        {
            var url = new Uri("https://www.avaloniaui.net/");
            await Launcher.LaunchUriAsync(url);
        }
    }
}
