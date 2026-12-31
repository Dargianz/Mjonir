using System;
using Mjonir.Controls.ApplicationLifetimes;

namespace Mjonir.iOS;

internal class ActivatableLifetime : ActivatableLifetimeBase
{
    public ActivatableLifetime(IMjonirAppDelegate avaloniaAppDelegate)
    {
        avaloniaAppDelegate.Activated += (_, args) => OnActivated(args);
        avaloniaAppDelegate.Deactivated += (_, args) => OnDeactivated(args);
    }
}
