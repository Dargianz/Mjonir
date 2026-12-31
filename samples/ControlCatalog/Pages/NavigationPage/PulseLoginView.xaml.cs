using System;
using Mjonir.Controls;
using Mjonir.Interactivity;

namespace ControlCatalog.Pages;

public partial class PulseLoginView : UserControl
{
    public Action? LoginRequested { get; set; }

    public PulseLoginView() => InitializeComponent();

    void OnLoginClicked(object? sender, RoutedEventArgs e) =>
        LoginRequested?.Invoke();
}
