using Mjonir.Browser.Interop;
using Mjonir.Controls.ApplicationLifetimes;

namespace Mjonir.Browser;

internal class BrowserActivatableLifetime : ActivatableLifetimeBase
{
    public void OnVisibilityStateChanged(string visibilityState)
    {
        var visible = visibilityState == "visible";
        if (visible)
        {
            OnActivated(ActivationKind.Background);
        }
        else
        {
            OnDeactivated(ActivationKind.Background);
        }
    }
}
