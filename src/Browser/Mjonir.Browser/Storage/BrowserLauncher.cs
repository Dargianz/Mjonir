using System;
using System.Threading.Tasks;
using Mjonir.Browser.Interop;
using Mjonir.Platform.Storage;

namespace Mjonir.Browser.Storage;

internal class BrowserLauncher : DefaultLauncher
{
    protected override Task<bool> LaunchUriCoreAsync(Uri uri)
    {
        return Task.FromResult(NavigationHelper.WindowOpen(uri.AbsoluteUri, "_blank"));
    }

    protected override Task<bool> LaunchFileCoreAsync(IStorageItem storageItem)
    {
        return Task.FromResult(false);
    }
}
