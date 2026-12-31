using System;
using Mjonir.Controls;
using Mjonir.Interactivity;

namespace ControlCatalog.Pages;

public partial class MjonirFlixHomeView : UserControl
{
    public Action<string>? MovieSelected { get; set; }
    public Action? SearchRequested { get; set; }

    public MjonirFlixHomeView() => InitializeComponent();

    void OnMovieClick(object? sender, RoutedEventArgs e)
    {
        string title = "Cyber Dune";
        if (sender is Button btn && btn.Tag is string tag)
            title = tag;
        MovieSelected?.Invoke(title);
    }
}
