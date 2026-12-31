using System;
using Mjonir.Interactivity;
using Mjonir.Metadata;

namespace Mjonir.Platform
{
    [Unstable]
    public interface ISystemNavigationManagerImpl
    {
        public event EventHandler<RoutedEventArgs>? BackRequested;
    }
}
