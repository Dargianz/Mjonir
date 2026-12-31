using System;
using Mjonir.Interactivity;
using Mjonir.Platform;

namespace Mjonir.Browser;

internal class BrowserSystemNavigationManagerImpl : ISystemNavigationManagerImpl
{
    public event EventHandler<RoutedEventArgs>? BackRequested;

    public bool OnBackRequested()
    {
        var routedEventArgs = new RoutedEventArgs();

        BackRequested?.Invoke(this, routedEventArgs);

        return routedEventArgs.Handled;
    }
}
