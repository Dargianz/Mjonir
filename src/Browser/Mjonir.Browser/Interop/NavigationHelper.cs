using System;
using System.Runtime.InteropServices.JavaScript;
using System.Threading.Tasks;
using Mjonir.Platform;

namespace Mjonir.Browser.Interop;

internal static partial class NavigationHelper
{
    [JSImport("NavigationHelper.addBackHandler", MjonirModule.MainModuleName)]
    public static partial void AddBackHandler([JSMarshalAs<JSType.Function<JSType.Boolean>>] Func<bool> backHandlerCallback);

    public static Task<bool> OnBackRequested()
    {
        var handled = (MjonirLocator.Current.GetService<ISystemNavigationManagerImpl>() as BrowserSystemNavigationManagerImpl)?
            .OnBackRequested() ?? false;
        return Task.FromResult(handled);
    }

    [JSImport("NavigationHelper.openUri", MjonirModule.MainModuleName)]
    public static partial bool WindowOpen(string uri, string target);
}
