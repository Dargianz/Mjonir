using Mjonir.Controls.ApplicationLifetimes;
using Mjonir.Controls.Platform;

namespace Mjonir.Native;

internal class MacOSActivatableLifetime : ActivatableLifetimeBase
{
    public override bool TryLeaveBackground()
    {
        var nativeApplicationCommands = MjonirLocator.Current.GetService<INativeApplicationCommands>();
        nativeApplicationCommands?.ShowApp();

        return true;
    }

    public override bool TryEnterBackground()
    {
        var nativeApplicationCommands = MjonirLocator.Current.GetService<INativeApplicationCommands>();
        nativeApplicationCommands?.HideApp();

        return true;
    }
}
